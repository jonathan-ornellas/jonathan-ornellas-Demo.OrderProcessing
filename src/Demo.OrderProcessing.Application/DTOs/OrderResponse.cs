namespace Demo.OrderProcessing.Application.DTOs;

public record OrderResponse(
    long Id,
    long PedidoId,
    long ClienteId,
    decimal TotalPedido,
    decimal Imposto,
    IReadOnlyList<OrderItemResponse> Itens,
    string Status
);

public record OrderItemResponse(
    int ProdutoId,
    int Quantidade,
    decimal Valor
);
