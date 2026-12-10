using System.ComponentModel.DataAnnotations;

namespace LaptopStore.Api.Models;

/// <summary>
/// Thực thể Đơn đặt hàng.
/// </summary>
public class Order
{
    public int Id { get; set; }

    [Required, MaxLength(30)]
    public string OrderCode { get; set; } = string.Empty;

    public int UserId { get; set; }

    [Required, MaxLength(100)]
    public string ReceiverName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string ReceiverPhone { get; set; } = string.Empty;

    [Required, MaxLength(300)]
    public string ShippingAddress { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Note { get; set; }

    [Required, MaxLength(20)]
    public string PaymentMethod { get; set; } = "COD";

    public decimal TotalAmount { get; set; }

    [Required, MaxLength(30)]
    public string Status { get; set; } = OrderStatusConstants.Pending;

    [MaxLength(300)]
    public string? CancelReason { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}

/// <summary>
/// Chi tiết sản phẩm trong đơn hàng (lưu snapshot tên và đơn giá tại thời điểm mua).
/// </summary>
public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    [Required, MaxLength(200)]
    public string ProductName { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal LineTotal { get; set; }

    // Navigation properties
    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
