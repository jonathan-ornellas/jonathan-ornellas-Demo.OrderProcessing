using Demo.OrderProcessing.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Demo.OrderProcessing.Api.Filters;

public class GlobalExceptionFilter : IExceptionFilter
{
    private readonly ILogger<GlobalExceptionFilter> _logger;

    public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "Erro não tratado: {Message}", context.Exception.Message);

        var (statusCode, message) = context.Exception switch
        {
            DomainException => (StatusCodes.Status422UnprocessableEntity, context.Exception.Message),
            InvalidOperationException => (StatusCodes.Status409Conflict, context.Exception.Message),
            ArgumentException => (StatusCodes.Status400BadRequest, context.Exception.Message),
            _ => (StatusCodes.Status500InternalServerError, "Erro interno do servidor.")
        };

        var correlationId = context.HttpContext.Items["CorrelationId"]?.ToString();

        context.Result = new ObjectResult(new { error = message, correlationId }) { StatusCode = statusCode };
        context.ExceptionHandled = true;
    }
}
