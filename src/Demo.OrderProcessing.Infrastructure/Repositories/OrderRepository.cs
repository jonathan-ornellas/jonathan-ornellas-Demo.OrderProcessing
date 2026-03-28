using Demo.OrderProcessing.Domain.Entities;
using Demo.OrderProcessing.Domain.Enums;
using Demo.OrderProcessing.Domain.Ports;
using Demo.OrderProcessing.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Demo.OrderProcessing.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Order?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsByPedidoIdAsync(long pedidoId, CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .AsNoTracking()
            .AnyAsync(o => o.PedidoId == pedidoId, cancellationToken);
    }

    public async Task<IReadOnlyList<Order>> GetByStatusAsync(OrderStatus status, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .AsNoTracking()
            .Where(o => o.Status == status)
            .OrderByDescending(o => o.CriadoEm)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountByStatusAsync(OrderStatus status, CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .AsNoTracking()
            .CountAsync(o => o.Status == status, cancellationToken);
    }

    public async Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        await _context.Orders.AddAsync(order, cancellationToken);
    }
}
