using LaptopStore.Api.DTOs.Cart;
using LaptopStore.Api.Helpers;
using LaptopStore.Api.Models;
using LaptopStore.Api.Repositories.Interfaces;
using LaptopStore.Api.Services.Interfaces;

namespace LaptopStore.Api.Services.Implementations;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUserService _userService;

    public CartService(
        ICartRepository cartRepository,
        IProductRepository productRepository,
        IUserService userService)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _userService = userService;
    }

    public async Task<CartDto> GetCartAsync(int userId)
    {
        await _userService.EnsureActiveUserAsync(userId);
        var cart = await _cartRepository.GetCartByUserIdAsync(userId, createIfMissing: true);
        return MapCartToDto(cart!);
    }

    public async Task<CartDto> AddToCartAsync(int userId, AddToCartDto dto)
    {
        await _userService.EnsureActiveUserAsync(userId);

        var product = await _productRepository.GetByIdAsync(dto.ProductId, includeInactive: false)
            ?? throw new AppException("Sản phẩm không tồn tại hoặc đã ngừng kinh doanh.", 404);

        if (product.Stock <= 0)
        {
            throw new AppException($"Sản phẩm '{product.Name}' hiện đã hết hàng.", 400);
        }

        var cart = await _cartRepository.GetCartByUserIdAsync(userId, createIfMissing: true);
        var existingItem = cart!.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);

        var totalRequestedQty = (existingItem?.Quantity ?? 0) + dto.Quantity;
        if (totalRequestedQty > product.Stock)
        {
            throw new AppException(
                $"Số lượng yêu cầu ({totalRequestedQty}) vượt quá tồn kho hiện có ({product.Stock}) của '{product.Name}'.",
                400);
        }

        if (existingItem != null)
        {
            existingItem.Quantity = totalRequestedQty;
        }
        else
        {
            cart.Items.Add(new CartItem
            {
                CartId = cart.Id,
                ProductId = product.Id,
                Quantity = dto.Quantity,
                CreatedAt = DateTime.UtcNow,
                Product = product
            });
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await _cartRepository.SaveChangesAsync();

        var refreshedCart = await _cartRepository.GetCartByUserIdAsync(userId, createIfMissing: false);
        return MapCartToDto(refreshedCart!);
    }

    public async Task<CartDto> UpdateCartItemAsync(int userId, int productId, UpdateCartItemDto dto)
    {
        await _userService.EnsureActiveUserAsync(userId);

        var cart = await _cartRepository.GetCartByUserIdAsync(userId, createIfMissing: false);
        var item = cart?.Items.FirstOrDefault(i => i.ProductId == productId)
            ?? throw new AppException("Sản phẩm này không có trong giỏ hàng của bạn.", 404);

        var product = await _productRepository.GetByIdAsync(productId, includeInactive: false)
            ?? throw new AppException("Sản phẩm không tồn tại hoặc đã ngừng kinh doanh.", 404);

        if (dto.Quantity > product.Stock)
        {
            throw new AppException(
                $"Số lượng cập nhật ({dto.Quantity}) vượt quá tồn kho hiện có ({product.Stock}) của '{product.Name}'.",
                400);
        }

        item.Quantity = dto.Quantity;
        cart!.UpdatedAt = DateTime.UtcNow;
        await _cartRepository.SaveChangesAsync();

        return MapCartToDto(cart);
    }

    public async Task<CartDto> RemoveCartItemAsync(int userId, int productId)
    {
        await _userService.EnsureActiveUserAsync(userId);

        var cart = await _cartRepository.GetCartByUserIdAsync(userId, createIfMissing: false);
        var item = cart?.Items.FirstOrDefault(i => i.ProductId == productId)
            ?? throw new AppException("Sản phẩm cần xóa không có trong giỏ hàng.", 404);

        _cartRepository.RemoveCartItem(item);
        cart!.UpdatedAt = DateTime.UtcNow;
        await _cartRepository.SaveChangesAsync();

        var refreshedCart = await _cartRepository.GetCartByUserIdAsync(userId, createIfMissing: true);
        return MapCartToDto(refreshedCart!);
    }

    public async Task ClearCartAsync(int userId)
    {
        await _userService.EnsureActiveUserAsync(userId);

        var cart = await _cartRepository.GetCartByUserIdAsync(userId, createIfMissing: false);
        if (cart != null && cart.Items.Count > 0)
        {
            _cartRepository.ClearCartItems(cart.Items);
            cart.UpdatedAt = DateTime.UtcNow;
            await _cartRepository.SaveChangesAsync();
        }
    }

    private static CartDto MapCartToDto(Cart cart) => new()
    {
        CartId = cart.Id,
        Items = cart.Items
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => new CartItemDto
            {
                ProductId = i.ProductId,
                ProductName = i.Product.Name,
                Brand = i.Product.Brand,
                ImageUrl = i.Product.ImageUrl,
                UnitPrice = i.Product.Price,
                Quantity = i.Quantity,
                AvailableStock = i.Product.Stock,
                IsProductActive = i.Product.IsActive
            })
            .ToList()
    };
}
