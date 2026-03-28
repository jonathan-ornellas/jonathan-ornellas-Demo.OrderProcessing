namespace Demo.OrderProcessing.Application.DTOs;

public record CreateOrderRequest(
    long PedidoId,
    long ClienteId,
    IReadOnlyList<OrderItemRequest> Itens
);

public record OrderItemRequest(
    int ProdutoId,
    int Quantidade,
    decimal Valor
);
