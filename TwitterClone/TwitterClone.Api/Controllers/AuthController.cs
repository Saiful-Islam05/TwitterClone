using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Api.Extensions;

namespace TwitterClone.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("/login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            var authResponse = _authService.Login(loginDto);

            if (authResponse != null)
            {
                return Ok(authResponse);
            }
            else
            {
                return Unauthorized();
            }
        }

        // POST /api/auth/change-password
        [Authorize]
        [HttpPost("change-password")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
        {
            var changed = _authService.ChangePassword(User.GetUserId(), changePasswordDto);

            if (!changed)
            {
                return BadRequest(new { field = "currentPassword", message = "Current password is incorrect." });
            }

            return NoContent();
        }

        // POST /api/auth/forgot-password
        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public IActionResult ForgotPassword([FromBody] ForgotPasswordDto forgotPasswordDto)
        {
            var token = _authService.ForgotPassword(forgotPasswordDto);

            if (token != null)
            {
                var link = $"http://localhost:3000/reset-password" +
                           $"?token={Uri.EscapeDataString(token)}" +
                           $"&email={Uri.EscapeDataString(forgotPasswordDto.Email)}";

                // Development: email না পাঠিয়ে link টা log-এ print হবে
                _logger.LogInformation("PASSWORD RESET LINK: {Link}", link);
            }

            // email থাকুক বা না থাকুক, একই উত্তর
            return Ok(new { message = "If an account exists for that email, a reset link has been sent." });
        }

        // POST /api/auth/reset-password
        [HttpPost("reset-password")]
        [AllowAnonymous]
        public IActionResult ResetPassword([FromBody] ResetPasswordDto resetPasswordDto)
        {
            var reset = _authService.ResetPassword(resetPasswordDto);

            if (!reset)
            {
                return BadRequest(new { field = "token", message = "Reset link is invalid or has expired." });
            }

            return NoContent();
        }

    }
}
