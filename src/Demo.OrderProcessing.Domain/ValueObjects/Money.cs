using Demo.OrderProcessing.Domain.Common;

namespace Demo.OrderProcessing.Domain.ValueObjects;

public record Money
{
    public decimal Value { get; }

    public Money(decimal value)
    {
        if (value < 0)
            throw new DomainException("Valor monetário não pode ser negativo.");

        Value = Math.Round(value, 2);
    }

    public static Money Zero => new(0);

    public static Money operator +(Money a, Money b) => new(a.Value + b.Value);
    public static Money operator *(Money money, decimal factor) => new(money.Value * factor);
    public static Money operator *(decimal factor, Money money) => new(factor * money.Value);
    public static Money operator *(Money money, int quantity) => new(money.Value * quantity);

    public override string ToString() => Value.ToString("F2");
}
