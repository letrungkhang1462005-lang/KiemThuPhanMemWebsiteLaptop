using System.ComponentModel.DataAnnotations;

namespace LaptopStore.Api.Models;

/// <summary>
/// Thực thể Sản phẩm Laptop.
/// </summary>
public class Product
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Brand { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Cpu { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Ram { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Storage { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Gpu { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Screen { get; set; } = string.Empty;

    /// <summary>
    /// Giá bán laptop (VNĐ), lưu dạng decimal(18,2).
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Số lượng tồn kho hiện tại (>= 0).
    /// </summary>
    public int Stock { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public string? Description { get; set; }

    /// <summary>
    /// Hỗ trợ xóa mềm (IsActive = false) khi sản phẩm đã phát sinh trong đơn hàng cũ.
    /// </summary>
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
