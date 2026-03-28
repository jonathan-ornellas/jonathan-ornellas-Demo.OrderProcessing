namespace Demo.OrderProcessing.Domain.Services;

public interface ITaxCalculationStrategy
{
    decimal GetAliquota();
}

public class CurrentTaxCalculation : ITaxCalculationStrategy
{
    public decimal GetAliquota() => 0.3m;
}

public class ReformTaxCalculation : ITaxCalculationStrategy
{
    public decimal GetAliquota() => 0.2m;
}
