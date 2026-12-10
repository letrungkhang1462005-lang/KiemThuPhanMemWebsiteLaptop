using LaptopStore.Api.DTOs.Common;
using LaptopStore.Api.DTOs.Users;
using LaptopStore.Api.Helpers;
using LaptopStore.Api.Repositories.Interfaces;
using LaptopStore.Api.Services.Interfaces;

namespace LaptopStore.Api.Services.Implementations;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    /// <summary>
    /// Kiểm tra tài khoản còn tồn tại và chưa bị Admin khóa (chặn ngay cả khi JWT cũ vẫn còn hạn).
    /// </summary>
    public async Task EnsureActiveUserAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new AppException("Không tìm thấy tài khoản người dùng.", 404);

        if (user.IsLocked)
        {
            throw new AppException("Tài khoản của bạn đã bị khóa bởi quản trị viên.", 403);
        }
    }

    public async Task<UserProfileDto> GetProfileAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new AppException("Không tìm thấy thông tin người dùng.", 404);

        if (user.IsLocked)
        {
            throw new AppException("Tài khoản của bạn đã bị khóa bởi quản trị viên.", 403);
        }

        return AuthService.MapToProfileDto(user);
    }

    public async Task<UserProfileDto> UpdateProfileAsync(int userId, UpdateProfileDto dto)
    {
        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new AppException("Không tìm thấy thông tin người dùng.", 404);

        if (user.IsLocked)
        {
            throw new AppException("Tài khoản của bạn đã bị khóa, không thể cập nhật hồ sơ.", 403);
        }

        user.FullName = dto.FullName.Trim();
        user.Phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim();
        user.Address = string.IsNullOrWhiteSpace(dto.Address) ? null : dto.Address.Trim();
        user.UpdatedAt = DateTime.UtcNow;

        _userRepository.Update(user);
        await _userRepository.SaveChangesAsync();

        return AuthService.MapToProfileDto(user);
    }

    public async Task ChangePasswordAsync(int userId, ChangePasswordDto dto)
    {
        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new AppException("Không tìm thấy thông tin người dùng.", 404);

        if (user.IsLocked)
        {
            throw new AppException("Tài khoản của bạn đã bị khóa, không thể đổi mật khẩu.", 403);
        }

        if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
        {
            throw new AppException("Mật khẩu hiện tại không chính xác.", 400);
        }

        if (dto.CurrentPassword == dto.NewPassword)
        {
            throw new AppException("Mật khẩu mới không được trùng với mật khẩu hiện tại.", 400);
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;

        _userRepository.Update(user);
        await _userRepository.SaveChangesAsync();
    }

    public async Task<PagedResult<UserProfileDto>> GetUsersForAdminAsync(
        string? keyword, bool? isLocked, int page, int pageSize)
    {
        if (page < 1 || pageSize < 1 || pageSize > 50)
        {
            throw new AppException("Tham số phân trang không hợp lệ (page >= 1, 1 <= pageSize <= 50).", 400);
        }

        var (items, totalCount) = await _userRepository.GetPagedUsersAsync(keyword, isLocked, page, pageSize);

        return new PagedResult<UserProfileDto>
        {
            Items = items.Select(AuthService.MapToProfileDto),
            Page = page,
            PageSize = pageSize,
            TotalItems = totalCount
        };
    }

    public async Task<UserProfileDto> GetUserByIdForAdminAsync(int targetUserId)
    {
        var user = await _userRepository.GetByIdAsync(targetUserId)
            ?? throw new AppException("Không tìm thấy người dùng theo yêu cầu.", 404);

        return AuthService.MapToProfileDto(user);
    }

    public async Task<UserProfileDto> SetUserLockAsync(int adminUserId, int targetUserId, bool isLocked)
    {
        if (adminUserId == targetUserId)
        {
            throw new AppException("Quản trị viên không thể tự khóa hoặc mở khóa tài khoản của chính mình.", 400);
        }

        var targetUser = await _userRepository.GetByIdAsync(targetUserId)
            ?? throw new AppException("Không tìm thấy người dùng cần cập nhật trạng thái khóa.", 404);

        targetUser.IsLocked = isLocked;
        targetUser.UpdatedAt = DateTime.UtcNow;

        _userRepository.Update(targetUser);
        await _userRepository.SaveChangesAsync();

        return AuthService.MapToProfileDto(targetUser);
    }
}
