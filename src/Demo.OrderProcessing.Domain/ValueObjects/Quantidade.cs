using Demo.OrderProcessing.Domain.Common;

namespace Demo.OrderProcessing.Domain.ValueObjects;

public record Quantidade
{
    public int Value { get; }

    public Quantidade(int value)
    {
        if (value <= 0)
            throw new DomainException("Quantidade deve ser maior que zero.");

        Value = value;
    }

    public override string ToString() => Value.ToString();
}
