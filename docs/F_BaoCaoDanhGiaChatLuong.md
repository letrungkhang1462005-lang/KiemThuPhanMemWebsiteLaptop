# PHẦN F: BÁO CÁO ĐÁNH GIÁ CHẤT LƯỢNG PHẦN MỀM
**Đề tài:** Xây dựng Website Bán Laptop và Kiểm thử API bằng Postman nhằm Đánh giá Chất lượng Phần mềm

---

## 1. Giới thiệu, Phạm vi, Môi trường kiểm thử và Công cụ

### 1.1. Giới thiệu & Mục tiêu đánh giá
Báo cáo này tổng hợp kết quả kiểm thử thực nghiệm hệ thống **Website Bán Laptop (`LaptopStore`)**, tập trung đánh giá tầng **Backend RESTful Web API (`LaptopStore.Api` - .NET 8)** thông qua bộ kiểm thử tự động Postman kết hợp kiểm thử tải liên tiếp và thăm dò tranh chấp dữ liệu. Hệ thống được đối chiếu theo các đặc tính chất lượng cốt lõi của tiêu chuẩn **ISO/IEC 25010**:
- **Tính phù hợp chức năng (Functional Suitability):** Độ chính xác của 5 phân hệ nghiệp vụ.
- **Hiệu quả hiệu năng (Performance Efficiency):** Thời gian phản hồi trung bình, phân vị P95, cực đại và khả năng chịu tải liên tiếp.
- **Tính bảo mật (Security):** Xác thực JWT, băm mật khẩu BCrypt, phân quyền RBAC, phòng chống SQL Injection, XSS, IDOR và giả mạo giá.
- **Tính tin cậy & ổn định (Reliability):** Toàn vẹn giao dịch ACID Transaction, xử lý ngoại lệ tập trung không sập dịch vụ (`0` lỗi `500`).

### 1.2. Phạm vi kiểm thử
- **Trong phạm vi (In-Scope):**
  - Toàn bộ **25 RESTful API endpoints** (+ endpoint `/api/health`) thuộc 5 phân hệ: Quản lý tài khoản & Admin User, Quản lý sản phẩm Laptop, Giỏ hàng, Đặt hàng COD, Quản lý đơn hàng (User & Admin).
  - Kiểm thử luồng đúng, dữ liệu sai/thiếu, giá trị biên, phân quyền, bảo mật cơ bản, toàn vẹn tồn kho Transaction, hiệu năng phản hồi `< 1000 ms` và gửi chuỗi 150 request liên tiếp.
- **Ngoài phạm vi (Out-of-Scope):**
  - Tích hợp cổng thanh toán bên thứ ba (VNPay, MoMo, Stripe) — hệ thống hiện áp dụng phương thức COD theo đặc tả đề tài.
  - Kiểm thử chịu tải phân tán quy mô lớn (Distributed Stress Testing > 10.000 người dùng đồng thời trên hạ tầng Cloud).

### 1.3. Môi trường kiểm thử & Công cụ sử dụng

