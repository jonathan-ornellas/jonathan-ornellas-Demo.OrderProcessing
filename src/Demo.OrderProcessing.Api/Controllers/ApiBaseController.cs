using Demo.OrderProcessing.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace Demo.OrderProcessing.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public abstract class ApiBaseController : ControllerBase
{
    protected IActionResult ToErrorResponse(Result result)
    {
        var correlationId = HttpContext.Items["CorrelationId"]?.ToString();
        var error = new { error = result.Error, correlationId };

        return result.Type switch
        {
            ResultType.NotFound => NotFound(error),
            ResultType.Conflict => Conflict(error),
            ResultType.BadRequest => BadRequest(error),
            _ => StatusCode(StatusCodes.Status500InternalServerError, error)
        };
    }
}
