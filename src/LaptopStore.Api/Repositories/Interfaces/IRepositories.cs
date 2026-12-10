using LaptopStore.Api.DTOs.Products;
using LaptopStore.Api.Models;
using Microsoft.EntityFrameworkCore.Storage;

namespace LaptopStore.Api.Repositories.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
    Task<(List<User> Items, int TotalCount)> GetPagedUsersAsync(string? keyword, bool? isLocked, int page, int pageSize);
    Task AddAsync(User user);
    void Update(User user);
    Task SaveChangesAsync();
}

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id, bool includeInactive = false);
    Task<(List<Product> Items, int TotalCount)> GetPagedProductsAsync(ProductQueryDto query, bool includeInactive = false);
    Task<List<string>> GetDistinctBrandsAsync();
    Task<bool> HasOrderItemsAsync(int productId);
    Task AddAsync(Product product);
    void Update(Product product);
    void Delete(Product product);
    Task SaveChangesAsync();
}

public interface ICartRepository
{
    Task<Cart?> GetCartByUserIdAsync(int userId, bool createIfMissing = false);
    Task RemoveProductFromAllCartsAsync(int productId);
    void RemoveCartItem(CartItem item);
    void ClearCartItems(IEnumerable<CartItem> items);
    Task SaveChangesAsync();
}

public interface IOrderRepository
{
    Task<Order?> GetByIdWithDetailsAsync(int id);
    Task<(List<Order> Items, int TotalCount)> GetPagedOrdersAsync(int? userId, string? status, string? keyword, int page, int pageSize);
    Task AddAsync(Order order);
    Task SaveChangesAsync();
    Task<IDbContextTransaction> BeginTransactionAsync();
}
