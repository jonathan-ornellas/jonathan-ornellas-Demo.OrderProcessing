using Demo.OrderProcessing.Application.DTOs;
using Demo.OrderProcessing.Application.Ports;
using Demo.OrderProcessing.Domain.Common;
using Demo.OrderProcessing.Domain.Entities;
using Demo.OrderProcessing.Domain.Ports;
using Demo.OrderProcessing.Domain.Services;
using Demo.OrderProcessing.Domain.ValueObjects;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Demo.OrderProcessing.Application.UseCases;

public class CreateOrderUseCase : ICreateOrderUseCase
{
    private readonly IOrderRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITaxCalculationStrategy _taxStrategy;
    private readonly IValidator<CreateOrderRequest> _validator;
    private readonly ILogger<CreateOrderUseCase> _logger;

    public CreateOrderUseCase(
        IOrderRepository repository,
        IUnitOfWork unitOfWork,
        ITaxCalculationStrategy taxStrategy,
        IValidator<CreateOrderRequest> validator,
        ILogger<CreateOrderUseCase> logger)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _taxStrategy = taxStrategy;
        _validator = validator;
        _logger = logger;
    }

    public async Task<Result<CreateOrderResponse>> ExecuteAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Criando pedido {PedidoId} para cliente {ClienteId}", request.PedidoId, request.ClienteId);

        var validation = await _validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<CreateOrderResponse>.Failure(errors);
        }

        var duplicado = await _repository.ExistsByPedidoIdAsync(request.PedidoId, cancellationToken);
        if (duplicado)
        {
            _logger.LogWarning("Pedido {PedidoId} já existe", request.PedidoId);
            return Result<CreateOrderResponse>.Conflict($"Pedido {request.PedidoId} já existe.");
        }

        var itens = request.Itens
            .Select(i => new OrderItem(i.ProdutoId, new Quantidade(i.Quantidade), new Money(i.Valor)))
            .ToList();

        var order = new Order(request.PedidoId, request.ClienteId, itens);
        order.CalcularImposto(_taxStrategy.GetAliquota());

        await _repository.AddAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Pedido {PedidoId} criado com sucesso. Imposto: {Imposto}", request.PedidoId, order.Imposto);

        return Result<CreateOrderResponse>.Success(new CreateOrderResponse(order.Id, order.Status.ToString()));
    }
}
