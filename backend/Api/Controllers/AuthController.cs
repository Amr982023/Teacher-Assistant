using Application.DTOs;
using Application.ServicesInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        private readonly ILicenseService _license;

        public AuthController(IAuthService auth, ILicenseService license)
        {
            _auth = auth;
            _license = license;
        }

        /// <summary>
        /// Called by the front-end on load to decide whether to show the
        /// Register screen (fresh install, no users yet) or the Login screen.
        /// </summary>
        [HttpGet("status")]
        [AllowAnonymous]
        public async Task<IActionResult> Status()
        {
            var hasUsers = await _auth.AnyUsersExistAsync();
            return Ok(new SystemStatusResponse(hasUsers, _license.IsActivated()));
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> RegisterFirstAdmin([FromBody] RegisterFirstAdminRequest request)
        {
            var result = await _auth.RegisterFirstAdminAsync(request);
            return result.IsSuccess ? Ok(result.Value) : BadRequest(new { message = result.ErrorMessage });
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await _auth.LoginAsync(request);
            return result.IsSuccess ? Ok(result.Value) : Unauthorized(new { message = result.ErrorMessage });
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> Me()
        {
            var id = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            var result = await _auth.GetCurrentUserAsync(id);
            return result.IsSuccess ? Ok(result.Value) : NotFound(new { message = result.ErrorMessage });
        }
    }
}
