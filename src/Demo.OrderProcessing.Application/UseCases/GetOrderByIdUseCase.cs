using Demo.OrderProcessing.Application.DTOs;
using Demo.OrderProcessing.Application.Mappings;
using Demo.OrderProcessing.Application.Ports;
using Demo.OrderProcessing.Domain.Common;
using Demo.OrderProcessing.Domain.Ports;
using Microsoft.Extensions.Logging;

namespace Demo.OrderProcessing.Application.UseCases;

public class GetOrderByIdUseCase : IGetOrderByIdUseCase
{
    private readonly IOrderRepository _repository;
    private readonly ILogger<GetOrderByIdUseCase> _logger;

    public GetOrderByIdUseCase(IOrderRepository repository, ILogger<GetOrderByIdUseCase> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<Result<OrderResponse>> ExecuteAsync(long id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Buscando pedido {Id}", id);

        var order = await _repository.GetByIdAsync(id, cancellationToken);
        if (order is null)
            return Result<OrderResponse>.NotFound($"Pedido {id} não encontrado.");

        return Result<OrderResponse>.Success(order.ToResponse());
    }
}
