using Demo.OrderProcessing.Application.DTOs;
using FluentValidation;

namespace Demo.OrderProcessing.Application.Validators;

public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(x => x.PedidoId)
            .GreaterThan(0).WithMessage("PedidoId deve ser maior que zero.");

        RuleFor(x => x.ClienteId)
            .GreaterThan(0).WithMessage("ClienteId deve ser maior que zero.");

        RuleFor(x => x.Itens)
            .NotNull().WithMessage("Lista de itens é obrigatória.")
            .NotEmpty().WithMessage("Pedido deve conter ao menos um item.");

        RuleForEach(x => x.Itens).SetValidator(new OrderItemRequestValidator());
    }
}

public class OrderItemRequestValidator : AbstractValidator<OrderItemRequest>
{
    public OrderItemRequestValidator()
    {
        RuleFor(x => x.ProdutoId)
            .GreaterThan(0).WithMessage("ProdutoId deve ser maior que zero.");

        RuleFor(x => x.Quantidade)
            .GreaterThan(0).WithMessage("Quantidade deve ser maior que zero.");

        RuleFor(x => x.Valor)
            .GreaterThanOrEqualTo(0).WithMessage("Valor não pode ser negativo.");
    }
}
