using Demo.OrderProcessing.Application.DTOs;
using Demo.OrderProcessing.Domain.Entities;

namespace Demo.OrderProcessing.Application.Mappings;

public static class OrderMapper
{
    public static OrderResponse ToResponse(this Order order)
    {
        return new OrderResponse(
            order.Id,
            order.PedidoId,
            order.ClienteId,
            order.TotalItens.Value,
            order.Imposto.Value,
            order.Itens.Select(i => i.ToResponse()).ToList(),
            order.Status.ToString()
        );
    }

    public static OrderItemResponse ToResponse(this OrderItem item)
    {
        return new OrderItemResponse(item.ProdutoId, item.Quantidade.Value, item.Valor.Value);
    }
}
