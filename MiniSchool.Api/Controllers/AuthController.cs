using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSchool.Application.Common;
using MiniSchool.Application.DTOs;
using MiniSchool.Application.Interfaces;
using MiniSchool.Application.Services;

namespace MiniSchool.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // Koi bhi login kar sakta hai (token yahin se milta hai)
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<object>>> Login([FromBody] LoginDto dto)
        {
            var token = await _authService.LoginAsync(dto.Email, dto.Password);
            if (token is null)
                throw new UnauthorizedException("Email or password is wrong");

            return Ok(ApiResponse<object>.Ok(new { token }, "Login successful"));
        }

        // Naya user sirf Admin bana sakta hai
        [Authorize(Roles = "Admin")]
        [HttpPost("register")]
        public async Task<ActionResult<ApiResponse<UserDto>>> Register([FromBody] RegisterDto dto)
        {
            var user = await _authService.RegisterAsync(dto);
            return StatusCode(201, ApiResponse<UserDto>.Ok(user, "User made"));
        }
    }
}