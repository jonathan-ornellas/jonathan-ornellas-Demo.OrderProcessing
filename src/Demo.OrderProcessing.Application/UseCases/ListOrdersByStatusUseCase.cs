using Demo.OrderProcessing.Application.DTOs;
using Demo.OrderProcessing.Application.Mappings;
using Demo.OrderProcessing.Application.Ports;
using Demo.OrderProcessing.Domain.Common;
using Demo.OrderProcessing.Domain.Enums;
using Demo.OrderProcessing.Domain.Ports;
using Microsoft.Extensions.Logging;

namespace Demo.OrderProcessing.Application.UseCases;

public class ListOrdersByStatusUseCase : IListOrdersByStatusUseCase
{
    private readonly IOrderRepository _repository;
    private readonly ILogger<ListOrdersByStatusUseCase> _logger;

    public ListOrdersByStatusUseCase(IOrderRepository repository, ILogger<ListOrdersByStatusUseCase> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<Result<PagedResult<OrderResponse>>> ExecuteAsync(string status, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Listando pedidos com status {Status} - página {Page}", status, page);

        if (!Enum.TryParse<OrderStatus>(status, ignoreCase: true, out var orderStatus))
            return Result<PagedResult<OrderResponse>>.Failure(
                $"Status '{status}' inválido. Valores aceitos: {string.Join(", ", Enum.GetNames<OrderStatus>())}");

        if (page < 1)
            return Result<PagedResult<OrderResponse>>.Failure("Página deve ser maior que zero.");

        if (pageSize < 1 || pageSize > 100)
            return Result<PagedResult<OrderResponse>>.Failure("Tamanho da página deve estar entre 1 e 100.");

        var totalCount = await _repository.CountByStatusAsync(orderStatus, cancellationToken);
        var orders = await _repository.GetByStatusAsync(orderStatus, page, pageSize, cancellationToken);

        var response = orders.Select(order => order.ToResponse()).ToList();

        return Result<PagedResult<OrderResponse>>.Success(
            new PagedResult<OrderResponse>(response, page, pageSize, totalCount));
    }
}
