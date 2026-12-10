using LaptopStore.Api.DTOs.Auth;
using LaptopStore.Api.DTOs.Common;
using LaptopStore.Api.DTOs.Users;
using LaptopStore.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LaptopStore.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Đăng ký tài khoản khách hàng mới (Role = USER).
    /// </summary>
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> Register([FromBody] RegisterDto dto)
    {
        var user = await _authService.RegisterAsync(dto);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<UserProfileDto>.Ok(user, "Đăng ký tài khoản thành công."));
    }

    /// <summary>
    /// Đăng nhập và nhận JWT Bearer Token.
    /// </summary>
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login([FromBody] LoginDto dto)
    {
        var authResult = await _authService.LoginAsync(dto);
        return Ok(ApiResponse<AuthResponseDto>.Ok(authResult, "Đăng nhập thành công."));
    }
}
