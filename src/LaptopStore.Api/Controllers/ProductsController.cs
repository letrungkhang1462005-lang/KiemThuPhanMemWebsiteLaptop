using LaptopStore.Api.DTOs.Common;
using LaptopStore.Api.DTOs.Products;
using LaptopStore.Api.Models;
using LaptopStore.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LaptopStore.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    /// <summary>
    /// Tra cứu danh sách laptop (hỗ trợ tìm kiếm từ khóa, lọc hãng/RAM/giá, sắp xếp và phân trang).
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<ProductDto>>>> GetProducts([FromQuery] ProductQueryDto query)
    {
        var result = await _productService.GetProductsAsync(query);
        return Ok(ApiResponse<PagedResult<ProductDto>>.Ok(result, "Lấy danh sách sản phẩm thành công."));
    }

    /// <summary>
    /// Lấy danh sách các thương hiệu laptop đang kinh doanh.
    /// </summary>
    [HttpGet("brands")]
    public async Task<ActionResult<ApiResponse<List<string>>>> GetBrands()
    {
        var brands = await _productService.GetBrandsAsync();
        return Ok(ApiResponse<List<string>>.Ok(brands, "Lấy danh sách thương hiệu thành công."));
    }

    /// <summary>
    /// Xem chi tiết cấu hình một sản phẩm laptop theo ID.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<ProductDto>>> GetProductById(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        return Ok(ApiResponse<ProductDto>.Ok(product, "Lấy chi tiết sản phẩm thành công."));
    }

    /// <summary>
    /// [ADMIN] Thêm mới một sản phẩm laptop.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = RoleConstants.Admin)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> CreateProduct([FromBody] CreateUpdateProductDto dto)
    {
        var created = await _productService.CreateProductAsync(dto);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<ProductDto>.Ok(created, "Thêm sản phẩm laptop thành công."));
    }

    /// <summary>
    /// [ADMIN] Cập nhật thông tin và tồn kho sản phẩm laptop.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = RoleConstants.Admin)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> UpdateProduct(int id, [FromBody] CreateUpdateProductDto dto)
    {
        var updated = await _productService.UpdateProductAsync(id, dto);
        return Ok(ApiResponse<ProductDto>.Ok(updated, "Cập nhật sản phẩm laptop thành công."));
    }

    /// <summary>
    /// [ADMIN] Xóa sản phẩm laptop (tự động xóa mềm nếu sản phẩm đã có trong đơn hàng cũ).
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = RoleConstants.Admin)]
    public async Task<ActionResult<ApiResponse<object?>>> DeleteProduct(int id)
    {
        var message = await _productService.DeleteProductAsync(id);
        return Ok(ApiResponse<object?>.Ok(null, message));
    }
}
