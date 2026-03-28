using Asp.Versioning;
using Demo.OrderProcessing.Application.DTOs;
using Demo.OrderProcessing.Application.Ports;
using Microsoft.AspNetCore.Mvc;

namespace Demo.OrderProcessing.Api.Controllers;

[ApiVersion(1.0)]
public class PedidosController : ApiBaseController
{
    private readonly ICreateOrderUseCase _createOrder;
    private readonly IGetOrderByIdUseCase _getOrderById;
    private readonly IListOrdersByStatusUseCase _listByStatus;

    public PedidosController(
        ICreateOrderUseCase createOrder,
        IGetOrderByIdUseCase getOrderById,
        IListOrdersByStatusUseCase listByStatus)
    {
        _createOrder = createOrder;
        _getOrderById = getOrderById;
        _listByStatus = listByStatus;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreateOrderResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var result = await _createOrder.ExecuteAsync(request, cancellationToken);

        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var result = await _getOrderById.ExecuteAsync(id, cancellationToken);

        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return Ok(result.Value);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<OrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ListByStatus(
        [FromQuery] string status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await _listByStatus.ExecuteAsync(status, page, pageSize, cancellationToken);

        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return Ok(result.Value);
    }
}
