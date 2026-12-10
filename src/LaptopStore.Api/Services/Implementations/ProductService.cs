using LaptopStore.Api.DTOs.Common;
using LaptopStore.Api.DTOs.Products;
using LaptopStore.Api.Helpers;
using LaptopStore.Api.Models;
using LaptopStore.Api.Repositories.Interfaces;
using LaptopStore.Api.Services.Interfaces;

namespace LaptopStore.Api.Services.Implementations;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICartRepository _cartRepository;

    public ProductService(IProductRepository productRepository, ICartRepository cartRepository)
    {
        _productRepository = productRepository;
        _cartRepository = cartRepository;
    }

    public async Task<PagedResult<ProductDto>> GetProductsAsync(ProductQueryDto query, bool includeInactive = false)
    {
        if (query.Page < 1 || query.PageSize < 1 || query.PageSize > 50)
        {
            throw new AppException("Tham số phân trang không hợp lệ (page >= 1, 1 <= pageSize <= 50).", 400);
        }

        if (query.MinPrice.HasValue && query.MinPrice.Value < 0)
        {
            throw new AppException("Giá tối thiểu (minPrice) không được nhỏ hơn 0.", 400);
        }

        if (query.MaxPrice.HasValue && query.MaxPrice.Value < 0)
        {
            throw new AppException("Giá tối đa (maxPrice) không được nhỏ hơn 0.", 400);
        }

        if (query.MinPrice.HasValue && query.MaxPrice.HasValue && query.MinPrice.Value > query.MaxPrice.Value)
        {
            throw new AppException("Giá tối thiểu (minPrice) không được lớn hơn giá tối đa (maxPrice).", 400);
        }

        var (items, totalCount) = await _productRepository.GetPagedProductsAsync(query, includeInactive);

        return new PagedResult<ProductDto>
        {
            Items = items.Select(MapToDto),
            Page = query.Page,
            PageSize = query.PageSize,
            TotalItems = totalCount
        };
    }

    public Task<List<string>> GetBrandsAsync() => _productRepository.GetDistinctBrandsAsync();

    public async Task<ProductDto> GetProductByIdAsync(int id, bool includeInactive = false)
    {
        if (id <= 0)
        {
            throw new AppException("Mã sản phẩm không hợp lệ.", 400);
        }

        var product = await _productRepository.GetByIdAsync(id, includeInactive)
            ?? throw new AppException($"Không tìm thấy laptop có mã #{id}.", 404);

        return MapToDto(product);
    }

    public async Task<ProductDto> CreateProductAsync(CreateUpdateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name.Trim(),
            Brand = dto.Brand.Trim(),
            Cpu = dto.Cpu.Trim(),
            Ram = dto.Ram.Trim(),
            Storage = dto.Storage.Trim(),
            Gpu = dto.Gpu.Trim(),
            Screen = dto.Screen.Trim(),
            Price = dto.Price,
            Stock = dto.Stock,
            ImageUrl = string.IsNullOrWhiteSpace(dto.ImageUrl)
                ? $"https://placehold.co/600x400/1e293b/38bdf8?text={Uri.EscapeDataString(dto.Brand.Trim())}"
                : dto.ImageUrl.Trim(),
            Description = dto.Description?.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _productRepository.AddAsync(product);
        await _productRepository.SaveChangesAsync();

        return MapToDto(product);
    }

    public async Task<ProductDto> UpdateProductAsync(int id, CreateUpdateProductDto dto)
    {
        var product = await _productRepository.GetByIdAsync(id, includeInactive: true)
            ?? throw new AppException($"Không tìm thấy laptop có mã #{id} để cập nhật.", 404);

        product.Name = dto.Name.Trim();
        product.Brand = dto.Brand.Trim();
        product.Cpu = dto.Cpu.Trim();
        product.Ram = dto.Ram.Trim();
        product.Storage = dto.Storage.Trim();
        product.Gpu = dto.Gpu.Trim();
        product.Screen = dto.Screen.Trim();
        product.Price = dto.Price;
        product.Stock = dto.Stock;
        if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
        {
            product.ImageUrl = dto.ImageUrl.Trim();
        }
        product.Description = dto.Description?.Trim();
        product.IsActive = true;
        product.UpdatedAt = DateTime.UtcNow;

        _productRepository.Update(product);
        await _productRepository.SaveChangesAsync();

        return MapToDto(product);
    }

    public async Task<string> DeleteProductAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id, includeInactive: true)
            ?? throw new AppException($"Không tìm thấy laptop có mã #{id} để xóa.", 404);

        // Xóa sản phẩm khỏi toàn bộ giỏ hàng chưa thanh toán để tránh đặt hàng sản phẩm đã xóa
        await _cartRepository.RemoveProductFromAllCartsAsync(id);

        // Nếu laptop đã từng nằm trong đơn hàng cũ -> xóa mềm để bảo toàn toàn vẹn khóa ngoại (FK)
        var hasOrders = await _productRepository.HasOrderItemsAsync(id);
        if (hasOrders)
        {
            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;
            _productRepository.Update(product);
            await _productRepository.SaveChangesAsync();
            return "Sản phẩm đã phát sinh trong đơn hàng lịch sử nên được chuyển sang trạng thái ngừng kinh doanh (xóa mềm).";
        }

        _productRepository.Delete(product);
        await _productRepository.SaveChangesAsync();
        return "Đã xóa sản phẩm thành công.";
    }

    private static ProductDto MapToDto(Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Brand = p.Brand,
        Cpu = p.Cpu,
        Ram = p.Ram,
        Storage = p.Storage,
        Gpu = p.Gpu,
        Screen = p.Screen,
        Price = p.Price,
        Stock = p.Stock,
        ImageUrl = p.ImageUrl,
        Description = p.Description,
        IsActive = p.IsActive,
        CreatedAt = p.CreatedAt
    };
}
