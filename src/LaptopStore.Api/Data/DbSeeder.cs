using LaptopStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LaptopStore.Api.Data;

/// <summary>
/// Khởi tạo dữ liệu mẫu ban đầu cho hệ thống (Tài khoản Admin/User, 18 Laptop đa dạng cấu hình và Đơn hàng mẫu).
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // 1. Seed Users (1 Admin, 1 User hoạt động, 1 User bị khóa để phục vụ kiểm thử)
        if (!await context.Users.AnyAsync())
        {
            var users = new List<User>
            {
                new()
                {
                    FullName = "Quản Trị Viên Hệ Thống",
                    Email = "admin@laptopstore.vn",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Phone = "0909000111",
                    Address = "Tòa nhà Bitexco, Quận 1, TP. Hồ Chí Minh",
                    Role = RoleConstants.Admin,
                    IsLocked = false,
                    CreatedAt = DateTime.UtcNow.AddDays(-30)
                },
                new()
                {
                    FullName = "Nguyễn Minh Khoa",
                    Email = "khachhang1@laptopstore.vn",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
                    Phone = "0912345678",
                    Address = "45 Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh",
                    Role = RoleConstants.User,
                    IsLocked = false,
                    CreatedAt = DateTime.UtcNow.AddDays(-15)
                },
                new()
                {
                    FullName = "Trần Hoàng Nam (Tài khoản bị khóa)",
                    Email = "locked@laptopstore.vn",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
                    Phone = "0987654321",
                    Address = "88 Cầu Giấy, Hà Nội",
                    Role = RoleConstants.User,
                    IsLocked = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-10)
                }
            };

            await context.Users.AddRangeAsync(users);
            await context.SaveChangesAsync();
        }

        // 2. Seed 18 Sản phẩm Laptop mẫu (>= 15 sản phẩm theo yêu cầu đề tài)
        if (!await context.Products.AnyAsync())
        {
            var baseTime = DateTime.UtcNow.AddDays(-20);
            var products = new List<Product>
            {
                new()
                {
                    Name = "ASUS ROG Strix G16 G614JU-N3135W",
                    Brand = "ASUS",
                    Cpu = "Intel Core i7-13650HX (14 nhân 20 luồng)",
                    Ram = "16GB DDR5 4800MHz",
                    Storage = "512GB SSD NVMe PCIe 4.0",
                    Gpu = "NVIDIA GeForce RTX 4050 6GB",
                    Screen = "16 inch FHD+ 165Hz 100% sRGB",
                    Price = 31990000m,
                    Stock = 15,
                    ImageUrl = "https://placehold.co/600x400/0f172a/38bdf8?text=ASUS+ROG+Strix+G16",
                    Description = "Laptop gaming hiệu năng cao dòng ROG Strix với hệ thống tản nhiệt 3 quạt Tri-Fan.",
                    CreatedAt = baseTime.AddHours(1)
                },
                new()
                {
                    Name = "ASUS Vivobook 15 OLED A1505VA",
                    Brand = "ASUS",
                    Cpu = "Intel Core i5-13500H",
                    Ram = "16GB DDR4 3200MHz",
                    Storage = "512GB SSD NVMe",
                    Gpu = "Intel Iris Xe Graphics",
                    Screen = "15.6 inch 2.8K OLED 120Hz",
                    Price = 17990000m,
                    Stock = 25,
                    ImageUrl = "https://placehold.co/600x400/1e293b/60a5fa?text=ASUS+Vivobook+15+OLED",
                    Description = "Laptop văn phòng màn hình OLED rực rỡ đạt chuẩn màu PANTONE Validated.",
                    CreatedAt = baseTime.AddHours(2)
                },
                new()
                {
                    Name = "ASUS Zenbook 14 OLED UX3405MA",
                    Brand = "ASUS",
                    Cpu = "Intel Core Ultra 7 155H",
                    Ram = "32GB LPDDR5x",
                    Storage = "1TB SSD NVMe PCIe 4.0",
                    Gpu = "Intel Arc Graphics",
                    Screen = "14 inch 3K OLED 120Hz",
                    Price = 33490000m,
                    Stock = 10,
                    ImageUrl = "https://placehold.co/600x400/0f172a/818cf8?text=ASUS+Zenbook+14+OLED",
                    Description = "Ultrabook AI mỏng nhẹ 1.2kg, khung kim loại nguyên khối sang trọng, pin 75Wh.",
                    CreatedAt = baseTime.AddHours(3)
                },
                new()
                {
                    Name = "Dell Inspiron 15 3530 i5",
                    Brand = "Dell",
                    Cpu = "Intel Core i5-1335U",
                    Ram = "8GB DDR4 3200MHz",
                    Storage = "512GB SSD NVMe",
                    Gpu = "Intel UHD Graphics",
                    Screen = "15.6 inch FHD 120Hz",
                    Price = 15490000m,
                    Stock = 30,
                    ImageUrl = "https://placehold.co/600x400/1e3a8a/93c5fd?text=Dell+Inspiron+15+3530",
                    Description = "Laptop học tập - văn phòng bền bỉ của Dell, màn hình tần số quét 120Hz mượt mà.",
                    CreatedAt = baseTime.AddHours(4)
                },
                new()
                {
                    Name = "Dell XPS 14 9440 Core Ultra 7",
                    Brand = "Dell",
                    Cpu = "Intel Core Ultra 7 155H",
                    Ram = "32GB LPDDR5x 7467MHz",
                    Storage = "1TB SSD NVMe PCIe 4.0",
                    Gpu = "NVIDIA GeForce RTX 4050 6GB",
                    Screen = "14.5 inch 3.2K OLED Touch 120Hz",
                    Price = 58990000m,
                    Stock = 6,
                    ImageUrl = "https://placehold.co/600x400/111827/f8fafc?text=Dell+XPS+14+9440",
                    Description = "Tuyệt tác thiết kế nhôm CNC và kính Gorilla Glass Victus dành cho doanh nhân sáng tạo.",
                    CreatedAt = baseTime.AddHours(5)
                },
                new()
                {
                    Name = "Dell Gaming G15 5530 RTX 4060",
                    Brand = "Dell",
                    Cpu = "Intel Core i7-13650HX",
                    Ram = "16GB DDR5 4800MHz",
                    Storage = "1TB SSD NVMe",
                    Gpu = "NVIDIA GeForce RTX 4060 8GB",
                    Screen = "15.6 inch FHD 165Hz",
                    Price = 32990000m,
                    Stock = 12,
                    ImageUrl = "https://placehold.co/600x400/172554/38bdf8?text=Dell+Gaming+G15",
                    Description = "Chiến binh gaming bền bỉ thừa hưởng công nghệ tản nhiệt từ dòng Alienware.",
                    CreatedAt = baseTime.AddHours(6)
                },
                new()
                {
                    Name = "Lenovo Legion 5 Pro 16IRX9",
                    Brand = "Lenovo",
                    Cpu = "Intel Core i9-14900HX",
                    Ram = "32GB DDR5 5600MHz",
                    Storage = "1TB SSD NVMe PCIe 4.0",
                    Gpu = "NVIDIA GeForce RTX 4070 8GB",
                    Screen = "16 inch WQXGA 240Hz 500 nits",
                    Price = 49990000m,
                    Stock = 8,
                    ImageUrl = "https://placehold.co/600x400/090d16/34d399?text=Lenovo+Legion+5+Pro",
                    Description = "Laptop gaming - đồ họa chuyên nghiệp với chip i9 thế hệ 14 và màn hình chuẩn màu.",
                    CreatedAt = baseTime.AddHours(7)
                },
                new()
                {
                    Name = "Lenovo ThinkPad X1 Carbon Gen 12",
                    Brand = "Lenovo",
                    Cpu = "Intel Core Ultra 7 165U vPro",
                    Ram = "32GB LPDDR5x",
                    Storage = "1TB SSD NVMe",
                    Gpu = "Intel Graphics",
                    Screen = "14 inch 2.8K OLED Anti-Glare",
                    Price = 52900000m,
                    Stock = 5,
                    ImageUrl = "https://placehold.co/600x400/18181b/f43f5e?text=ThinkPad+X1+Carbon+G12",
                    Description = "Biểu tượng laptop doanh nhân siêu bền chuẩn quân đội MIL-STD-810H, nặng chỉ 1.09kg.",
                    CreatedAt = baseTime.AddHours(8)
                },
                new()
                {
                    Name = "Lenovo IdeaPad Slim 3 15IAH8",
                    Brand = "Lenovo",
                    Cpu = "Intel Core i5-12450H",
                    Ram = "8GB LPDDR5",
                    Storage = "512GB SSD NVMe",
                    Gpu = "Intel UHD Graphics",
                    Screen = "15.6 inch FHD IPS",
                    Price = 12490000m,
                    Stock = 22,
                    ImageUrl = "https://placehold.co/600x400/334155/e2e8f0?text=Lenovo+IdeaPad+Slim+3",
                    Description = "Lựa chọn kinh tế tối ưu cho sinh viên và nhân viên văn phòng.",
                    CreatedAt = baseTime.AddHours(9)
                },
                new()
                {
                    Name = "Apple MacBook Air 13 M3 2024",
                    Brand = "Apple",
                    Cpu = "Apple M3 (8-core CPU)",
                    Ram = "16GB Unified Memory",
                    Storage = "512GB SSD",
                    Gpu = "Apple M3 10-core GPU",
                    Screen = "13.6 inch Liquid Retina",
                    Price = 31990000m,
                    Stock = 18,
                    ImageUrl = "https://placehold.co/600x400/1e293b/f8fafc?text=MacBook+Air+13+M3",
                    Description = "Thiết kế không quạt siêu êm ái, thời lượng pin lên đến 18 giờ làm việc liên tục.",
                    CreatedAt = baseTime.AddHours(10)
                },
                new()
                {
                    Name = "Apple MacBook Pro 16 M3 Max",
                    Brand = "Apple",
                    Cpu = "Apple M3 Max (16-core CPU)",
                    Ram = "64GB Unified Memory",
                    Storage = "2TB SSD",
                    Gpu = "Apple M3 Max 40-core GPU",
                    Screen = "16.2 inch Liquid Retina XDR 120Hz",
                    Price = 89990000m,
                    Stock = 3,
                    ImageUrl = "https://placehold.co/600x400/020617/e2e8f0?text=MacBook+Pro+16+M3+Max",
                    Description = "Trạm làm việc di động đỉnh cao dành cho kỹ sư AI, dựng phim 8K và lập trình viên.",
                    CreatedAt = baseTime.AddHours(11)
                },
                new()
                {
                    Name = "HP Pavilion 15-eg3091TU",
                    Brand = "HP",
                    Cpu = "Intel Core i7-1355U",
                    Ram = "16GB DDR4 3200MHz",
                    Storage = "512GB SSD NVMe",
                    Gpu = "Intel Iris Xe Graphics",
                    Screen = "15.6 inch FHD IPS BrightView",
                    Price = 19890000m,
                    Stock = 16,
                    ImageUrl = "https://placehold.co/600x400/0f172a/7dd3fc?text=HP+Pavilion+15",
                    Description = "Thiết kế vỏ kim loại thanh lịch, âm thanh Bang & Olufsen sống động.",
                    CreatedAt = baseTime.AddHours(12)
                },
                new()
                {
                    Name = "HP Victus 16-r0127TX Gaming",
                    Brand = "HP",
                    Cpu = "Intel Core i5-13500H",
                    Ram = "16GB DDR5 5200MHz",
                    Storage = "512GB SSD NVMe",
                    Gpu = "NVIDIA GeForce RTX 4050 6GB",
                    Screen = "16.1 inch FHD 144Hz",
                    Price = 23990000m,
                    Stock = 14,
                    ImageUrl = "https://placehold.co/600x400/1e1b4b/a5b4fc?text=HP+Victus+16",
                    Description = "Laptop gaming phong cách tối giản, cân tốt cả học tập kỹ thuật và giải trí eSports.",
                    CreatedAt = baseTime.AddHours(13)
                },
                new()
                {
                    Name = "Acer Nitro 5 Tiger AN515-58",
                    Brand = "Acer",
                    Cpu = "Intel Core i5-12500H",
                    Ram = "8GB DDR4 3200MHz",
                    Storage = "512GB SSD NVMe",
                    Gpu = "NVIDIA GeForce RTX 3050 4GB",
                    Screen = "15.6 inch FHD 144Hz",
                    Price = 18490000m,
                    Stock = 20,
                    ImageUrl = "https://placehold.co/600x400/450a0a/fca5a5?text=Acer+Nitro+5+Tiger",
                    Description = "Laptop gaming quốc dân tầm giá dưới 20 triệu với bàn phím RGB 4 vùng.",
                    CreatedAt = baseTime.AddHours(14)
                },
                new()
                {
                    Name = "Acer Aspire 3 A315-59-38PG",
                    Brand = "Acer",
                    Cpu = "Intel Core i3-1215U",
                    Ram = "8GB DDR4",
                    Storage = "256GB SSD NVMe",
                    Gpu = "Intel UHD Graphics",
                    Screen = "15.6 inch FHD",
                    Price = 11490000m,
                    Stock = 28,
                    ImageUrl = "https://placehold.co/600x400/064e3b/6ee7b7?text=Acer+Aspire+3",
                    Description = "Laptop phổ thông giá rẻ đáp ứng trọn vẹn nhu cầu Office, học trực tuyến.",
                    CreatedAt = baseTime.AddHours(15)
                },
                new()
                {
                    Name = "MSI Katana 15 B13VFK-676VN",
                    Brand = "MSI",
                    Cpu = "Intel Core i7-13620H",
                    Ram = "16GB DDR5 5200MHz",
                    Storage = "1TB SSD NVMe",
                    Gpu = "NVIDIA GeForce RTX 4060 8GB",
                    Screen = "15.6 inch FHD 144Hz",
                    Price = 28990000m,
                    Stock = 1, // Tồn kho biên (= 1) để kiểm thử đặt hàng vượt tồn kho
                    ImageUrl = "https://placehold.co/600x400/18181b/ef4444?text=MSI+Katana+15",
                    Description = "Sức mạnh đồ họa RTX 4060 kèm công nghệ Cooler Boost 5 độc quyền từ MSI.",
                    CreatedAt = baseTime.AddHours(16)
                },
                new()
                {
                    Name = "MSI Prestige 13 AI Evo A1MG",
                    Brand = "MSI",
                    Cpu = "Intel Core Ultra 7 155H",
                    Ram = "32GB LPDDR5",
                    Storage = "1TB SSD NVMe",
                    Gpu = "Intel Arc Graphics",
                    Screen = "13.3 inch 2.8K OLED",
                    Price = 34990000m,
                    Stock = 0, // Hết hàng (Stock = 0) để kiểm thử biên nghiệp vụ hết hàng
                    ImageUrl = "https://placehold.co/600x400/312e81/c7d2fe?text=MSI+Prestige+13+AI",
                    Description = "Hợp kim Magie-Nhôm siêu nhẹ chỉ 990 gram, đạt chuẩn Intel Evo Edition.",
                    CreatedAt = baseTime.AddHours(17)
                },
                new()
                {
                    Name = "LG Gram 16 2024 16Z90S-G.AH75A5",
                    Brand = "LG",
                    Cpu = "Intel Core Ultra 7 155H",
                    Ram = "16GB LPDDR5x",
                    Storage = "512GB SSD NVMe PCIe 4.0",
                    Gpu = "Intel Arc Graphics",
                    Screen = "16 inch WQXGA IPS 99% DCI-P3",
                    Price = 36490000m,
                    Stock = 9,
                    ImageUrl = "https://placehold.co/600x400/1f2937/f9a8d4?text=LG+Gram+16+2024",
                    Description = "Màn hình lớn 16 inch nhưng trọng lượng chỉ 1.19kg cùng viên pin bền bỉ 77Wh.",
                    CreatedAt = baseTime.AddHours(18)
                }
            };

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }

        // 3. Seed 2 Đơn hàng mẫu cho khách hàng để kiểm thử lịch sử đơn, hủy đơn đã hoàn thành & xóa mềm SP
        if (!await context.Orders.AnyAsync())
        {
            var customer = await context.Users.FirstOrDefaultAsync(u => u.Email == "khachhang1@laptopstore.vn");
            var laptop1 = await context.Products.OrderBy(p => p.Id).FirstOrDefaultAsync();
            var laptop2 = await context.Products.OrderBy(p => p.Id).Skip(1).FirstOrDefaultAsync();

            if (customer != null && laptop1 != null && laptop2 != null)
            {
                var completedOrder = new Order
                {
                    OrderCode = "ORD-20261201-SAMPLE1",
                    UserId = customer.Id,
                    ReceiverName = customer.FullName,
                    ReceiverPhone = customer.Phone ?? "0912345678",
                    ShippingAddress = customer.Address ?? "45 Nguyễn Huệ, Quận 1, TP.HCM",
                    Note = "Đơn hàng mẫu đã giao thành công",
                    PaymentMethod = "COD",
                    TotalAmount = laptop1.Price,
                    Status = OrderStatusConstants.Completed,
                    CreatedAt = DateTime.UtcNow.AddDays(-7),
                    UpdatedAt = DateTime.UtcNow.AddDays(-5),
                    Items = new List<OrderItem>
                    {
                        new()
                        {
                            ProductId = laptop1.Id,
                            ProductName = laptop1.Name,
                            UnitPrice = laptop1.Price,
                            Quantity = 1,
                            LineTotal = laptop1.Price
                        }
                    }
                };

                var pendingOrder = new Order
                {
                    OrderCode = "ORD-20261208-SAMPLE2",
                    UserId = customer.Id,
                    ReceiverName = customer.FullName,
                    ReceiverPhone = customer.Phone ?? "0912345678",
                    ShippingAddress = customer.Address ?? "45 Nguyễn Huệ, Quận 1, TP.HCM",
                    Note = "Giao buổi sáng trước 11h",
                    PaymentMethod = "COD",
                    TotalAmount = laptop2.Price,
                    Status = OrderStatusConstants.Pending,
                    CreatedAt = DateTime.UtcNow.AddDays(-1),
                    Items = new List<OrderItem>
                    {
                        new()
                        {
                            ProductId = laptop2.Id,
                            ProductName = laptop2.Name,
                            UnitPrice = laptop2.Price,
                            Quantity = 1,
                            LineTotal = laptop2.Price
                        }
                    }
                };

                await context.Orders.AddRangeAsync(completedOrder, pendingOrder);
                await context.SaveChangesAsync();
            }
        }
    }
}
