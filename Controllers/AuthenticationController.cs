
using citipassBD.BLL.Services.Interfaces;
using citipassBD.DTOs.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace citipassBD.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authService;

        public AuthenticationController(
            IAuthenticationService authService)
        {
            _authService = authService;
        }

        // POST: api/Authentication/login
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDto dto)
        {
            var result = await _authService.LoginAsync(
                dto.Email,
                dto.Password);

            var response = new LoginResponseDto
            {
                Success = true,
                Message = "Login successful.",
                Email = dto.Email,
                RequiresMfa = false,
                Tokens = new TokenResponseDto
                {
                    AccessToken = result.AccessToken,
                    RefreshToken = result.RefreshToken,
                    AccessTokenExpiry =
                        result.AccessTokenExpiresAt
                }
            };

            return Ok(response);
        }

        // POST: api/Authentication/refresh-token
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken(
            [FromBody] RefreshTokenDto dto)
        {
            var result = await _authService.RefreshTokenAsync(
                dto.RefreshToken);

            var response = new TokenResponseDto
            {
                AccessToken = result.AccessToken,
                RefreshToken = result.RefreshToken,
                AccessTokenExpiry =
                    result.AccessTokenExpiresAt
            };

            return Ok(response);
        }

        // POST: api/Authentication/logout
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(
            [FromBody] LogoutDto dto)
        {
            var result = await _authService.LogoutAsync(
                dto.RefreshToken);

            if (!result)
            {
                return BadRequest(new
                {
                    success = false,
                    message =
                        "Invalid or already revoked refresh token."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Logout successful."
            });
        }
    }
}
