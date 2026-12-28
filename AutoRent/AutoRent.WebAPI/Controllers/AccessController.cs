using AutoRent.Model.Access;
using AutoRent.Model.Requests;
using AutoRent.Services;
using AutoRent.WebAPI.Services.AccessManager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AccessController : Controller
    {
        private readonly IAccessManager _accessManager;
        private readonly IUserService _userService;
        private readonly IAuthenticatedUserAccessor _userAccessor;
        private readonly IHostEnvironment _environment;

        public AccessController(
            IAccessManager accessManager,
            IUserService userService,
            IAuthenticatedUserAccessor userAccessor,
            IHostEnvironment environment)
        {
            _accessManager = accessManager;
            _userService = userService;
            _userAccessor = userAccessor;
            _environment = environment;
        }

        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<ActionResult> Login([FromBody] UserLoginRequest request)
        {
            var result = await _accessManager.LoginAsync(request);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("LoginWithRefreshToken")]
        public async Task<ActionResult> LoginWithRefreshToken([FromBody] RefreshAccessTokenRequest request)
        {
            var result = await _accessManager.LoginWithRefreshTokenAsync(request);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] UserInsertRequest request)
        {
            await _userService.InsertAsync(request);
            return Ok("You have registered successfully");
        }

        [AllowAnonymous]
        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            var result = await _userService.RequestPasswordResetAsync(request, _environment.IsDevelopment());
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            await _userService.ResetPasswordAsync(request);
            return Ok();
        }

        [Authorize]
        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            var userId = _userAccessor.GetUserId();
            if (!userId.HasValue)
            {
                return Unauthorized();
            }

            await _accessManager.LogoutAsync(userId.Value);
            return NoContent();
        }
    }
}
