using Demo.OrderProcessing.Domain.Common;
using Demo.OrderProcessing.Domain.Enums;
using Demo.OrderProcessing.Domain.ValueObjects;

namespace Demo.OrderProcessing.Domain.Entities;

public class Order
{
    public long Id { get; private set; }
    public long PedidoId { get; private set; }
    public long ClienteId { get; private set; }
    public Money Imposto { get; private set; } = Money.Zero;
    public OrderStatus Status { get; private set; }
    public DateTime CriadoEm { get; private set; }

    private readonly List<OrderItem> _itens = new();
    public IReadOnlyCollection<OrderItem> Itens => _itens.AsReadOnly();

    protected Order() { }

    public Order(long pedidoId, long clienteId, IEnumerable<OrderItem> itens)
    {
        if (pedidoId <= 0)
            throw new DomainException("PedidoId deve ser maior que zero.");

        if (clienteId <= 0)
            throw new DomainException("ClienteId deve ser maior que zero.");

        var itensList = itens?.ToList() ?? throw new DomainException("Lista de itens não pode ser nula.");

        if (itensList.Count == 0)
            throw new DomainException("Pedido deve conter ao menos um item.");

        PedidoId = pedidoId;
        ClienteId = clienteId;
        Status = OrderStatus.Criado;
        CriadoEm = DateTime.UtcNow;
        _itens.AddRange(itensList);
    }

    public Money TotalItens => _itens.Aggregate(Money.Zero, (sum, item) => sum + item.Total);

    public void CalcularImposto(decimal aliquota)
    {
        if (aliquota < 0 || aliquota > 1)
            throw new DomainException("Alíquota deve estar entre 0 e 1.");

        Imposto = new Money(TotalItens.Value * aliquota);
    }
}
