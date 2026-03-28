using Demo.OrderProcessing.Application.DTOs;
using Demo.OrderProcessing.Application.Validators;
using FluentAssertions;

namespace Demo.OrderProcessing.UnitTests.Application;

public class CreateOrderRequestValidatorTests
{
    private readonly CreateOrderRequestValidator _validator = new();

    [Fact]
    public async Task Deve_Validar_Request_Valido()
    {
        var request = new CreateOrderRequest(1, 1, new List<OrderItemRequest> { new(1, 2, 10m) });

        var result = await _validator.ValidateAsync(request);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Deve_Rejeitar_PedidoId_Zero()
    {
        var request = new CreateOrderRequest(0, 1, new List<OrderItemRequest> { new(1, 1, 10m) });

        var result = await _validator.ValidateAsync(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "PedidoId");
    }

    [Fact]
    public async Task Deve_Rejeitar_ClienteId_Negativo()
    {
        var request = new CreateOrderRequest(1, -1, new List<OrderItemRequest> { new(1, 1, 10m) });

        var result = await _validator.ValidateAsync(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ClienteId");
    }

    [Fact]
    public async Task Deve_Rejeitar_Itens_Vazio()
    {
        var request = new CreateOrderRequest(1, 1, new List<OrderItemRequest>());

        var result = await _validator.ValidateAsync(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Itens");
    }

    [Fact]
    public async Task Deve_Rejeitar_Item_Com_ProdutoId_Invalido()
    {
        var request = new CreateOrderRequest(1, 1, new List<OrderItemRequest> { new(0, 1, 10m) });

        var result = await _validator.ValidateAsync(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("ProdutoId"));
    }

    [Fact]
    public async Task Deve_Rejeitar_Item_Com_Valor_Negativo()
    {
        var request = new CreateOrderRequest(1, 1, new List<OrderItemRequest> { new(1, 1, -5m) });

        var result = await _validator.ValidateAsync(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("Valor"));
    }
}
