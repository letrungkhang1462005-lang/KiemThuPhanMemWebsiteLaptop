using System.ComponentModel.DataAnnotations;

namespace LaptopStore.Api.DTOs.Cart;

public class AddToCartDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Mã sản phẩm không hợp lệ.")]
    public int ProductId { get; set; }

    [Range(1, 99, ErrorMessage = "Số lượng thêm vào giỏ phải từ 1 đến 99.")]
    public int Quantity { get; set; } = 1;
}

public class UpdateCartItemDto
{
    [Range(1, 99, ErrorMessage = "Số lượng cập nhật phải từ 1 đến 99.")]
    public int Quantity { get; set; }
}

public class CartItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int AvailableStock { get; set; }
    public bool IsProductActive { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}

public class CartDto
{
    public int CartId { get; set; }
    public int TotalItems => Items.Sum(x => x.Quantity);
    public decimal TotalAmount => Items.Sum(x => x.LineTotal);
    public List<CartItemDto> Items { get; set; } = new();
}
