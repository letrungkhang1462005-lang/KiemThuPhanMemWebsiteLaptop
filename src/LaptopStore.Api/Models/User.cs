using System.ComponentModel.DataAnnotations;

namespace LaptopStore.Api.Models;

/// <summary>
/// Thực thể Tài khoản người dùng (Khách hàng và Quản trị viên).
/// </summary>
public class User
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Chuỗi mật khẩu đã được băm bằng BCrypt (tuyệt đối không trả trực tiếp ra DTO/Response).
    /// </summary>
    [Required, MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Phone { get; set; }

    [MaxLength(300)]
    public string? Address { get; set; }

    [Required, MaxLength(20)]
    public string Role { get; set; } = RoleConstants.User;

    /// <summary>
    /// Cờ khóa tài khoản: true = bị Admin khóa, không thể đăng nhập hay thực hiện giao dịch.
    /// </summary>
    public bool IsLocked { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public Cart? Cart { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
