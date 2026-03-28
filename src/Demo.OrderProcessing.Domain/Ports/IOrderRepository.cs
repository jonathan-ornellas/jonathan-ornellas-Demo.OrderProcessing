using Demo.OrderProcessing.Domain.Entities;
using Demo.OrderProcessing.Domain.Enums;

namespace Demo.OrderProcessing.Domain.Ports;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByPedidoIdAsync(long pedidoId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> GetByStatusAsync(OrderStatus status, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<int> CountByStatusAsync(OrderStatus status, CancellationToken cancellationToken = default);
    Task AddAsync(Order order, CancellationToken cancellationToken = default);
}
