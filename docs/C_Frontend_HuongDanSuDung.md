# PHẦN C: HƯỚNG DẪN CHẠY VÀ SỬ DỤNG GIAO DIỆN FRONTEND (`LaptopStore.Web`)

Dự án Frontend được xây dựng theo **Phương án 1: ASP.NET Core MVC (.NET 8) + Razor Views + Bootstrap 5**, giao tiếp 100% với `LaptopStore.Api` thông qua **JavaScript `fetch()`** (`wwwroot/js/api-client.js`).

---

## 1. Danh sách các trang giao diện đã hoàn thiện

| STT | Phân hệ | Đường dẫn (Route) | File Razor View | API tương ứng được gọi qua `fetch()` |
|---|---|---|---|---|
| 1 | Trang chủ | `/` | `Views/Home/Index.cshtml` | `GET /api/products/brands`, `GET /api/products`, `POST /api/cart/items` |
| 2 | Danh sách sản phẩm | `/Products` | `Views/Products/Index.cshtml` | `GET /api/products` (lọc từ khóa, hãng, RAM, khoảng giá, sắp xếp, phân trang) |
| 3 | Chi tiết sản phẩm | `/Products/Detail/{id}` | `Views/Products/Detail.cshtml` | `GET /api/products/{id}`, `POST /api/cart/items` |
| 4 | Đăng nhập | `/Account/Login` | `Views/Account/Login.cshtml` | `POST /api/auth/login` (lưu JWT vào `localStorage`) |
| 5 | Đăng ký | `/Account/Register` | `Views/Account/Register.cshtml` | `POST /api/auth/register` |
| 6 | Hồ sơ & Đổi mật khẩu | `/Account/Profile` | `Views/Account/Profile.cshtml` | `GET /api/users/profile`, `PUT /api/users/profile`, `PUT /api/users/change-password` |
| 7 | Giỏ hàng | `/Cart` | `Views/Cart/Index.cshtml` | `GET /api/cart`, `PUT /api/cart/items/{id}`, `DELETE /api/cart/items/{id}`, `DELETE /api/cart` |
| 8 | Thanh toán COD | `/Cart/Checkout` | `Views/Cart/Checkout.cshtml` | `GET /api/users/profile`, `GET /api/cart`, `POST /api/orders` |
| 9 | Đơn hàng của tôi | `/Orders` | `Views/Orders/Index.cshtml` | `GET /api/orders/my-orders`, `GET /api/orders/{id}`, `PATCH /api/orders/{id}/cancel` |
| 10 | Quản trị Sản phẩm | `/Admin/Products` | `Views/Admin/Products.cshtml` | `GET /api/products`, `POST /api/products`, `PUT /api/products/{id}`, `DELETE /api/products/{id}` |
| 11 | Quản trị Đơn hàng | `/Admin/Orders` | `Views/Admin/Orders.cshtml` | `GET /api/admin/orders`, `GET /api/orders/{id}`, `PATCH /api/admin/orders/{id}/status` |
| 12 | Quản trị Người dùng | `/Admin/Users` | `Views/Admin/Users.cshtml` | `GET /api/admin/users`, `PATCH /api/admin/users/{id}/lock` |

---

## 2. Điểm nổi bật về kỹ thuật & bảo mật ở Frontend

1. **Tự động đính kèm JWT & quản lý phiên (`api-client.js`)**:
   - Đọc cấu hình `ApiSettings:BaseUrl` từ `appsettings.json` (`http://localhost:5080`).
   - Tự động chèn header `Authorization: Bearer <token>` vào mọi request và tự động đăng xuất khi nhận mã `401 Unauthorized` (token hết hạn).
2. **Chống XSS ở tầng giao diện (`ApiClient.escapeHtml`)**:
   - Toàn bộ dữ liệu động nhận từ API đều đi qua hàm `escapeHtml()` trước khi render vào DOM, kết hợp với `[NoHtmlScript]` ở tầng Backend tạo thành 2 lớp phòng vệ chống XSS.
3. **Nút điền nhanh tài khoản Demo**:
   - Tại trang `/Account/Login` có sẵn 2 nút **"Khách hàng"** và **"Admin"** giúp điền nhanh thông tin tài khoản Seed để thuyết trình hoặc kiểm thử tức thì.

---

## 3. Cách khởi chạy toàn bộ hệ thống (Backend + Frontend)

### Cách 1: Chạy tự động bằng 1 lệnh PowerShell
Tại thư mục gốc `d:\KiemThuPhanMemWebsiteBanLaptop`:
```powershell
.\run-all.ps1
```

### Cách 2: Mở 2 cửa sổ Terminal riêng biệt
- **Terminal 1 (Backend API - Port 5080)**:
  ```powershell
  dotnet run --project src/LaptopStore.Api
  ```
- **Terminal 2 (Frontend MVC - Port 5180)**:
  ```powershell
  dotnet run --project src/LaptopStore.Web
  ```

Sau đó mở trình duyệt truy cập:
- **Giao diện Website**: http://localhost:5180
- **Giao diện Swagger API**: http://localhost:5080/swagger
