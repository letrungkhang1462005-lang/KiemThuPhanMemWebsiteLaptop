using LaptopStore.Api.DTOs.Common;
using LaptopStore.Api.DTOs.Users;
using LaptopStore.Api.Helpers;
using LaptopStore.Api.Models;
using LaptopStore.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LaptopStore.Api.Controllers;

[ApiController]
[Route("api/admin/users")]
[Authorize(Roles = RoleConstants.Admin)]
public class AdminUsersController : ControllerBase
{
    private readonly IUserService _userService;

    public AdminUsersController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// [ADMIN] Lấy danh sách tài khoản người dùng (hỗ trợ tìm kiếm, lọc trạng thái khóa, phân trang).
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<UserProfileDto>>>> GetUsers(
        [FromQuery] string? keyword,
        [FromQuery] bool? isLocked,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _userService.GetUsersForAdminAsync(keyword, isLocked, page, pageSize);
        return Ok(ApiResponse<PagedResult<UserProfileDto>>.Ok(result, "Lấy danh sách tài khoản thành công."));
    }

    /// <summary>
    /// [ADMIN] Xem chi tiết một tài khoản theo ID.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> GetUserById(int id)
    {
        var user = await _userService.GetUserByIdForAdminAsync(id);
        return Ok(ApiResponse<UserProfileDto>.Ok(user, "Lấy thông tin tài khoản thành công."));
    }

    /// <summary>
    /// [ADMIN] Khóa hoặc mở khóa tài khoản người dùng.
    /// </summary>
    [HttpPatch("{id:int}/lock")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> SetUserLock(int id, [FromBody] LockUserDto dto)
    {
        var adminUserId = User.GetUserId();
        var updated = await _userService.SetUserLockAsync(adminUserId, id, dto.IsLocked);
        var msg = dto.IsLocked ? "Đã khóa tài khoản người dùng." : "Đã mở khóa tài khoản người dùng.";
        return Ok(ApiResponse<UserProfileDto>.Ok(updated, msg));
    }
}
