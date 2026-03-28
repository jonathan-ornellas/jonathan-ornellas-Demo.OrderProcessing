using Demo.OrderProcessing.Application.UseCases;
using Demo.OrderProcessing.Domain.Common;
using Demo.OrderProcessing.Domain.Entities;
using Demo.OrderProcessing.Domain.Enums;
using Demo.OrderProcessing.Domain.Ports;
using Demo.OrderProcessing.Domain.ValueObjects;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace Demo.OrderProcessing.UnitTests.Application;

public class ListOrdersByStatusUseCaseTests
{
    private readonly IOrderRepository _repository;
    private readonly ListOrdersByStatusUseCase _useCase;

    public ListOrdersByStatusUseCaseTests()
    {
        _repository = Substitute.For<IOrderRepository>();
        var logger = Substitute.For<ILogger<ListOrdersByStatusUseCase>>();
        _useCase = new ListOrdersByStatusUseCase(_repository, logger);
    }

    [Fact]
    public async Task Deve_Retornar_Pedidos_Por_Status_Com_Paginacao()
    {
        var orders = new List<Order>
        {
            new(1, 100, new List<OrderItem> { new(1, new Quantidade(1), new Money(10m)) }),
            new(2, 200, new List<OrderItem> { new(2, new Quantidade(1), new Money(20m)) })
        };

        _repository.GetByStatusAsync(OrderStatus.Criado, 1, 20, Arg.Any<CancellationToken>())
            .Returns(orders);
        _repository.CountByStatusAsync(OrderStatus.Criado, Arg.Any<CancellationToken>())
            .Returns(2);

        var result = await _useCase.ExecuteAsync("Criado");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Items.Should().HaveCount(2);
        result.Value.TotalCount.Should().Be(2);
        result.Value.Page.Should().Be(1);
    }

    [Fact]
    public async Task Deve_Rejeitar_Status_Invalido()
    {
        var result = await _useCase.ExecuteAsync("Invalido");

        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ResultType.BadRequest);
        result.Error.Should().Contain("inválido");
    }

    [Fact]
    public async Task Deve_Rejeitar_Pagina_Invalida()
    {
        var result = await _useCase.ExecuteAsync("Criado", page: 0);

        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ResultType.BadRequest);
        result.Error.Should().Contain("Página");
    }

    [Fact]
    public async Task Deve_Rejeitar_PageSize_Invalido()
    {
        var result = await _useCase.ExecuteAsync("Criado", pageSize: 101);

        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ResultType.BadRequest);
        result.Error.Should().Contain("Tamanho");
    }
}
