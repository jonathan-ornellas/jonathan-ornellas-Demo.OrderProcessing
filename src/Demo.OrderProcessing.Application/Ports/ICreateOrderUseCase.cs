using Demo.OrderProcessing.Application.DTOs;
using Demo.OrderProcessing.Domain.Common;

namespace Demo.OrderProcessing.Application.Ports;

public interface ICreateOrderUseCase
{
    Task<Result<CreateOrderResponse>> ExecuteAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);
}

public interface IGetOrderByIdUseCase
{
    Task<Result<OrderResponse>> ExecuteAsync(long id, CancellationToken cancellationToken = default);
}

public interface IListOrdersByStatusUseCase
{
    Task<Result<PagedResult<OrderResponse>>> ExecuteAsync(string status, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
}
