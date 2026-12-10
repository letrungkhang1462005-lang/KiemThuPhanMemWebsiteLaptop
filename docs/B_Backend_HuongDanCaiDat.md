# PHẦN B: HƯỚNG DẪN CÀI ĐẶT, CẤU HÌNH VÀ CHẠY BACKEND (`LaptopStore.Api`)

Tài liệu này hướng dẫn chi tiết cách cài đặt môi trường, kết nối SQL Server, khởi tạo cơ sở dữ liệu (EF Core Code-First Migrations + Seed 18 Laptop mẫu) và chạy thử nghiệm RESTful API qua Swagger UI.

---

## 1. Yêu cầu môi trường

- **.NET 8 Runtime / SDK** (trên máy hiện tại đã cài sẵn `Microsoft.AspNetCore.App 8.0.28` và `.NET SDK`).
- **SQL Server** (SQL Server LocalDB, SQL Server Express, hoặc SQL Server Developer Edition).
- **EF Core CLI Tools** (`dotnet-ef` phiên bản `8.0.x`).

---

## 2. Cấu trúc mã nguồn Backend đã xây dựng

Toàn bộ mã nguồn Backend đặt tại `src/LaptopStore.Api/` theo đúng kiến trúc phân lớp:

- **`Models/`**:
  - `AppConstants.cs`: Định nghĩa `RoleConstants` (`USER`, `ADMIN`) và `OrderStatusConstants` (`Pending`, `Shipping`, `Completed`, `Cancelled`).
  - `User.cs`, `Product.cs`, `Cart.cs` (`Cart`, `CartItem`), `Order.cs` (`Order`, `OrderItem`).
- **`DTOs/`**:
  - `Common/ApiResponse.cs`: Khung phản hồi thống nhất `{ success, message, data }` và `PagedResult<T>`.
  - `Auth/`, `Users/`, `Products/`, `Cart/`, `Orders/`: Các DTO đầu vào/đầu ra tích hợp Data Annotations và bộ lọc chống chèn mã độc XSS (`[NoHtmlScript]`).
- **`Data/`**:
  - `AppDbContext.cs`: Cấu hình Fluent API, kiểu `decimal(18,2)`, Unique Index (`Email`, `OrderCode`, `(CartId, ProductId)`), hành vi khóa ngoại (`Restrict` / `Cascade`).
  - `DbSeeder.cs`: Tự động tạo tài khoản mẫu, **18 sản phẩm Laptop** thuộc 8 thương hiệu (ASUS, Dell, Lenovo, Apple, HP, Acer, MSI, LG) và 2 đơn hàng mẫu.
  - `Migrations/`: Chứa file Migration Code-First khởi tạo 6 bảng SQL Server.
- **`Repositories/`**: Tách biệt hoàn toàn truy vấn EF Core qua Interface & Implementation (`UserRepository`, `ProductRepository`, `CartRepository`, `OrderRepository`).
- **`Services/`**: Xử lý toàn bộ nghiệp vụ (`AuthService`, `UserService`, `ProductService`, `CartService`, `OrderService`), băm mật khẩu **BCrypt**, kiểm tra khóa tài khoản tức thời, quản lý tồn kho và **Database Transaction** khi đặt/hủy đơn.
- **`Middlewares/` & `Helpers/`**:
  - `ExceptionHandlingMiddleware.cs`: Bắt mọi lỗi nghiệp vụ (`AppException`) và lỗi hệ thống, chuẩn hóa về JSON `{ success, message, data }`.
  - `JwtTokenGenerator.cs`, `ClaimsPrincipalExtensions.cs`.
- **`Controllers/`**: 7 API Controllers cung cấp đầy đủ 25 endpoints RESTful + `/api/health`.

---

## 3. Cấu hình chuỗi kết nối SQL Server (`appsettings.json`)

Mở file `src/LaptopStore.Api/appsettings.json` và chọn chuỗi kết nối phù hợp với SQL Server trên máy của bạn:

1. **Dùng SQL Server LocalDB (Mặc định):**
   ```json
   "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LaptopStoreDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   ```
2. **Dùng SQL Server Express (Windows Authentication):**
   ```json
   "DefaultConnection": "Server=.\\SQLEXPRESS;Database=LaptopStoreDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   ```
3. **Dùng SQL Server tài khoản `sa`:**
   ```json
   "DefaultConnection": "Server=localhost;Database=LaptopStoreDb;User Id=sa;Password=YourPassword;TrustServerCertificate=True"
   ```

---

## 4. Các lệnh biên dịch, tạo CSDL và khởi chạy

Mở PowerShell / Terminal tại thư mục gốc `d:\KiemThuPhanMemWebsiteBanLaptop`:

```powershell
# Bước 1: Khôi phục thư viện NuGet và biên dịch kiểm tra
dotnet restore LaptopStore.sln
dotnet build LaptopStore.sln

# Bước 2 (Tùy chọn): Cập nhật CSDL thủ công qua EF Core CLI
# Lưu ý: Program.cs đã tích hợp sẵn Database.MigrateAsync() + DbSeeder.SeedAsync()
# nên khi chạy ứng dụng ở Bước 3, CSDL và 18 laptop mẫu sẽ tự động được khởi tạo!
dotnet ef database update --project src/LaptopStore.Api

# Bước 3: Khởi chạy Backend Web API (cổng cố định http://localhost:5080)
dotnet run --project src/LaptopStore.Api
```

Sau khi chạy, mở trình duyệt truy cập:
- **Swagger UI**: http://localhost:5080/swagger
- **Health Check**: http://localhost:5080/api/health

---

## 5. Tài khoản mẫu được Seed tự động

| Vai trò | Email đăng nhập | Mật khẩu | Trạng thái | Ghi chú sử dụng |
|---|---|---|---|---|
| **ADMIN** | `admin@laptopstore.vn` | `Admin@123` | Hoạt động | Toàn quyền CRUD laptop, duyệt đơn, khóa user |
| **USER** | `khachhang1@laptopstore.vn` | `User@123` | Hoạt động | Mua hàng, giỏ hàng, có sẵn 2 đơn mẫu (`Pending` & `Completed`) |
| **USER (Khóa)** | `locked@laptopstore.vn` | `User@123` | Đã bị khóa (`IsLocked = true`) | Dùng kiểm thử kịch bản đăng nhập tài khoản bị khóa (`403`) |

### Cách thử nghiệm xác thực JWT trên Swagger UI:
1. Gọi API `POST /api/auth/login` với tài khoản `admin@laptopstore.vn` / `Admin@123`.
2. Copy chuỗi `data.token` trong kết quả JSON trả về.
3. Nhấn nút **Authorize** (biểu tượng ổ khóa ở góc phải trên cùng của Swagger UI) → Dán chuỗi token vào ô **Value** → Nhấn **Authorize** → **Close**.
4. Từ lúc này bạn có thể gọi mọi API yêu cầu quyền `USER` hoặc `ADMIN` trực tiếp trên Swagger!
