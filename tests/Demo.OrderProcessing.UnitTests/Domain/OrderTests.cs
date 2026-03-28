using Demo.OrderProcessing.Domain.Common;
using Bogus;
using Demo.OrderProcessing.Domain.Entities;
using Demo.OrderProcessing.Domain.Enums;
using Demo.OrderProcessing.Domain.ValueObjects;
using FluentAssertions;

namespace Demo.OrderProcessing.UnitTests.Domain;

public class OrderTests
{
    private readonly Faker _faker = new("pt_BR");

    [Fact]
    public void Deve_Criar_Pedido_Com_Dados_Validos()
    {
        var itens = new List<OrderItem>
        {
            new(_faker.Random.Int(1, 9999), new Quantidade(_faker.Random.Int(1, 10)), new Money(_faker.Random.Decimal(1, 100)))
        };

        var order = new Order(_faker.Random.Long(1, 99999), _faker.Random.Long(1, 99999), itens);

        order.Status.Should().Be(OrderStatus.Criado);
        order.Itens.Should().HaveCount(1);
    }

    [Fact]
    public void Deve_Rejeitar_Pedido_Sem_Itens()
    {
        var act = () => new Order(1, 1, new List<OrderItem>());

        act.Should().Throw<DomainException>()
            .WithMessage("*ao menos um item*");
    }

    [Fact]
    public void Deve_Rejeitar_PedidoId_Invalido()
    {
        var itens = new List<OrderItem> { new(1, new Quantidade(1), new Money(10m)) };

        var act = () => new Order(0, 1, itens);

        act.Should().Throw<DomainException>()
            .WithMessage("*PedidoId*");
    }

    [Fact]
    public void Deve_Rejeitar_ClienteId_Invalido()
    {
        var itens = new List<OrderItem> { new(1, new Quantidade(1), new Money(10m)) };

        var act = () => new Order(1, 0, itens);

        act.Should().Throw<DomainException>()
            .WithMessage("*ClienteId*");
    }

    [Fact]
    public void Deve_Calcular_Imposto_Corretamente()
    {
        var itens = new List<OrderItem> { new(1001, new Quantidade(2), new Money(52.70m)) };
        var order = new Order(1, 1, itens);

        order.CalcularImposto(0.3m);

        order.Imposto.Should().Be(new Money(31.62m));
    }

    [Fact]
    public void Deve_Calcular_Imposto_Reforma_Corretamente()
    {
        var itens = new List<OrderItem> { new(1001, new Quantidade(2), new Money(52.70m)) };
        var order = new Order(1, 1, itens);

        order.CalcularImposto(0.2m);

        order.Imposto.Should().Be(new Money(21.08m));
    }

    [Fact]
    public void Deve_Rejeitar_Aliquota_Invalida()
    {
        var itens = new List<OrderItem> { new(1001, new Quantidade(1), new Money(10m)) };
        var order = new Order(1, 1, itens);

        var act = () => order.CalcularImposto(1.5m);

        act.Should().Throw<DomainException>()
            .WithMessage("*entre 0 e 1*");
    }

    [Fact]
    public void Deve_Calcular_Total_Itens()
    {
        var itens = new List<OrderItem>
        {
            new(1, new Quantidade(2), new Money(50m)),
            new(2, new Quantidade(3), new Money(30m))
        };
        var order = new Order(1, 1, itens);

        order.TotalItens.Should().Be(new Money(190m));
    }
}
