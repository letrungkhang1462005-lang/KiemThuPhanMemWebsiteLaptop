using LaptopStore.Api.DTOs.Common;
using LaptopStore.Api.DTOs.Users;
using LaptopStore.Api.Helpers;
using LaptopStore.Api.Models;
using LaptopStore.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LaptopStore.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = $"{RoleConstants.User},{RoleConstants.Admin}")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Xem thông tin hồ sơ của tài khoản đang đăng nhập.
    /// </summary>
    [HttpGet("profile")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> GetProfile()
    {
        var userId = User.GetUserId();
        var profile = await _userService.GetProfileAsync(userId);
        return Ok(ApiResponse<UserProfileDto>.Ok(profile, "Lấy thông tin hồ sơ thành công."));
    }

    /// <summary>
    /// Cập nhật thông tin hồ sơ cá nhân (Họ tên, SĐT, Địa chỉ).
    /// </summary>
    [HttpPut("profile")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        var userId = User.GetUserId();
        var updated = await _userService.UpdateProfileAsync(userId, dto);
        return Ok(ApiResponse<UserProfileDto>.Ok(updated, "Cập nhật hồ sơ thành công."));
    }

    /// <summary>
    /// Đổi mật khẩu tài khoản đang đăng nhập.
    /// </summary>
    [HttpPut("change-password")]
    public async Task<ActionResult<ApiResponse<object?>>> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var userId = User.GetUserId();
        await _userService.ChangePasswordAsync(userId, dto);
        return Ok(ApiResponse<object?>.Ok(null, "Đổi mật khẩu thành công."));
    }
}
