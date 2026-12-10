using System.ComponentModel.DataAnnotations;
using LaptopStore.Api.Helpers;

namespace LaptopStore.Api.DTOs.Products;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Cpu { get; set; } = string.Empty;
    public string Ram { get; set; } = string.Empty;
    public string Storage { get; set; } = string.Empty;
    public string Gpu { get; set; } = string.Empty;
    public string Screen { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string? ImageUrl { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateUpdateProductDto
{
    [Required(ErrorMessage = "Tên laptop không được để trống.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Tên laptop phải từ 3 đến 200 ký tự.")]
    [NoHtmlScript]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Hãng sản xuất không được để trống.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Tên hãng phải từ 2 đến 50 ký tự.")]
    [NoHtmlScript]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Thông tin CPU không được để trống.")]
    [MaxLength(100)]
    [NoHtmlScript]
    public string Cpu { get; set; } = string.Empty;

    [Required(ErrorMessage = "Thông tin RAM không được để trống.")]
    [MaxLength(50)]
    [NoHtmlScript]
    public string Ram { get; set; } = string.Empty;

    [Required(ErrorMessage = "Thông tin ổ cứng không được để trống.")]
    [MaxLength(100)]
    [NoHtmlScript]
    public string Storage { get; set; } = string.Empty;

    [Required(ErrorMessage = "Thông tin GPU không được để trống.")]
    [MaxLength(100)]
    [NoHtmlScript]
    public string Gpu { get; set; } = string.Empty;

    [Required(ErrorMessage = "Thông tin màn hình không được để trống.")]
    [MaxLength(100)]
    [NoHtmlScript]
    public string Screen { get; set; } = string.Empty;

    [Range(typeof(decimal), "1000", "999999999", ErrorMessage = "Giá bán phải từ 1.000 đến 999.999.999 VNĐ.")]
    public decimal Price { get; set; }

    [Range(0, 100000, ErrorMessage = "Số lượng tồn kho phải từ 0 đến 100.000.")]
    public int Stock { get; set; }

    [MaxLength(500, ErrorMessage = "Đường dẫn ảnh tối đa 500 ký tự.")]
    [NoHtmlScript]
    public string? ImageUrl { get; set; }

    [MaxLength(4000, ErrorMessage = "Mô tả tối đa 4000 ký tự.")]
    [NoHtmlScript]
    public string? Description { get; set; }
}

public class ProductQueryDto
{
    public string? Keyword { get; set; }
    public string? Brand { get; set; }
    public string? Ram { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? SortBy { get; set; } = "newest";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 9;
}
