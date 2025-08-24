using BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Test.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ITokenService _tokenService;

        public AuthController(IAuthService authService, ITokenService tokenService)
        {
            _authService = authService;
            _tokenService = tokenService;
        }

        public record RegisterRequest(string UserName, string Email, string Password, string? Role);
        public record LoginRequest(string UserName, string Password);
        [Authorize(Roles ="Admin")]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            var user = await _authService.RegisterAsync(req.UserName, req.Email, req.Password, req.Role);
            return Ok(new { user.Id, user.FullName, user.Email, user.Role });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            var user = await _authService.ValidateUserAsync(req.UserName, req.Password);
            if (user is null) return Unauthorized(new { message = "Invalid username or password." });

            var token = _tokenService.CreateToken(user);
            return Ok(new { token, user = new { user.Id, user.FullName, user.Email, user.Role } });
        }
    }
}
