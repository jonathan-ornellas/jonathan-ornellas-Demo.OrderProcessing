using Bogus;
using Demo.OrderProcessing.Application.DTOs;
using Demo.OrderProcessing.Application.UseCases;
using Demo.OrderProcessing.Application.Validators;
using Demo.OrderProcessing.Domain.Common;
using Demo.OrderProcessing.Domain.Entities;
using Demo.OrderProcessing.Domain.Ports;
using Demo.OrderProcessing.Domain.Services;
using FluentAssertions;
using FluentValidation;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace Demo.OrderProcessing.UnitTests.Application;

public class CreateOrderUseCaseTests
{
    private readonly IOrderRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITaxCalculationStrategy _taxStrategy;
    private readonly IValidator<CreateOrderRequest> _validator;
    private readonly ILogger<CreateOrderUseCase> _logger;
    private readonly CreateOrderUseCase _useCase;
    private readonly Faker _faker = new("pt_BR");

    public CreateOrderUseCaseTests()
    {
        _repository = Substitute.For<IOrderRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _taxStrategy = Substitute.For<ITaxCalculationStrategy>();
        _validator = new CreateOrderRequestValidator();
        _logger = Substitute.For<ILogger<CreateOrderUseCase>>();
        _useCase = new CreateOrderUseCase(_repository, _unitOfWork, _taxStrategy, _validator, _logger);
    }

    [Fact]
    public async Task Deve_Criar_Pedido_Com_Sucesso()
    {
        var request = new CreateOrderRequest(
            _faker.Random.Long(1, 99999),
            _faker.Random.Long(1, 99999),
            new List<OrderItemRequest> { new(1001, 2, 52.70m) }
        );

        _repository.ExistsByPedidoIdAsync(request.PedidoId, Arg.Any<CancellationToken>())
            .Returns(false);
        _taxStrategy.GetAliquota().Returns(0.3m);

        var result = await _useCase.ExecuteAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be("Criado");
        await _repository.Received(1).AddAsync(Arg.Any<Order>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Deve_Rejeitar_Pedido_Duplicado()
    {
        var request = new CreateOrderRequest(1, 1, new List<OrderItemRequest> { new(1, 1, 10m) });

        _repository.ExistsByPedidoIdAsync(request.PedidoId, Arg.Any<CancellationToken>())
            .Returns(true);

        var result = await _useCase.ExecuteAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ResultType.Conflict);
        result.Error.Should().Contain("já existe");
    }

    [Fact]
    public async Task Deve_Usar_Aliquota_Da_Strategy()
    {
        var request = new CreateOrderRequest(1, 1, new List<OrderItemRequest> { new(1, 2, 100m) });

        _repository.ExistsByPedidoIdAsync(Arg.Any<long>(), Arg.Any<CancellationToken>())
            .Returns(false);
        _taxStrategy.GetAliquota().Returns(0.2m);

        var result = await _useCase.ExecuteAsync(request);

        result.IsSuccess.Should().BeTrue();
        await _repository.Received(1).AddAsync(
            Arg.Is<Order>(o => o.Imposto.Value == 40m),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Deve_Propagar_Exception_Para_Middleware_Fazer_Rollback()
    {
        var request = new CreateOrderRequest(1, 1, new List<OrderItemRequest> { new(1, 2, 50m) });

        _repository.ExistsByPedidoIdAsync(Arg.Any<long>(), Arg.Any<CancellationToken>())
            .Returns(false);
        _taxStrategy.GetAliquota().Returns(0.3m);
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException<int>(new Exception("DB Error")));

        var act = () => _useCase.ExecuteAsync(request);

        await act.Should().ThrowAsync<Exception>().WithMessage("DB Error");
    }

    [Fact]
    public async Task Deve_Rejeitar_Pedido_Sem_Itens()
    {
        var request = new CreateOrderRequest(1, 1, new List<OrderItemRequest>());

        var result = await _useCase.ExecuteAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ResultType.BadRequest);
    }

    [Fact]
    public async Task Deve_Rejeitar_PedidoId_Invalido()
    {
        var request = new CreateOrderRequest(0, 1, new List<OrderItemRequest> { new(1, 1, 10m) });

        var result = await _useCase.ExecuteAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ResultType.BadRequest);
        result.Error.Should().Contain("PedidoId");
    }

    [Fact]
    public async Task Deve_Rejeitar_Item_Com_Quantidade_Invalida()
    {
        var request = new CreateOrderRequest(1, 1, new List<OrderItemRequest> { new(1, 0, 10m) });

        var result = await _useCase.ExecuteAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Type.Should().Be(ResultType.BadRequest);
        result.Error.Should().Contain("Quantidade");
    }
}
