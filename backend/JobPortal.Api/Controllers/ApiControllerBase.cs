using JobPortal.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public abstract class ApiControllerBase : ControllerBase
{
    protected string TraceId => HttpContext.TraceIdentifier;

    protected IActionResult ApiOk<T>(T data, string message)
    {
        return Ok(ApiResponses.Ok(data, message, TraceId));
    }

    protected IActionResult ApiCreated<T>(T data, string message)
    {
        return StatusCode(StatusCodes.Status201Created, ApiResponses.Ok(data, message, TraceId));
    }

    protected IActionResult ApiBadRequest(string message, IEnumerable<ApiError>? errors = null)
    {
        return BadRequest(ApiResponses.Fail(message, TraceId, errors));
    }

    protected IActionResult ApiUnauthorized(string message)
    {
        return Unauthorized(ApiResponses.Fail(message, TraceId));
    }

    protected IActionResult ApiForbidden(string message)
    {
        return StatusCode(StatusCodes.Status403Forbidden, ApiResponses.Fail(message, TraceId));
    }
}
