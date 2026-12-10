namespace LaptopStore.Api.Models;

/// <summary>
/// Thực thể Giỏ hàng (quan hệ 1-1 với User).
/// </summary>
public class Cart
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}

/// <summary>
/// Chi tiết từng dòng sản phẩm trong giỏ hàng.
/// </summary>
public class CartItem
{
    public int Id { get; set; }

    public int CartId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Cart Cart { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
