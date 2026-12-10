using LaptopStore.Api.DTOs.Cart;
using LaptopStore.Api.DTOs.Common;
using LaptopStore.Api.Helpers;
using LaptopStore.Api.Models;
using LaptopStore.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LaptopStore.Api.Controllers;

[ApiController]
[Route("api/cart")]
[Authorize(Roles = $"{RoleConstants.User},{RoleConstants.Admin}")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    /// <summary>
    /// Xem giỏ hàng hiện tại của người dùng đang đăng nhập.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<CartDto>>> GetCart()
    {
        var userId = User.GetUserId();
        var cart = await _cartService.GetCartAsync(userId);
        return Ok(ApiResponse<CartDto>.Ok(cart, "Lấy thông tin giỏ hàng thành công."));
    }

    /// <summary>
    /// Thêm sản phẩm vào giỏ hàng (cộng dồn nếu đã tồn tại và kiểm tra không vượt tồn kho).
    /// </summary>
    [HttpPost("items")]
    public async Task<ActionResult<ApiResponse<CartDto>>> AddToCart([FromBody] AddToCartDto dto)
    {
        var userId = User.GetUserId();
        var cart = await _cartService.AddToCartAsync(userId, dto);
        return Ok(ApiResponse<CartDto>.Ok(cart, "Đã thêm sản phẩm vào giỏ hàng."));
    }

    /// <summary>
    /// Cập nhật số lượng của một sản phẩm trong giỏ hàng.
    /// </summary>
    [HttpPut("items/{productId:int}")]
    public async Task<ActionResult<ApiResponse<CartDto>>> UpdateCartItem(int productId, [FromBody] UpdateCartItemDto dto)
    {
        var userId = User.GetUserId();
        var cart = await _cartService.UpdateCartItemAsync(userId, productId, dto);
        return Ok(ApiResponse<CartDto>.Ok(cart, "Đã cập nhật số lượng sản phẩm trong giỏ hàng."));
    }

    /// <summary>
    /// Xóa một sản phẩm khỏi giỏ hàng.
    /// </summary>
    [HttpDelete("items/{productId:int}")]
    public async Task<ActionResult<ApiResponse<CartDto>>> RemoveCartItem(int productId)
    {
        var userId = User.GetUserId();
        var cart = await _cartService.RemoveCartItemAsync(userId, productId);
        return Ok(ApiResponse<CartDto>.Ok(cart, "Đã xóa sản phẩm khỏi giỏ hàng."));
    }

    /// <summary>
    /// Làm trống toàn bộ giỏ hàng.
    /// </summary>
    [HttpDelete]
    public async Task<ActionResult<ApiResponse<object?>>> ClearCart()
    {
        var userId = User.GetUserId();
        await _cartService.ClearCartAsync(userId);
        return Ok(ApiResponse<object?>.Ok(null, "Đã làm trống giỏ hàng."));
    }
}
