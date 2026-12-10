namespace LaptopStore.Api.Models;

/// <summary>
/// Hằng số định nghĩa phân quyền trong hệ thống.
/// </summary>
public static class RoleConstants
{
    public const string Admin = "ADMIN";
    public const string User = "USER";
}

/// <summary>
/// Hằng số định nghĩa máy trạng thái đơn hàng.
/// Luồng chuẩn: Pending (Chờ xác nhận) -> Shipping (Đang giao) -> Completed (Hoàn thành) / Cancelled (Đã hủy).
/// </summary>
public static class OrderStatusConstants
{
    public const string Pending = "Pending";
    public const string Shipping = "Shipping";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";

    public static readonly string[] AllStatuses = { Pending, Shipping, Completed, Cancelled };

    public static string ToVietnamese(string status) => status switch
    {
        Pending => "Chờ xác nhận",
        Shipping => "Đang giao",
        Completed => "Hoàn thành",
        Cancelled => "Đã hủy",
        _ => status
    };
}
