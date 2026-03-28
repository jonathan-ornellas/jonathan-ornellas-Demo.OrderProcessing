using Demo.OrderProcessing.Domain.Common;
using Demo.OrderProcessing.Domain.Entities;
using Demo.OrderProcessing.Domain.ValueObjects;
using FluentAssertions;

namespace Demo.OrderProcessing.UnitTests.Domain;

public class OrderItemTests
{
    [Fact]
    public void Deve_Criar_Item_Com_Dados_Validos()
    {
        var item = new OrderItem(1001, new Quantidade(2), new Money(52.70m));

        item.ProdutoId.Should().Be(1001);
        item.Quantidade.Should().Be(new Quantidade(2));
        item.Valor.Should().Be(new Money(52.70m));
        item.Total.Should().Be(new Money(105.40m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Deve_Rejeitar_ProdutoId_Invalido(int produtoId)
    {
        var act = () => new OrderItem(produtoId, new Quantidade(1), new Money(10m));

        act.Should().Throw<DomainException>()
            .WithMessage("*ProdutoId*");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Deve_Rejeitar_Quantidade_Invalida(int quantidade)
    {
        var act = () => new Quantidade(quantidade);

        act.Should().Throw<DomainException>()
            .WithMessage("*Quantidade*");
    }

    [Fact]
    public void Deve_Rejeitar_Valor_Negativo()
    {
        var act = () => new Money(-10m);

        act.Should().Throw<DomainException>()
            .WithMessage("*negativo*");
    }
}
