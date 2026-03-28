using Demo.OrderProcessing.Domain.Services;
using FluentAssertions;

namespace Demo.OrderProcessing.UnitTests.Domain;

public class TaxCalculationStrategyTests
{
    [Fact]
    public void CurrentTax_Deve_Retornar_Aliquota_030()
    {
        var strategy = new CurrentTaxCalculation();

        strategy.GetAliquota().Should().Be(0.3m);
    }

    [Fact]
    public void ReformTax_Deve_Retornar_Aliquota_020()
    {
        var strategy = new ReformTaxCalculation();

        strategy.GetAliquota().Should().Be(0.2m);
    }
}
