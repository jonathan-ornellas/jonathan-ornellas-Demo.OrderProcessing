using Demo.OrderProcessing.Domain.Ports;

namespace Demo.OrderProcessing.Api.Middlewares;

public class TransactionMiddleware
{
    private static readonly HashSet<string> MutatingMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        HttpMethods.Post,
        HttpMethods.Put,
        HttpMethods.Patch,
        HttpMethods.Delete
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<TransactionMiddleware> _logger;

    public TransactionMiddleware(RequestDelegate next, ILogger<TransactionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IUnitOfWork unitOfWork)
    {
        if (!MutatingMethods.Contains(context.Request.Method))
        {
            await _next(context);
            return;
        }

        await unitOfWork.BeginTransactionAsync(context.RequestAborted);

        try
        {
            await _next(context);

            if (context.Response.StatusCode < 400)
            {
                await unitOfWork.CommitAsync(context.RequestAborted);
            }
            else
            {
                await unitOfWork.RollbackAsync(context.RequestAborted);
                _logger.LogWarning("Rollback automático para {Method} {Path} — StatusCode {StatusCode}",
                    context.Request.Method, context.Request.Path, context.Response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            await unitOfWork.RollbackAsync(context.RequestAborted);
            _logger.LogError(ex, "Rollback automático para {Method} {Path} após exception",
                context.Request.Method, context.Request.Path);
            throw;
        }
    }
}
