using Demo.OrderProcessing.Domain.Common;
using Demo.OrderProcessing.Domain.ValueObjects;

namespace Demo.OrderProcessing.Domain.Entities;

public class OrderItem
{
    public long Id { get; private set; }
    public int ProdutoId { get; private set; }
    public Quantidade Quantidade { get; private set; } = null!;
    public Money Valor { get; private set; } = null!;

    protected OrderItem() { }

    public OrderItem(int produtoId, Quantidade quantidade, Money valor)
    {
        if (produtoId <= 0)
            throw new DomainException("ProdutoId deve ser maior que zero.");

        ProdutoId = produtoId;
        Quantidade = quantidade;
        Valor = valor;
    }

    public Money Total => Valor * Quantidade.Value;
}
