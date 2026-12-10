using System.ComponentModel.DataAnnotations;
using LaptopStore.Api.Helpers;

namespace LaptopStore.Api.DTOs.Users;

/// <summary>
/// Thông tin người dùng trả về cho Client (Tuyệt đối không chứa PasswordHash).
/// </summary>
public class UserProfileDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string Role { get; set; } = string.Empty;
    public bool IsLocked { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UpdateProfileDto
{
    [Required(ErrorMessage = "Họ tên không được để trống.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Họ tên phải từ 2 đến 100 ký tự.")]
    [NoHtmlScript]
    public string FullName { get; set; } = string.Empty;

    [RegularExpression(@"^(0|\+84)[0-9]{9,10}$", ErrorMessage = "Số điện thoại không hợp lệ (10-11 chữ số).")]
    public string? Phone { get; set; }

    [MaxLength(300, ErrorMessage = "Địa chỉ tối đa 300 ký tự.")]
    [NoHtmlScript]
    public string? Address { get; set; }
}

public class ChangePasswordDto
{
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại.")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu mới phải từ 6 đến 100 ký tự.")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu mới.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Xác nhận mật khẩu mới không khớp.")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}

public class LockUserDto
{
    [Required]
    public bool IsLocked { get; set; }
}