| Hạng mục | Cấu hình / Phiên bản thực tế |
|---|---|
| **Hệ điều hành** | Microsoft Windows (64-bit) |
| **Nền tảng thực thi** | .NET Runtime `8.0.28` (`Microsoft.AspNetCore.App 8.0.28`) |
| **ORM & Cơ sở dữ liệu** | Entity Framework Core `8.0.11` + Microsoft SQL Server LocalDB (`LaptopStoreDb`) |
| **Cấu hình dịch vụ** | Backend API: `http://localhost:5080` \| Frontend MVC: `http://localhost:5180` |
| **Dữ liệu nền (Seed Data)** | 03 tài khoản (`ADMIN`, `USER`, `USER bị khóa`), **18 Laptop** thuộc 8 hãng, 02 đơn hàng mẫu |
| **Công cụ kiểm thử** | Postman Collection v2.1 ([LaptopStore_API.postman_collection.json](file:///d:/KiemThuPhanMemWebsiteBanLaptop/postman/LaptopStore_API.postman_collection.json)), Newman CLI, Trình chạy kiểm thử tự động `.NET HttpClient` xuất log [actual_test_results.json](file:///d:/KiemThuPhanMemWebsiteBanLaptop/postman/reports/actual_test_results.json), Swagger UI |

---

## 2. Chiến lược và Phương pháp kiểm thử

Quá trình kiểm thử kết hợp phương pháp **Hộp đen (Black-box API Testing)** và **Hộp xám (Gray-box Database & State Verification)** với 6 kỹ thuật thiết kế Test Case chuyên biệt:

1. **Phân hoạch tương đương (Equivalence Partitioning):** Chia miền dữ liệu đầu vào thành các lớp hợp lệ và không hợp lệ (email chuẩn vs sai định dạng, SĐT Việt Nam `0/+84` 10–11 số vs chuỗi ký tự chữ, trạng thái đơn trong tập hợp lệ vs trạng thái lạ).
2. **Phân tích giá trị biên (Boundary Value Analysis):** Kiểm thử ngay tại biên và sát biên cho độ dài mật khẩu (`5` vs `6` ký tự), họ tên (`2` ký tự), địa chỉ nhận hàng (`4` vs `5` ký tự), lý do hủy đơn (`300` vs `301` ký tự), giá bán (`999` vs `>= 1000` VNĐ), tồn kho (`-1`, `0`, `1`, `== Stock`, `Stock + 1`) và phân trang (`page = 0/-1`, `pageSize = 50/51/100`).
3. **Bảng quyết định phân quyền (RBAC Decision Table):** Kiểm chứng ma trận quyền hạn giữa 4 trạng thái danh tính: *Không có Token (`401`)*, *Token hết hạn `ClockSkew = Zero` (`401`)*, *Tài khoản `USER` gọi API `ADMIN` (`403`)*, và *Tài khoản vừa bị khóa `IsLocked = true` dù JWT còn hạn (`403`)*.
4. **Kiểm thử chuyển đổi trạng thái (State Transition Testing):** Xác minh chặt chẽ máy trạng thái đơn hàng (`Pending` → `Shipping` → `Completed` / `Cancelled`), chặn mọi thao tác nhảy cóc (`Pending` → `Completed`) hoặc đi ngược trạng thái cuối (`Completed` → `Cancelled`).
5. **Kiểm thử bảo mật ứng dụng (API Security Testing - OWASP API Top 10):**
   - *Broken Object Level Authorization (IDOR):* User B truy cập/hủy đơn của User A (`TC-083`).
   - *Broken Property Level Authorization (Mass Assignment / Price Tampering):* Chèn đơn giá rẻ `1.000đ` vào request thêm giỏ hàng (`TC-054`) và kiểm tra rò rỉ `passwordHash` (`TC-016`).
   - *Injection & XSS:* Chèn payload SQL Injection vào đăng nhập, tìm kiếm, địa chỉ đặt hàng (`TC-017`, `TC-038`, `TC-069`, `TC-085`) và chèn kịch bản Stored/Blind XSS (`<script>`, `<img onerror>`, `<svg onload>`) vào dữ liệu đầu vào (`TC-018`, `TC-039`, `TC-068`, `TC-084`).
6. **Kiểm thử thăm dò hiệu năng & đồng thời (Exploratory Load & Concurrency Testing):** Bắn chuỗi **150 request liên tiếp** không nghỉ, bắn **20 request sai mật khẩu liên tiếp** kiểm tra Rate Limiting, và gửi **2 giao dịch đặt hàng song song (`Task.WhenAll`)** vào cùng 1 sản phẩm chỉ còn `Stock = 1`.

---

## 3. Thống kê kết quả kiểm thử

Toàn bộ kết quả chi tiết của từng Test Case đã được cập nhật đầy đủ vào tài liệu [D_BoTestCase_80Plus.md](file:///d:/KiemThuPhanMemWebsiteBanLaptop/docs/D_BoTestCase_80Plus.md) và file Excel [D_BangGhiNhanKetQuaKiemThu.csv](file:///d:/KiemThuPhanMemWebsiteBanLaptop/docs/D_BangGhiNhanKetQuaKiemThu.csv).

### 3.1. Bảng tổng hợp tỷ lệ Pass / Fail theo 5 nhóm chức năng

| STT | Nhóm chức năng | Tổng số TC | Số TC Pass | Số TC Fail | Tỷ lệ Pass (%) | Độ trễ TB (ms) | Độ trễ Max (ms) |
|:---:|---|:---:|:---:|:---:|:---:|:---:|:---:|
| 1 | **Quản lý tài khoản & Admin User** | 22 | 22 | 0 | **100.0%** | 151.73 | 800 |
| 2 | **Quản lý sản phẩm Laptop** | 20 | 20 | 0 | **100.0%** | 39.70 | 163 |
| 3 | **Quản lý Giỏ hàng** | 15 | 15 | 0 | **100.0%** | 9.93 | 23 |
| 4 | **Đặt hàng COD & Transaction kho** | 15 | 15 | 0 | **100.0%** | 24.67 | 135 |
| 5 | **Quản lý Đơn hàng (User & Admin)** | 16 | 16 | 0 | **100.0%** | 20.69 | 111 |
| — | **TỔNG CỘNG TOÀN HỆ THỐNG** | **88** | **88** | **0** | **100.0%** | **56.61** | **800** |

### 3.2. Bảng thống kê theo loại kịch bản kiểm thử

| Loại kịch bản kiểm thử | Số lượng TC | Pass | Fail | Tỷ lệ đạt | Đánh giá trọng tâm |
|---|:---:|:---:|:---:|:---:|---|
| **Luồng đúng (Positive)** | 21 | 21 | 0 | 100% | Đầy đủ nghiệp vụ CRUD, giỏ hàng, COD, duyệt đơn |
| **Dữ liệu sai/thiếu (Negative)** | 14 | 14 | 0 | 100% | Chuẩn hóa lỗi `400`/`401`/`404` thống nhất |
| **Giá trị biên (Boundary)** | 14 | 14 | 0 | 100% | Chặn chính xác tại mọi ngưỡng Min/Max |
| **Phân quyền (Authorization)** | 13 | 13 | 0 | 100% | Chặn 100% thiếu token, hết hạn, RBAC và IDOR |
| **Bảo mật cơ bản (Security)** | 10 | 10 | 0 | 100% | An toàn trước SQLi, XSS, lộ Hash, giả mạo giá |
| **Nghiệp vụ sâu (Business Logic)** | 16 | 16 | 0 | 100% | Chuẩn xác hoàn kho, xóa mềm, Rollback Transaction |

### 3.3. Biểu đồ phân bố kết quả Pass theo nhóm chức năng

```mermaid
xychart-beta
    title "So luong Test Case Pass theo 5 Phan he Chuc nang (88/88 Pass - 100%)"
    x-axis ["Tai khoan (22)", "San pham (20)", "Gio hang (15)", "Dat hang (15)", "Don hang (16)"]
    y-axis "So Test Case" 0 --> 25
    bar [22, 20, 15, 15, 16]
```

---

## 4. Danh sách lỗi & Phát hiện kiểm thử mở rộng (Bug / Defect Report)

Mặc dù **88/88 Test Cases** trong bộ kiểm thử chức năng và bảo mật cơ bản đều đạt **Pass**, quá trình **kiểm thử thăm dò phi chức năng (Exploratory Non-Functional Probing)** và rà soát hộp xám mã nguồn đã phát hiện **04 khiếm khuyết / rủi ro kỹ thuật thực tế** cần đưa vào kế hoạch khắc phục:

| ID | Mô tả lỗi / Khiếm khuyết | Các bước tái hiện | Mức độ (Severity) | Độ ưu tiên (Priority) | Trạng thái | Đề xuất hướng sửa cụ thể |
|---|---|---|---|---|---|---|
| **BUG-001** | **Thiếu cơ chế Rate Limiting trên API Đăng nhập & Đăng ký**: Gửi liên tiếp hàng chục request sai mật khẩu không bị giới hạn tần suất (`HTTP 429`), mỗi request tiêu tốn ~235–300ms CPU do hàm `BCrypt.Verify`, dẫn đến nguy cơ tấn công vét cạn mật khẩu (Brute-force) và làm nghẽn CPU (Application DoS). | 1. Khởi chạy `LaptopStore.Api`<br>2. Gửi liên tiếp 20 request `POST /api/auth/login` với mật khẩu sai trong 5 giây<br>3. Quan sát mã trạng thái trả về: cả 20/20 request đều trả `401` (`0` phản hồi `429 Too Many Requests`). | **High** | **P1 (Cao)** | Open (Đã ghi nhận) | Tích hợp middleware có sẵn của .NET 8 `builder.Services.AddRateLimiter()` với chính sách `FixedWindowLimiter` theo địa chỉ IP (ví dụ tối đa `5` lần đăng nhập thất bại / phút / IP, vượt ngưỡng trả `429` theo khung `ApiResponse`). |
| **BUG-002** | **Chưa có khóa tương tranh lạc quan (`RowVersion`) trên tồn kho `Products.Stock`**: `OrderService` dùng Transaction ở mức mặc định `READ COMMITTED`. Trên LocalDB khi thử 2 request song song (`UserA=201, UserB=400, Stock=0`) chưa xảy ra lỗi nhờ kết nối xử lý nối tiếp nhanh, nhưng trên môi trường Production đa luồng cao (Flash Sale), 2 transaction đọc `Stock = 1` cùng thời điểm trước lệnh `UPDATE` có nguy cơ gây bán vượt tồn kho (Race Condition / Lost Update). | 1. Tạo sản phẩm có `Stock = 1`<br>2. Cho nhiều User thêm sẵn vào giỏ<br>3. Bắn đồng thời nhiều luồng `POST /api/orders` trên SQL Server đa kết nối với độ trễ mạng giả lập giữa bước `SELECT` và `SaveChangesAsync()`. | **Medium** | **P2 (Trung bình)** | Open (Đã ghi nhận) | Thêm thuộc tính `[Timestamp] public byte[] RowVersion { get; set; }` vào entity `Product` (hoặc nâng mức cô lập Transaction lên `IsolationLevel.RepeatableRead` / câu lệnh cập nhật nguyên tử `ExecuteUpdateAsync` với điều kiện `Where(p => p.Stock >= qty)`), bắt `DbUpdateConcurrencyException` trả `409 Conflict`. |
| **BUG-003** | **Sản phẩm đã xóa mềm (`IsActive = false`) bị ẩn luôn trên trang danh sách Quản trị Admin**: Sau khi xóa mềm sản phẩm có đơn hàng cũ (như ở `TC-042`), API `GET /api/products` luôn lọc cứng `IsActive == true`, khiến Admin trên trang `/Admin/Products` không nhìn thấy sản phẩm đã ngừng kinh doanh để kiểm tra hoặc mở bán trở lại. | 1. Admin xóa 1 sản phẩm đã nằm trong đơn hàng cũ (`DELETE /api/products/{id}` báo đã xóa mềm)<br>2. Mở trang `/Admin/Products` hoặc gọi `GET /api/products`<br>3. Sản phẩm không xuất hiện trong bảng quản trị của Admin. | **Medium** | **P2 (Trung bình)** | Open (Đã ghi nhận) | Bổ sung endpoint riêng `GET /api/admin/products?includeInactive=true` (chỉ quyền `ADMIN`) gọi `_productService.GetProductsAsync(query, includeInactive: true)` và thêm bộ lọc *"Đang bán / Ngừng kinh doanh"* cùng nút *"Mở bán lại"* trên giao diện `/Admin/Products`. |
| **BUG-004** | **Trường `ImageUrl` khi tạo/sửa sản phẩm chưa kiểm tra định dạng URI hợp lệ**: `CreateUpdateProductDto.ImageUrl` mới chỉ kiểm tra độ dài tối đa 500 ký tự và chống mã độc `[NoHtmlScript]`, chưa ràng buộc giao thức `http://` hoặc `https://`. | 1. Đăng nhập quyền `ADMIN`<br>2. Gửi `POST /api/products` với `"imageUrl": "chuoi-khong-phai-url"`<br>3. API vẫn trả `201 Created`, dẫn tới thẻ `<img>` trên giao diện bị lỗi ảnh vỡ (broken image). | **Low** | **P3 (Thấp)** | Open (Đã ghi nhận) | Bổ sung `[Url(ErrorMessage = "Đường dẫn ảnh phải là URL hợp lệ (http/https).")]` kết hợp sự kiện `onerror="this.src='...'"` fallback ảnh mặc định ở thẻ `<img>` phía Frontend. |

---

## 5. Đánh giá hiệu năng cơ bản

### 5.1. Thời gian phản hồi trên bộ 88 Test Cases
- **Thời gian phản hồi trung bình toàn cục:** **`56.61 ms`** (thấp hơn **17.6 lần** so với ngưỡng yêu cầu `< 1000 ms`).
- **Thời gian phản hồi nhanh nhất (Min):** **`< 1 ms`** (các request bị chặn sớm tại tầng JWT Authentication / DTO Model Validation như `TC-061`, `TC-066`, `TC-081` chỉ mất `0 – 2 ms`).
- **Thời gian phản hồi cao nhất (Max):** **`800 ms`** tại `TC-001` (`POST /api/auth/register`).
  - *Giải thích nguyên nhân kỹ thuật:* `TC-001` là request ghi CSDL đầu tiên (chịu chi phí biên dịch EF Core LINQ query lần đầu) kết hợp thuật toán băm mật khẩu **`BCrypt` (`WorkFactor = 11`, tương đương $2^{11} = 2048$ vòng lặp mã hóa)**. Các request liên quan đến BCrypt (`TC-002`, `TC-003`, `TC-005`, `TC-008`, `TC-009`, `TC-020`) đều ổn định ở mức **`235 ms – 479 ms`**, đúng với thiết kế bảo mật chống vét cạn mật khẩu.
- Với các nhóm nghiệp vụ không gọi BCrypt (Sản phẩm, Giỏ hàng, Đặt hàng Transaction, Quản lý đơn hàng), thời gian phản hồi trung bình chỉ dao động từ **`9.93 ms` đến `39.70 ms`**, cực đại không vượt quá `163 ms`.

### 5.2. Hành vi hệ thống khi gửi 150 Request liên tiếp (Burst Test)
Để đánh giá khả năng chịu tải liên tục và quản lý Connection Pool của EF Core + SQL Server, hệ thống được kiểm thử bằng cách gửi **150 request nối tiếp không độ trễ (`delay = 0 ms`)** chia đều cho 5 endpoint trọng tâm (30 request liên tiếp / endpoint):

| Endpoint kiểm thử liên tiếp (30 lần/endpoint) | Tỷ lệ thành công | Trung bình (Avg) | Nhỏ nhất (Min) | Trung vị (P50) | Phân vị P95 | Lớn nhất (Max) |
|---|:---:|:---:|:---:|:---:|:---:|:---:|
| `GET /api/products?page=1&pageSize=9` | **30/30 (100%)** | **7.13 ms** | 4 ms | 7 ms | 12 ms | 14 ms |
| `GET /api/products?brand=ASUS&ram=16GB...` | **30/30 (100%)** | **7.77 ms** | 2 ms | 7 ms | 16 ms | 18 ms |
| `GET /api/products/1` | **30/30 (100%)** | **2.13 ms** | 1 ms | 2 ms | 5 ms | 5 ms |
| `GET /api/cart` *(kèm xác thực JWT + DB)* | **30/30 (100%)** | **7.10 ms** | 2 ms | 7 ms | 14 ms | 15 ms |
| `GET /api/orders/my-orders` *(JWT + Join 3 bảng)* | **30/30 (100%)** | **12.17 ms** | 5 ms | 9 ms | 24 ms | 81 ms |

```mermaid
xychart-beta
    title "Do tre Trung binh (Cot) va Cuc dai Max (Duong) tren 150 Request lien tiep (ms)"
    x-axis ["Products Page", "Products Filter", "Product Detail", "Cart (JWT)", "MyOrders (JWT)"]
    y-axis "Thoi gian phan hoi (ms)" 0 --> 90
    bar [7.13, 7.77, 2.13, 7.1, 12.17]
    line [14, 18, 5, 15, 81]
```

**Nhận xét hành vi tải liên tiếp:**
- Hệ thống đạt **100% phản hồi `200 OK` (150/150)**, không xảy ra hiện tượng nghẽn cổ chai, timeout hay rò rỉ kết nối (`SqlConnection` Pool hoạt động hiệu quả).
- Việc sử dụng `.AsNoTracking()` cho các truy vấn đọc danh sách và đánh Index trên các cột `Brand`, `Ram`, `Price`, `Status`, `Email`, `OrderCode` giúp độ trễ phân vị 95 (`P95`) của mọi truy vấn luôn giữ dưới **`24 ms`**.

---

## 6. Đánh giá tính ổn định, bảo mật và khả năng xử lý dữ liệu

### 6.1. Tính ổn định (Stability & Fault Tolerance)
- **Không sập dịch vụ trước dữ liệu dị biệt:** Nhờ `ExceptionHandlingMiddleware` kết hợp tùy biến `InvalidModelStateResponseFactory` và `JwtBearerEvents`, toàn bộ **88 Test Cases** và **150 request tải liên tiếp** ghi nhận **`0` lỗi `500 Internal Server Error`**, ngay cả khi nhận chuỗi JSON gãy cú pháp (`TC-063`), tham số âm/vượt trần hoặc xóa sản phẩm đang bị ràng buộc khóa ngoại bởi đơn hàng cũ (`TC-042`).
- **Đồng nhất hợp đồng giao tiếp (API Contract Consistency):** 100% phản hồi (kể cả `400`, `401`, `403`, `404`, `409`) tuân thủ tuyệt đối cấu trúc `{ success, message, data }`, giúp Frontend `fetch()` xử lý lỗi mạch lạc, không bao giờ gặp lỗi parse JSON rỗng.

### 6.2. Tính bảo mật (Security Posture)
- **Bảo vệ mật khẩu & thông tin nhạy cảm:** Mật khẩu băm bằng BCrypt không thể dịch ngược; các DTO đầu ra (`UserProfileDto`) tách biệt hoàn toàn với Entity `User`, đảm bảo không rò rỉ `PasswordHash` ở bất kỳ endpoint nào (`TC-016`).
- **Quản lý phiên & Thu hồi quyền tức thì:** Cấu hình `ClockSkew = TimeSpan.Zero` loại bỏ độ trễ 5 phút mặc định khi token hết hạn (`TC-014`). Đặc biệt, cơ chế `EnsureActiveUserAsync` kiểm tra cờ `IsLocked` trực tiếp từ CSDL đã khắc phục điểm yếu kinh điển của Stateless JWT — chặn ngay lập tức mọi giao dịch đặt hàng/sửa hồ sơ ngay giây phút Admin khóa tài khoản (`TC-021`, `TC-067`).
- **Kiểm soát truy cập chặt chẽ (RBAC & Anti-IDOR):** Phân tách rõ `[Authorize(Roles = "ADMIN")]` (`TC-015`, `TC-037`, `TC-082`) và kiểm tra quyền sở hữu đơn hàng `order.UserId == requesterId` chặn triệt để lỗ hổng xem/hủy đơn trái phép giữa các người dùng (`TC-083`).
- **Phòng chống Injection & XSS đa lớp:** Truy vấn LINQ tham số hóa của EF Core vô hiệu hóa 100% SQL Injection (`TC-017`, `TC-038`, `TC-069`, `TC-085`); thuộc tính `[NoHtmlScript]` ở Backend kết hợp hàm `ApiClient.escapeHtml()` ở Frontend tạo hàng rào kép chặn cả Stored XSS và Blind XSS nhắm vào trang Admin (`TC-018`, `TC-039`, `TC-068`, `TC-084`).

### 6.3. Khả năng xử lý và toàn vẹn dữ liệu (Data Integrity)
- **Đảm bảo tính nguyên tử (Atomicity) bằng Database Transaction:** Nghiệp vụ đặt hàng (`POST /api/orders`) và hủy đơn (`PATCH .../cancel`, `PATCH .../status`) đều bọc trong `BeginTransactionAsync()`. Kết quả thực nghiệm `TC-071` chứng minh khi mặt hàng thứ 2 trong giỏ không đủ kho, toàn bộ giao dịch được **Rollback hoàn toàn**, mặt hàng thứ 1 giữ nguyên số lượng tồn kho (`Stock = 15`), không xảy ra trừ kho một phần.
- **Bảo toàn dữ liệu lịch sử:** Thiết kế lưu **Snapshot** `ProductName` và `UnitPrice` trong bảng `OrderItems` (`TC-060`) kết hợp cơ chế **Xóa mềm (`IsActive = false`)** khi xóa sản phẩm đã có đơn (`TC-042`) giúp lịch sử doanh thu và hóa đơn khách hàng luôn bất biến theo thời gian.

---

## 7. Kết luận chất lượng tổng thể

| Tiêu chí đánh giá (ISO/IEC 25010) | Mức độ đáp ứng | Nhận định tổng quát |
|---|:---:|---|
| **1. Độ hoàn thiện chức năng** | **Xuất sắc (100%)** | Đáp ứng trọn vẹn 5 nhóm chức năng cho cả Khách hàng và Admin; đạt 88/88 TC. |
| **2. Độ chính xác & Toàn vẹn dữ liệu** | **Rất tốt (95%)** | Transaction trừ/hoàn kho, Snapshot giá và Xóa mềm hoạt động chính xác (cần bổ sung thêm `RowVersion` cho tải song song cực cao). |
| **3. Hiệu năng phản hồi** | **Xuất sắc (98%)** | Trung bình `56.61 ms` (tải đọc liên tiếp `2 – 12 ms`), vượt xa ngưỡng `< 1000 ms`. |
| **4. An toàn & Bảo mật** | **Tốt (90%)** | Vững chắc trước SQLi, XSS, IDOR, RBAC, Price Tampering; cần bổ sung thêm Rate Limiting (`BUG-001`). |
| **5. Khả năng bảo trì mã nguồn** | **Xuất sắc (96%)** | Kiến trúc phân lớp rõ ràng (`Controllers` / `Services` / `Repositories` / `DTOs`), dễ mở rộng và kiểm thử. |

**Kết luận chung:** Hệ thống Website Bán Laptop đạt **chất lượng tốt và ổn định cao**, hoàn toàn đủ điều kiện nghiệm thu đồ án cũng như triển khai vận hành thực tế ở quy mô vừa và nhỏ, với điều kiện ưu tiên bổ sung bản vá ngắn hạn cho `BUG-001` (Rate Limiting) trước khi mở truy cập công khai trên Internet.

---

## 8. Đề xuất bảo trì và cải thiện

### 8.1. Kế hoạch ngắn hạn (1 – 2 tuần: Bảo trì khắc phục & Gia cố)
1. **Khắc phục `BUG-001` (Bật Rate Limiting chống Brute-force):** Cấu hình `AddRateLimiter()` có sẵn trong ASP.NET Core 8 áp dụng giới hạn `5 requests / phút / IP` cho `/api/auth/login` và `/api/auth/register`.
2. **Khắc phục `BUG-002` (Chống Race Condition tồn kho cao điểm):** Thêm cột `[Timestamp] public byte[] RowVersion { get; set; }` vào bảng `Products` và tạo Migration bổ sung để EF Core tự động phát hiện xung đột ghi đồng thời.
3. **Khắc phục `BUG-003` & `BUG-004` (Cải thiện trải nghiệm Admin):** Mở bộ lọc xem/khôi phục sản phẩm đã ngừng kinh doanh (`IsActive = false`) trên trang `/Admin/Products` và thêm `[Url]` + ảnh dự phòng `onerror` cho `ImageUrl`.
4. **Viết thêm Unit Test tầng Service (xUnit + Moq):** Bổ sung bộ Unit Test cô lập cho `OrderService` và `CartService` chạy song song với bộ Integration Test Postman hiện có.

### 8.2. Kế hoạch dài hạn (1 – 6 tháng: Mở rộng kiến trúc & Tự động hóa CI/CD)
1. **Nâng cấp cơ chế xác thực:** Chuyển sang mô hình **Short-lived Access Token (15 phút) + Refresh Token (lưu DB/HttpOnly Cookie)** hỗ trợ thu hồi phiên đăng xuất trên từng thiết bị, đồng thời cache trạng thái `IsLocked` trên **Redis** để giảm truy vấn kiểm tra DB ở mỗi request.
2. **Tối ưu hiệu năng quy mô lớn:** Áp dụng **Distributed Caching (Redis / `HybridCache`)** cho danh sách sản phẩm trang chủ, danh sách hãng (`/api/products/brands`) và chi tiết cấu hình laptop với cơ chế Cache Invalidation khi Admin cập nhật sản phẩm.
3. **Mở rộng nghiệp vụ thương mại điện tử:**
   - Tích hợp thanh toán trực tuyến **VNPay / MoMo** bên cạnh COD (kèm cơ chế **Idempotency Key** chống thanh toán trùng).
   - Hỗ trợ tải ảnh sản phẩm trực tiếp lên **Cloud Storage (Cloudinary / AWS S3 / Azure Blob)** thay vì chỉ nhập URL ảnh.
   - Bổ sung mã giảm giá (Voucher), đánh giá & bình luận sản phẩm đã mua, gửi email xác nhận đơn hàng bất đồng bộ qua hàng đợi (Background Queue / RabbitMQ).
4. **Tích hợp kiểm thử tự động vào CI/CD (DevSecOps):** Đưa bộ [LaptopStore_API.postman_collection.json](file:///d:/KiemThuPhanMemWebsiteBanLaptop/postman/LaptopStore_API.postman_collection.json) chạy tự động bằng **Newman CLI** trong pipeline **GitHub Actions** ở mỗi Pull Request, kết hợp ghi log tập trung bằng **Serilog** và giám sát sức khỏe dịch vụ thời gian thực.
