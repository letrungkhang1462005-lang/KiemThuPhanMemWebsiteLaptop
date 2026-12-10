using LaptopStore.Api.DTOs.Auth;
using LaptopStore.Api.DTOs.Users;
using LaptopStore.Api.Helpers;
using LaptopStore.Api.Models;
using LaptopStore.Api.Repositories.Interfaces;
using LaptopStore.Api.Services.Interfaces;

namespace LaptopStore.Api.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly JwtTokenGenerator _jwtGenerator;

    public AuthService(IUserRepository userRepository, JwtTokenGenerator jwtGenerator)
    {
        _userRepository = userRepository;
        _jwtGenerator = jwtGenerator;
    }

    public async Task<UserProfileDto> RegisterAsync(RegisterDto dto)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

        if (await _userRepository.EmailExistsAsync(normalizedEmail))
        {
            throw new AppException("Email này đã được đăng ký trên hệ thống.", 409);
        }

        // Băm mật khẩu an toàn bằng BCrypt (WorkFactor mặc định = 11)
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = passwordHash,
            Phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim(),
            Address = string.IsNullOrWhiteSpace(dto.Address) ? null : dto.Address.Trim(),
            Role = RoleConstants.User,
            IsLocked = false,
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        return MapToProfileDto(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(normalizedEmail);

        // Không tiết lộ cụ thể sai Email hay sai Password để chống dò quét tài khoản (Account Enumeration)
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            throw new AppException("Email hoặc mật khẩu không chính xác.", 401);
        }

        // Kiểm tra trạng thái khóa tài khoản
        if (user.IsLocked)
        {
            throw new AppException("Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên.", 403);
        }

        var (token, expiresAt) = _jwtGenerator.GenerateToken(user);

        return new AuthResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = MapToProfileDto(user)
        };
    }

    public static UserProfileDto MapToProfileDto(User user) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        Phone = user.Phone,
        Address = user.Address,
        Role = user.Role,
        IsLocked = user.IsLocked,
        CreatedAt = user.CreatedAt
    };
}
