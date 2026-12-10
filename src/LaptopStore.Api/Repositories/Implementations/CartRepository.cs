using LaptopStore.Api.Data;
using LaptopStore.Api.Models;
using LaptopStore.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LaptopStore.Api.Repositories.Implementations;

public class CartRepository : ICartRepository
{
    private readonly AppDbContext _context;

    public CartRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Cart?> GetCartByUserIdAsync(int userId, bool createIfMissing = false)
    {
        var cart = await _context.Carts
            .Include(c => c.Items)
            .ThenInclude(ci => ci.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null && createIfMissing)
        {
            cart = new Cart
            {
                UserId = userId,
                UpdatedAt = DateTime.UtcNow
            };
            await _context.Carts.AddAsync(cart);
            await _context.SaveChangesAsync();
        }

        return cart;
    }

    public async Task RemoveProductFromAllCartsAsync(int productId)
    {
        var cartItems = await _context.CartItems
            .Where(ci => ci.ProductId == productId)
            .ToListAsync();

        if (cartItems.Count > 0)
        {
            _context.CartItems.RemoveRange(cartItems);
        }
    }

    public void RemoveCartItem(CartItem item) => _context.CartItems.Remove(item);

    public void ClearCartItems(IEnumerable<CartItem> items) => _context.CartItems.RemoveRange(items);

    public Task SaveChangesAsync() => _context.SaveChangesAsync();
}
