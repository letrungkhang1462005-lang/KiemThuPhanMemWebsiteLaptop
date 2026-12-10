namespace LaptopStore.Api.DTOs.Common;

/// <summary>
/// Cấu trúc JSON phản hồi thống nhất cho toàn bộ API: { success, message, data }.
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }

    public static ApiResponse<T> Ok(T? data, string message = "Thao tác thành công") => new()
    {
        Success = true,
        Message = message,
        Data = data
    };

    public static ApiResponse<T> Fail(string message, T? data = default) => new()
    {
        Success = false,
        Message = message,
        Data = data
    };
}

/// <summary>
/// Cấu trúc dữ liệu phân trang dùng chung cho danh sách Sản phẩm, Đơn hàng, Người dùng.
/// </summary>
public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalItems / PageSize) : 0;
}
