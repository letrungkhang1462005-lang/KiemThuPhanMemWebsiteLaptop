using LaptopStore.Api.DTOs.Common;
using LaptopStore.Api.DTOs.Orders;
using LaptopStore.Api.Models;
using LaptopStore.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LaptopStore.Api.Controllers;

[ApiController]
[Route("api/admin/orders")]
[Authorize(Roles = RoleConstants.Admin)]
public class AdminOrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public AdminOrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>
    /// [ADMIN] Lấy toàn bộ danh sách đơn hàng trên hệ thống (lọc trạng thái, tìm kiếm, phân trang).
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<OrderDto>>>> GetAllOrders(
        [FromQuery] string? status,
        [FromQuery] string? keyword,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _orderService.GetAllOrdersForAdminAsync(status, keyword, page, pageSize);
        return Ok(ApiResponse<PagedResult<OrderDto>>.Ok(result, "Lấy danh sách đơn hàng thành công."));
    }

    /// <summary>
    /// [ADMIN] Cập nhật trạng thái đơn hàng (Pending -> Shipping -> Completed / Cancelled).
    /// </summary>
    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto dto)
    {
        var updated = await _orderService.UpdateOrderStatusByAdminAsync(id, dto);
        return Ok(ApiResponse<OrderDto>.Ok(updated, $"Đã cập nhật trạng thái đơn hàng sang '{updated.StatusText}'."));
    }
}
