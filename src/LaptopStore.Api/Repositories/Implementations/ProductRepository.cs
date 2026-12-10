using LaptopStore.Api.Data;
using LaptopStore.Api.DTOs.Products;
using LaptopStore.Api.Models;
using LaptopStore.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LaptopStore.Api.Repositories.Implementations;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Product?> GetByIdAsync(int id, bool includeInactive = false)
    {
        var query = _context.Products.AsQueryable();
        if (!includeInactive)
        {
            query = query.Where(p => p.IsActive);
        }
        return query.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<(List<Product> Items, int TotalCount)> GetPagedProductsAsync(
        ProductQueryDto filter, bool includeInactive = false)
    {
        var query = _context.Products.AsNoTracking().AsQueryable();

        if (!includeInactive)
        {
            query = query.Where(p => p.IsActive);
        }

        // Tìm kiếm theo từ khóa trong Tên, CPU, GPU, Mô tả
        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var kw = filter.Keyword.Trim().ToLower();
            query = query.Where(p =>
                p.Name.ToLower().Contains(kw) ||
                p.Brand.ToLower().Contains(kw) ||
                p.Cpu.ToLower().Contains(kw) ||
                p.Gpu.ToLower().Contains(kw) ||
                (p.Description != null && p.Description.ToLower().Contains(kw)));
        }

        // Lọc theo Hãng
        if (!string.IsNullOrWhiteSpace(filter.Brand))
        {
            var brand = filter.Brand.Trim().ToLower();
            query = query.Where(p => p.Brand.ToLower() == brand);
        }

        // Lọc theo dung lượng RAM (ví dụ "16GB" khớp với "16GB DDR5", không khớp nhầm "116GB")
        if (!string.IsNullOrWhiteSpace(filter.Ram))
        {
            var ram = filter.Ram.Trim().ToLower();
            query = query.Where(p =>
                p.Ram.ToLower().StartsWith(ram) ||
                p.Ram.ToLower().Contains(" " + ram));
        }

        // Lọc theo khoảng giá
        if (filter.MinPrice.HasValue)
        {
            query = query.Where(p => p.Price >= filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= filter.MaxPrice.Value);
        }

        // Sắp xếp
        query = (filter.SortBy?.ToLower()) switch
        {
            "price_asc" => query.OrderBy(p => p.Price).ThenByDescending(p => p.Id),
            "price_desc" => query.OrderByDescending(p => p.Price).ThenByDescending(p => p.Id),
            "name_asc" => query.OrderBy(p => p.Name),
            "name_desc" => query.OrderByDescending(p => p.Name),
            _ => query.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
        };

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public Task<List<string>> GetDistinctBrandsAsync() =>
        _context.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .Select(p => p.Brand)
            .Distinct()
            .OrderBy(b => b)
            .ToListAsync();

    public Task<bool> HasOrderItemsAsync(int productId) =>
        _context.OrderItems.AnyAsync(oi => oi.ProductId == productId);

    public async Task AddAsync(Product product) => await _context.Products.AddAsync(product);

    public void Update(Product product) => _context.Products.Update(product);

    public void Delete(Product product) => _context.Products.Remove(product);

    public Task SaveChangesAsync() => _context.SaveChangesAsync();
}
