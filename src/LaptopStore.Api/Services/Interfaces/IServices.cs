using LaptopStore.Api.DTOs.Auth;
using LaptopStore.Api.DTOs.Cart;
using LaptopStore.Api.DTOs.Common;
using LaptopStore.Api.DTOs.Orders;
using LaptopStore.Api.DTOs.Products;
using LaptopStore.Api.DTOs.Users;

namespace LaptopStore.Api.Services.Interfaces;

public interface IAuthService
{
    Task<UserProfileDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}

public interface IUserService
{
    Task EnsureActiveUserAsync(int userId);
    Task<UserProfileDto> GetProfileAsync(int userId);
    Task<UserProfileDto> UpdateProfileAsync(int userId, UpdateProfileDto dto);
    Task ChangePasswordAsync(int userId, ChangePasswordDto dto);
    Task<PagedResult<UserProfileDto>> GetUsersForAdminAsync(string? keyword, bool? isLocked, int page, int pageSize);
    Task<UserProfileDto> GetUserByIdForAdminAsync(int targetUserId);
    Task<UserProfileDto> SetUserLockAsync(int adminUserId, int targetUserId, bool isLocked);
}

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetProductsAsync(ProductQueryDto query, bool includeInactive = false);
    Task<List<string>> GetBrandsAsync();
    Task<ProductDto> GetProductByIdAsync(int id, bool includeInactive = false);
    Task<ProductDto> CreateProductAsync(CreateUpdateProductDto dto);
    Task<ProductDto> UpdateProductAsync(int id, CreateUpdateProductDto dto);
    Task<string> DeleteProductAsync(int id);
}

public interface ICartService
{
    Task<CartDto> GetCartAsync(int userId);
    Task<CartDto> AddToCartAsync(int userId, AddToCartDto dto);
    Task<CartDto> UpdateCartItemAsync(int userId, int productId, UpdateCartItemDto dto);
    Task<CartDto> RemoveCartItemAsync(int userId, int productId);
    Task ClearCartAsync(int userId);
}

public interface IOrderService
{
    Task<OrderDto> CreateOrderFromCartAsync(int userId, CreateOrderDto dto);
    Task<PagedResult<OrderDto>> GetMyOrdersAsync(int userId, string? status, int page, int pageSize);
    Task<OrderDto> GetOrderByIdAsync(int requesterId, string requesterRole, int orderId);
    Task<OrderDto> CancelMyOrderAsync(int userId, int orderId, string? cancelReason);
    Task<PagedResult<OrderDto>> GetAllOrdersForAdminAsync(string? status, string? keyword, int page, int pageSize);
    Task<OrderDto> UpdateOrderStatusByAdminAsync(int orderId, UpdateOrderStatusDto dto);
}
