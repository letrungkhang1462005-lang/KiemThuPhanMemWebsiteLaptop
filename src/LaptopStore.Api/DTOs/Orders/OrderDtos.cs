using System.ComponentModel.DataAnnotations;
using LaptopStore.Api.Helpers;

namespace LaptopStore.Api.DTOs.Orders;

public class CreateOrderDto
{
    [Required(ErrorMessage = "Tên người nhận không được để trống.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên người nhận phải từ 2 đến 100 ký tự.")]
    [NoHtmlScript]
    public string ReceiverName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Số điện thoại người nhận không được để trống.")]
    [RegularExpression(@"^(0|\+84)[0-9]{9,10}$", ErrorMessage = "Số điện thoại người nhận không hợp lệ (10-11 chữ số).")]
    public string ReceiverPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Địa chỉ giao hàng không được để trống.")]
    [StringLength(300, MinimumLength = 5, ErrorMessage = "Địa chỉ giao hàng phải từ 5 đến 300 ký tự.")]
    [NoHtmlScript]
    public string ShippingAddress { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Ghi chú tối đa 500 ký tự.")]
    [NoHtmlScript]
    public string? Note { get; set; }
}

public class CancelOrderDto
{
    [MaxLength(300, ErrorMessage = "Lý do hủy tối đa 300 ký tự.")]
    [NoHtmlScript]
    public string? CancelReason { get; set; }
}

public class UpdateOrderStatusDto
{
    [Required(ErrorMessage = "Trạng thái mới không được để trống.")]
    public string Status { get; set; } = string.Empty;

    [MaxLength(300, ErrorMessage = "Lý do hủy tối đa 300 ký tự.")]
    [NoHtmlScript]
    public string? CancelReason { get; set; }
}

public class OrderItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}

public class OrderDto
{
    public int Id { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public string ReceiverName { get; set; } = string.Empty;
    public string ReceiverPhone { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
    public string? Note { get; set; }
    public string PaymentMethod { get; set; } = "COD";
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;
    public string? CancelReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
}
