using Demo.OrderProcessing.Application.UseCases;
using Demo.OrderProcessing.Domain.Common;
using Demo.OrderProcessing.Domain.Entities;
using Demo.OrderProcessing.Domain.Ports;
using Demo.OrderProcessing.Domain.ValueObjects;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace Demo.OrderProcessing.UnitTests.Application;

public class GetOrderByIdUseCaseTests
{
    private readonly IOrderRepository _repository;
    private readonly GetOrderByIdUseCase _useCase;

    public GetOrderByIdUseCaseTests()
    {
        _repository = Substitute.For<IOrderRepository>();
        var logger = Substitute.For<ILogger<GetOrderByIdUseCase>>();
        _useCase = new GetOrderByIdUseCase(_repository, logger);
    }

    [Fact]
    public async Task Deve_Retornar_Pedido_Quando_Existir()
    {
        var order = new Order(1, 100, new List<OrderItem> { new(1001, new Quantidade(2), new Money(52.70m)) });
        order.CalcularImposto(0.3m);

        _repository.GetByIdAsync(Arg.Any<long>(), Arg.Any<CancellationToken>())
            .Returns(order);

        var result = await _useCase.ExecuteAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value!.PedidoId.Should().Be(1);
        result.Value.TotalPedido.Should().Be(105.40m);
        result.Value.Imposto.Should().Be(31.62m);
    }

    [Fact]
    public async Task Deve_Retornar_NotFound_Quando_Nao_Existir()
    {
        _repository.GetByIdAsync(Arg.Any<long>(), Arg.Any<CancellationToken>())
            .Returns((Order?)null);

        var result = await _useCase.ExecuteAsync(999);

        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ResultType.NotFound);
    }
}
