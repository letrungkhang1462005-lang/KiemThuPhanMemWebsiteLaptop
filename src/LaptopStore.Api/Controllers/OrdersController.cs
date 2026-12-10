using LaptopStore.Api.DTOs.Common;
using LaptopStore.Api.DTOs.Orders;
using LaptopStore.Api.Helpers;
using LaptopStore.Api.Models;
using LaptopStore.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LaptopStore.Api.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize(Roles = $"{RoleConstants.User},{RoleConstants.Admin}")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>
    /// Tạo đơn đặt hàng mới từ giỏ hàng (thanh toán COD, kiểm tra và trừ tồn kho bằng Transaction).
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<OrderDto>>> CreateOrder([FromBody] CreateOrderDto dto)
    {
        var userId = User.GetUserId();
        var order = await _orderService.CreateOrderFromCartAsync(userId, dto);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<OrderDto>.Ok(order, "Đặt hàng thành công."));
    }

    /// <summary>
    /// Xem lịch sử đơn hàng của cá nhân đang đăng nhập.
    /// </summary>
    [HttpGet("my-orders")]
    public async Task<ActionResult<ApiResponse<PagedResult<OrderDto>>>> GetMyOrders(
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var userId = User.GetUserId();
        var result = await _orderService.GetMyOrdersAsync(userId, status, page, pageSize);
        return Ok(ApiResponse<PagedResult<OrderDto>>.Ok(result, "Lấy lịch sử đơn hàng thành công."));
    }

    /// <summary>
    /// Xem chi tiết một đơn hàng (User chỉ xem được đơn của mình, Admin xem được tất cả).
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> GetOrderById(int id)
    {
        var userId = User.GetUserId();
        var role = User.GetUserRole();
        var order = await _orderService.GetOrderByIdAsync(userId, role, id);
        return Ok(ApiResponse<OrderDto>.Ok(order, "Lấy chi tiết đơn hàng thành công."));
    }

    /// <summary>
    /// Hủy đơn hàng của cá nhân (chỉ áp dụng khi đơn còn ở trạng thái 'Chờ xác nhận' - Pending).
    /// </summary>
    [HttpPatch("{id:int}/cancel")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> CancelMyOrder(int id, [FromBody] CancelOrderDto? dto)
    {
        var userId = User.GetUserId();
        var order = await _orderService.CancelMyOrderAsync(userId, id, dto?.CancelReason);
        return Ok(ApiResponse<OrderDto>.Ok(order, "Đã hủy đơn hàng và hoàn lại tồn kho thành công."));
    }
}
