using Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public abstract class ApiControllerBase : ControllerBase
    {
        protected int CurrentUserId =>
            int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

        protected IActionResult FromResult<T>(Result<T> result)
            => result.IsSuccess ? Ok(result.Value) : BadRequest(new { message = result.ErrorMessage });

        protected IActionResult FromResultCreated<T>(Result<T> result, string actionName, object routeValues)
            => result.IsSuccess
                ? CreatedAtAction(actionName, routeValues, result.Value)
                : BadRequest(new { message = result.ErrorMessage });
    }
}
