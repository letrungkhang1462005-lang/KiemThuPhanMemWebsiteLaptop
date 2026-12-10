# PHẦN A: THIẾT KẾ HỆ THỐNG & ĐỀ XUẤT CẤU TRÚC SOLUTION

Tài liệu này trình bày thiết kế kiến trúc tổng thể, cơ sở dữ liệu (ERD), đặc tả giao diện lập trình ứng dụng (RESTful API) và cấu trúc thư mục cho đề tài **"Xây dựng website bán laptop và kiểm thử API bằng Postman nhằm đánh giá chất lượng phần mềm"**.

---

## 1. Kiến trúc tổng thể hệ thống

Hệ thống được thiết kế theo mô hình **Client – Server tách biệt** trên nền tảng **.NET 8**, gồm 2 dự án độc lập trong cùng một Solution (`LaptopStore.sln`):

1. **Backend (`LaptopStore.Api` - ASP.NET Core Web API, .NET 8):**
   - Áp dụng **kiến trúc phân lớp (Layered Architecture)**: `Controllers` → `Services` → `Repositories` → `Data (EF Core DbContext)` → `SQL Server`.
   - Cung cấp RESTful API thuần túy, xác thực bằng **JWT Bearer**, phân quyền theo Role (`USER`, `ADMIN`), băm mật khẩu bằng **BCrypt.Net-Next**.
   - Tích hợp **Middleware xử lý ngoại lệ tập trung** (`ExceptionHandlingMiddleware`) và bộ lọc chuẩn hóa dữ liệu trả về theo cấu trúc thống nhất `{ success, message, data }`.
   - Bật sẵn **Swagger / OpenAPI** (hỗ trợ nhập Bearer Token trực tiếp trên giao diện Swagger) và cấu hình **CORS** cho phép Frontend gọi API.
2. **Frontend (`LaptopStore.Web` - ASP.NET Core MVC + Razor Views + Bootstrap 5):**
   - Đóng vai trò Presentation Client (Phương án 1 mặc định).
   - Các Controller của MVC chỉ phục vụ render khung giao diện Razor Views; toàn bộ dữ liệu nghiệp vụ được trình duyệt gọi trực tiếp tới `LaptopStore.Api` thông qua **JavaScript (`fetch` API)** kèm JWT lưu trong `localStorage`.
   - Cách tách này đảm bảo **100% logic nghiệp vụ nằm ở Web API**, giúp việc kiểm thử API bằng **Postman / Newman** phản ánh chính xác chất lượng thực tế của toàn hệ thống.

```mermaid
flowchart LR
    subgraph Clients["Tầng Giao diện & Kiểm thử"]
        Browser["Trình duyệt (Razor + Bootstrap 5 + Fetch JS)"]
        Postman["Postman / Newman Runner"]
    end

    subgraph Backend["LaptopStore.Api (.NET 8 Web API)"]
        MW["Exception & JWT Middleware"]
        CTRL["Controllers (Validate DTOs + Authorize)"]
        SVC["Services (Business Logic + Transaction)"]
        REPO["Repositories (Data Access)"]
        EF["EF Core 8 (AppDbContext)"]
    end

    DB[("SQL Server\n(LaptopStoreDb)")]

    Browser -- "HTTP/JSON + Bearer JWT" --> MW
    Postman -- "HTTP/JSON + Bearer JWT" --> MW
    MW --> CTRL --> SVC --> REPO --> EF --> DB
```

---

## 2. Thiết kế Cơ sở dữ liệu & Sơ đồ ERD

Hệ thống gồm **6 bảng** đạt chuẩn 3NF: `Users`, `Products`, `Carts`, `CartItems`, `Orders`, `OrderItems`.

### 2.1. Sơ đồ quan hệ thực thể (ERD)

```mermaid
erDiagram
    USERS ||--o| CARTS : "sở hữu 1 giỏ hàng"
    USERS ||--o{ ORDERS : "đặt nhiều đơn"
    CARTS ||--o{ CART_ITEMS : "chứa"
    PRODUCTS ||--o{ CART_ITEMS : "được thêm vào"
    ORDERS ||--|{ ORDER_ITEMS : "bao gồm"
    PRODUCTS ||--o{ ORDER_ITEMS : "được ghi nhận trong"

    USERS {
        int Id PK
        nvarchar(100) FullName
        nvarchar(150) Email UK
        nvarchar(255) PasswordHash
        nvarchar(20) Phone
        nvarchar(300) Address
        nvarchar(20) Role "USER | ADMIN"
        bit IsLocked "false = Hoạt động, true = Khóa"
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    PRODUCTS {
        int Id PK
        nvarchar(200) Name
        nvarchar(50) Brand
        nvarchar(100) Cpu
        nvarchar(50) Ram
        nvarchar(100) Storage
        nvarchar(100) Gpu
        nvarchar(100) Screen
        decimal(18_2) Price
        int Stock
        nvarchar(500) ImageUrl
        nvarchar(max) Description
        bit IsActive "Hỗ trợ xóa mềm khi đã có đơn"
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    CARTS {
        int Id PK
        int UserId FK,UK
        datetime2 UpdatedAt
    }

    CART_ITEMS {
        int Id PK
        int CartId FK
        int ProductId FK
        int Quantity
        datetime2 CreatedAt
    }

    ORDERS {
        int Id PK
        nvarchar(30) OrderCode UK
        int UserId FK
        nvarchar(100) ReceiverName
        nvarchar(20) ReceiverPhone
        nvarchar(300) ShippingAddress
        nvarchar(500) Note
        nvarchar(20) PaymentMethod "COD"
        decimal(18_2) TotalAmount
        nvarchar(30) Status "Pending | Shipping | Completed | Cancelled"
        nvarchar(300) CancelReason
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    ORDER_ITEMS {
        int Id PK
        int OrderId FK
        int ProductId FK
        nvarchar(200) ProductName "Snapshot tên SP lúc đặt"
        decimal(18_2) UnitPrice "Snapshot giá lúc đặt"
        int Quantity
        decimal(18_2) LineTotal
    }
```

### 2.2. Đặc tả chi tiết các bảng (Entities)

#### Bảng 1: `Users` (Tài khoản người dùng)
| Cột | Kiểu dữ liệu | Ràng buộc | Mô tả |
|---|---|---|---|
| `Id` | `int` | PK, Identity(1,1) | Mã định danh người dùng |
| `FullName` | `nvarchar(100)` | NOT NULL | Họ và tên |
| `Email` | `nvarchar(150)` | NOT NULL, UNIQUE | Email đăng nhập (chuẩn hóa chữ thường) |
| `PasswordHash` | `nvarchar(255)` | NOT NULL | Chuỗi băm mật khẩu BCrypt (tuyệt đối không trả về API) |
| `Phone` | `nvarchar(20)` | NULL | Số điện thoại (10–11 chữ số) |
| `Address` | `nvarchar(300)` | NULL | Địa chỉ mặc định |
| `Role` | `nvarchar(20)` | NOT NULL, Default `'USER'` | Quyền hạn: `'USER'` hoặc `'ADMIN'` |
| `IsLocked` | `bit` | NOT NULL, Default `0` | `1`: Tài khoản bị Admin khóa (từ chối đăng nhập & gọi API) |
| `CreatedAt` | `datetime2` | NOT NULL | Thời điểm tạo tài khoản (UTC) |
| `UpdatedAt` | `datetime2` | NULL | Thời điểm cập nhật gần nhất |

#### Bảng 2: `Products` (Sản phẩm Laptop)
| Cột | Kiểu dữ liệu | Ràng buộc | Mô tả |
|---|---|---|---|
| `Id` | `int` | PK, Identity(1,1) | Mã sản phẩm |
| `Name` | `nvarchar(200)` | NOT NULL | Tên laptop (VD: *ASUS ROG Strix G16 G614JU*) |
| `Brand` | `nvarchar(50)` | NOT NULL, INDEX | Hãng sản xuất (Dell, ASUS, Lenovo, HP, Apple, Acer, MSI, LG) |
| `Cpu` | `nvarchar(100)` | NOT NULL | Vi xử lý (VD: *Intel Core i7-13650HX*) |
| `Ram` | `nvarchar(50)` | NOT NULL, INDEX | Dung lượng RAM chuẩn hóa đầu chuỗi (VD: *16GB DDR5 4800MHz*) |
| `Storage` | `nvarchar(100)` | NOT NULL | Ổ cứng (VD: *512GB SSD NVMe PCIe 4.0*) |
| `Gpu` | `nvarchar(100)` | NOT NULL | Card đồ họa (VD: *NVIDIA GeForce RTX 4060 8GB*) |
| `Screen` | `nvarchar(100)` | NOT NULL | Màn hình (VD: *16 inch FHD+ 165Hz 100% sRGB*) |
| `Price` | `decimal(18,2)` | NOT NULL, `> 0` | Giá bán (VNĐ) |
| `Stock` | `int` | NOT NULL, `>= 0` | Số lượng tồn kho hiện tại |
| `ImageUrl` | `nvarchar(500)` | NULL | Đường dẫn ảnh sản phẩm |
| `Description` | `nvarchar(max)` | NULL | Mô tả chi tiết sản phẩm |
| `IsActive` | `bit` | NOT NULL, Default `1` | `1`: Đang kinh doanh; `0`: Đã ẩn/xóa mềm (bảo toàn lịch sử đơn hàng) |
| `CreatedAt` | `datetime2` | NOT NULL | Thời điểm tạo |
| `UpdatedAt` | `datetime2` | NULL | Thời điểm cập nhật |

#### Bảng 3: `Carts` & Bảng 4: `CartItems` (Giỏ hàng)
- **`Carts`**: `Id` (PK), `UserId` (FK → `Users.Id`, Unique Index 1-1), `UpdatedAt` (`datetime2`).
- **`CartItems`**:
  - `Id` (PK), `CartId` (FK → `Carts.Id`, Cascade Delete), `ProductId` (FK → `Products.Id`, Restrict Delete), `Quantity` (`int`, `>= 1`), `CreatedAt` (`datetime2`).
  - Ràng buộc **Unique Composite Index** trên `(CartId, ProductId)` để một sản phẩm không bị trùng 2 dòng trong cùng 1 giỏ hàng (nếu thêm trùng sẽ cộng dồn `Quantity` và kiểm tra `Stock`).

#### Bảng 5: `Orders` & Bảng 6: `OrderItems` (Đơn hàng)
- **`Orders`**:
  - `Id` (PK), `OrderCode` (`nvarchar(30)`, Unique, VD: `ORD-20261209-A1B2`), `UserId` (FK → `Users.Id`), `ReceiverName` (`nvarchar(100)`), `ReceiverPhone` (`nvarchar(20)`), `ShippingAddress` (`nvarchar(300)`), `Note` (`nvarchar(500)`), `PaymentMethod` (`'COD'`), `TotalAmount` (`decimal(18,2)`), `Status` (`'Pending' | 'Shipping' | 'Completed' | 'Cancelled'`), `CancelReason` (`nvarchar(300)`), `CreatedAt`, `UpdatedAt`.
- **`OrderItems`**:
  - `Id` (PK), `OrderId` (FK → `Orders.Id`, Cascade Delete), `ProductId` (FK → `Products.Id`, Restrict Delete), `ProductName` (`nvarchar(200)`), `UnitPrice` (`decimal(18,2)`), `Quantity` (`int`), `LineTotal` (`decimal(18,2)`).
  - Lưu **Snapshot** `ProductName` và `UnitPrice` tại thời điểm đặt hàng để khi Admin đổi giá hoặc sửa tên laptop sau này, tổng tiền và hóa đơn lịch sử không bị sai lệch.

### 2.3. Máy trạng thái đơn hàng (Order State Machine)

Hệ thống quy định luồng chuyển trạng thái chặt chẽ (mọi thao tác chuyển ngược hoặc nhảy cóc sai quy tắc sẽ trả về `400 Bad Request`):

| Mã trạng thái (DB/API) | Nhãn hiển thị Tiếng Việt | Trạng thái kế tiếp hợp lệ | Ai có quyền thực hiện? | Nghiệp vụ tồn kho đi kèm |
|---|---|---|---|---|
| `Pending` | Chờ xác nhận | `Shipping` | `ADMIN` | Không đổi (đã trừ khi tạo đơn) |
| `Pending` | Chờ xác nhận | `Cancelled` | `USER` (chủ đơn) hoặc `ADMIN` | **Hoàn lại tồn kho (`+Quantity`)** trong Transaction |
| `Shipping` | Đang giao | `Completed` | `ADMIN` | Không đổi |
| `Shipping` | Đang giao | `Cancelled` | Chỉ `ADMIN` (giao thất bại/bom hàng) | **Hoàn lại tồn kho (`+Quantity`)** trong Transaction |
| `Completed` | Hoàn thành | *(Trạng thái cuối)* | Không ai được sửa/hủy | Không đổi |
| `Cancelled` | Đã hủy | *(Trạng thái cuối)* | Không ai được khôi phục | Đã hoàn kho |

> [!IMPORTANT]
> Theo đúng yêu cầu đề bài: **User chỉ được hủy đơn của chính mình khi đơn còn ở trạng thái `Pending` ("Chờ xác nhận")**. Nếu đơn đã sang `Shipping`, `Completed` hoặc `Cancelled`, API hủy đơn của User sẽ từ chối với mã `400 Bad Request`.

---

## 3. Chuẩn hóa Response & Danh sách RESTful API

### 3.1. Khung JSON Response thống nhất (`ApiResponse<T>`)

Tất cả endpoint (kể cả khi xảy ra lỗi `400`, `401`, `403`, `404`, `500`) đều trả về cùng một cấu trúc:

```json
{
  "success": true,
  "message": "Thao tác thành công",
  "data": {}
}
```

Khi lỗi Validation (ví dụ thiếu trường hoặc sai định dạng), `ApiBehaviorOptions` được tùy biến để gom lỗi vào `ApiResponse`:

```json
{
  "success": false,
  "message": "Dữ liệu đầu vào không hợp lệ",
  "data": {
    "errors": [
      "Email không đúng định dạng.",
      "Mật khẩu phải có ít nhất 6 ký tự."
    ]
  }
}
```

---

### 3.2. Bảng tổng hợp 25 API Endpoints

| STT | Nhóm | Method | Endpoint | Quyền | Mô tả chức năng |
|---|---|---|---|---|---|
| 1 | Auth | `POST` | `/api/auth/register` | Public | Đăng ký tài khoản `USER` mới |
| 2 | Auth | `POST` | `/api/auth/login` | Public | Đăng nhập, nhận JWT token và thông tin user |
| 3 | Account | `GET` | `/api/users/profile` | `USER`, `ADMIN` | Xem hồ sơ cá nhân của tài khoản đang đăng nhập |
| 4 | Account | `PUT` | `/api/users/profile` | `USER`, `ADMIN` | Cập nhật họ tên, số điện thoại, địa chỉ |
| 5 | Account | `PUT` | `/api/users/change-password` | `USER`, `ADMIN` | Đổi mật khẩu (yêu cầu xác nhận mật khẩu hiện tại) |
| 6 | Admin User | `GET` | `/api/admin/users` | `ADMIN` | Danh sách tài khoản (tìm kiếm, lọc trạng thái khóa, phân trang) |
| 7 | Admin User | `GET` | `/api/admin/users/{id}` | `ADMIN` | Xem chi tiết 1 tài khoản người dùng |
| 8 | Admin User | `PATCH` | `/api/admin/users/{id}/lock` | `ADMIN` | Khóa hoặc mở khóa tài khoản người dùng (không tự khóa chính mình) |
| 9 | Products | `GET` | `/api/products` | Public | Danh sách laptop (tìm kiếm, lọc hãng/giá/RAM, sắp xếp, phân trang) |
| 10 | Products | `GET` | `/api/products/brands` | Public | Lấy danh sách các hãng laptop hiện có để hiển thị bộ lọc |
| 11 | Products | `GET` | `/api/products/{id}` | Public | Xem chi tiết thông số kỹ thuật 1 laptop |
| 12 | Products | `POST` | `/api/products` | `ADMIN` | Thêm sản phẩm laptop mới |
| 13 | Products | `PUT` | `/api/products/{id}` | `ADMIN` | Cập nhật thông tin & tồn kho laptop |
| 14 | Products | `DELETE` | `/api/products/{id}` | `ADMIN` | Xóa sản phẩm (xóa mềm nếu đã có trong đơn hàng, xóa cứng nếu chưa) |
| 15 | Cart | `GET` | `/api/cart` | `USER`, `ADMIN` | Xem giỏ hàng hiện tại kèm tổng tiền và cảnh báo tồn kho |
| 16 | Cart | `POST` | `/api/cart/items` | `USER`, `ADMIN` | Thêm laptop vào giỏ (cộng dồn nếu đã có, kiểm tra không vượt `Stock`) |
| 17 | Cart | `PUT` | `/api/cart/items/{productId}` | `USER`, `ADMIN` | Cập nhật số lượng 1 sản phẩm trong giỏ (kiểm tra `1 <= qty <= Stock`) |
| 18 | Cart | `DELETE` | `/api/cart/items/{productId}` | `USER`, `ADMIN` | Xóa 1 sản phẩm khỏi giỏ hàng |
| 19 | Cart | `DELETE` | `/api/cart` | `USER`, `ADMIN` | Làm trống toàn bộ giỏ hàng |
| 20 | Orders | `POST` | `/api/orders` | `USER`, `ADMIN` | Đặt hàng từ giỏ (COD), kiểm tra & trừ tồn kho trong DB Transaction |
| 21 | Orders | `GET` | `/api/orders/my-orders` | `USER`, `ADMIN` | Xem lịch sử đơn hàng của cá nhân (lọc theo `status`, phân trang) |
| 22 | Orders | `GET` | `/api/orders/{id}` | `USER`, `ADMIN` | Xem chi tiết đơn hàng (User chỉ xem được đơn của chính mình, Admin xem tất cả) |
| 23 | Orders | `PATCH` | `/api/orders/{id}/cancel` | `USER`, `ADMIN` | User hủy đơn khi còn `Pending` (hoàn tồn kho trong Transaction) |
| 24 | Admin Order | `GET` | `/api/admin/orders` | `ADMIN` | Admin xem toàn bộ đơn hàng hệ thống (lọc `status`, từ khóa, phân trang) |
| 25 | Admin Order | `PATCH` | `/api/admin/orders/{id}/status` | `ADMIN` | Admin cập nhật trạng thái đơn (`Pending` → `Shipping` → `Completed`/`Cancelled`) |

*(Tổng cộng 25 endpoints bao phủ trọn vẹn 5 nhóm chức năng nghiệp vụ và quản trị).*

---

### 3.3. Đặc tả Request / Response mẫu cho các API trọng tâm

#### (1) Đăng ký & Đăng nhập (`/api/auth/*`)
- **`POST /api/auth/register`** (`201 Created`):
  ```json
  // Request
  {
    "fullName": "Nguyễn Văn An",
    "email": "an.nguyen@example.com",
    "password": "Password@123",
    "confirmPassword": "Password@123",
    "phone": "0901234567",
    "address": "123 Lê Lợi, Quận 1, TP.HCM"
  }

  // Response (201 Created)
  {
    "success": true,
    "message": "Đăng ký tài khoản thành công",
    "data": {
      "id": 3,
      "fullName": "Nguyễn Văn An",
      "email": "an.nguyen@example.com",
      "phone": "0901234567",
      "address": "123 Lê Lợi, Quận 1, TP.HCM",
      "role": "USER",
      "isLocked": false
    }
  }
  ```

- **`POST /api/auth/login`** (`200 OK`):
  ```json
  // Request
  {
    "email": "an.nguyen@example.com",
    "password": "Password@123"
  }

  // Response (200 OK)
  {
    "success": true,
    "message": "Đăng nhập thành công",
    "data": {
      "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
      "expiresAt": "2026-12-10T08:45:00Z",
      "user": {
        "id": 3,
        "fullName": "Nguyễn Văn An",
        "email": "an.nguyen@example.com",
        "role": "USER"
      }
    }
  }
  ```

#### (2) Tra cứu, lọc, sắp xếp & phân trang Laptop (`GET /api/products`)
- **Query Parameters**:
  - `keyword` *(string, optional)*: Tìm trong `Name`, `Cpu`, `Gpu`, `Description`
  - `brand` *(string, optional)*: Lọc theo hãng (VD: `ASUS`, `Dell`)
  - `ram` *(string, optional)*: Lọc theo dung lượng RAM (VD: `8GB`, `16GB`, `32GB`)
  - `minPrice`, `maxPrice` *(decimal, optional)*: Khoảng giá
  - `sortBy` *(string, optional)*: `price_asc` | `price_desc` | `newest` | `name_asc` (mặc định `newest`)
  - `page` *(int, default = 1)*, `pageSize` *(int, default = 9, max = 50)*
- **Response (`200 OK`)**:
  ```json
  {
    "success": true,
    "message": "Lấy danh sách sản phẩm thành công",
    "data": {
      "items": [
        {
          "id": 1,
          "name": "ASUS ROG Strix G16 G614JU",
          "brand": "ASUS",
          "cpu": "Intel Core i7-13650HX",
          "ram": "16GB DDR5",
          "storage": "512GB SSD NVMe",
          "gpu": "NVIDIA RTX 4050 6GB",
          "screen": "16 inch FHD+ 165Hz",
          "price": 31990000,
          "stock": 12,
          "imageUrl": "https://placehold.co/600x400?text=ASUS+ROG+G16"
        }
      ],
      "page": 1,
      "pageSize": 9,
      "totalItems": 18,
      "totalPages": 2
    }
  }
  ```

#### (3) Thêm/Sửa Laptop (`POST /api/products` & `PUT /api/products/{id}` - Role `ADMIN`)
```json
// Request
{
  "name": "Dell XPS 14 9440",
  "brand": "Dell",
  "cpu": "Intel Core Ultra 7 155H",
  "ram": "32GB LPDDR5x",
  "storage": "1TB SSD NVMe",
  "gpu": "NVIDIA RTX 4050 6GB",
  "screen": "14.5 inch 3.2K OLED 120Hz",
  "price": 54990000,
  "stock": 8,
  "imageUrl": "https://placehold.co/600x400?text=Dell+XPS+14",
  "description": "Laptop doanh nhân cao cấp màn hình OLED."
}
```

#### (4) Giỏ hàng (`/api/cart/*`)
- **`POST /api/cart/items`** (Request: `{ "productId": 1, "quantity": 2 }`)
- **`PUT /api/cart/items/{productId}`** (Request: `{ "quantity": 3 }`)
- **Response của `GET /api/cart`**:
  ```json
  {
    "success": true,
    "message": "Lấy thông tin giỏ hàng thành công",
    "data": {
      "cartId": 5,
      "totalItems": 2,
      "totalAmount": 63980000,
      "items": [
        {
          "productId": 1,
          "productName": "ASUS ROG Strix G16 G614JU",
          "imageUrl": "https://placehold.co/600x400?text=ASUS+ROG+G16",
          "unitPrice": 31990000,
          "quantity": 2,
          "availableStock": 12,
          "lineTotal": 63980000
        }
      ]
    }
  }
  ```

#### (5) Đặt hàng COD có Transaction (`POST /api/orders`)
```json
// Request
{
  "receiverName": "Nguyễn Văn An",
  "receiverPhone": "0901234567",
  "shippingAddress": "123 Lê Lợi, Phường Bến Thành, Quận 1, TP.HCM",
  "note": "Giao giờ hành chính giúp mình"
}

// Response (201 Created)
{
  "success": true,
  "message": "Đặt hàng thành công",
  "data": {
    "id": 101,
    "orderCode": "ORD-20261209-8F3A",
    "receiverName": "Nguyễn Văn An",
    "receiverPhone": "0901234567",
    "shippingAddress": "123 Lê Lợi, Phường Bến Thành, Quận 1, TP.HCM",
    "paymentMethod": "COD",
    "totalAmount": 63980000,
    "status": "Pending",
    "statusText": "Chờ xác nhận",
    "createdAt": "2026-12-09T08:50:00Z",
    "items": [
      {
        "productId": 1,
        "productName": "ASUS ROG Strix G16 G614JU",
        "unitPrice": 31990000,
        "quantity": 2,
        "lineTotal": 63980000
      }
    ]
  }
}
```

#### (6) Cập nhật trạng thái đơn hàng (`PATCH /api/orders/{id}/cancel` & `PATCH /api/admin/orders/{id}/status`)
- User hủy đơn (`PATCH /api/orders/{id}/cancel`):
  ```json
  { "cancelReason": "Muốn đổi sang cấu hình RAM 32GB" }
  ```
- Admin đổi trạng thái (`PATCH /api/admin/orders/{id}/status`):
  ```json
  { "status": "Shipping", "cancelReason": null }
  ```

---

## 4. Đề xuất Cấu trúc Solution & Thư mục

Toàn bộ mã nguồn, tài liệu thiết kế, bộ test case Postman và báo cáo QA sẽ được tổ chức gọn gàng trong thư mục gốc `d:\KiemThuPhanMemWebsiteBanLaptop` như sau:

```text
KiemThuPhanMemWebsiteBanLaptop/
├── LaptopStore.sln                          # Visual Studio Solution (.NET 8)
│
├── src/
│   ├── LaptopStore.Api/                     # PROJECT 1: BACKEND WEB API (.NET 8)
│   │   ├── Controllers/
│   │   │   ├── AuthController.cs            # Đăng ký, đăng nhập
│   │   │   ├── UsersController.cs           # Hồ sơ cá nhân, đổi mật khẩu
│   │   │   ├── ProductsController.cs        # Danh sách, chi tiết, CRUD laptop (Admin)
│   │   │   ├── CartController.cs            # Giỏ hàng cá nhân
│   │   │   ├── OrdersController.cs          # Đặt hàng COD, lịch sử đơn, hủy đơn
│   │   │   ├── AdminUsersController.cs      # Admin xem & khóa/mở khóa user
│   │   │   └── AdminOrdersController.cs     # Admin quản lý & duyệt trạng thái đơn
│   │   ├── Services/
│   │   │   ├── Interfaces/                  # IAuthService, IUserService, IProductService, ICartService, IOrderService
│   │   │   └── Implementations/             # Xử lý nghiệp vụ, băm mật khẩu, sinh JWT, DB Transaction
│   │   ├── Repositories/
│   │   │   ├── Interfaces/                  # IGenericRepository, IUserRepository, IProductRepository, ICartRepository, IOrderRepository
│   │   │   └── Implementations/             # Truy vấn EF Core
│   │   ├── Models/                          # Entities: User, Product, Cart, CartItem, Order, OrderItem, Enums/Constants
│   │   ├── DTOs/
│   │   │   ├── Common/                      # ApiResponse<T>, PagedResult<T>
│   │   │   ├── Auth/                        # RegisterDto, LoginDto, AuthResponseDto
│   │   │   ├── Users/                       # UserProfileDto, UpdateProfileDto, ChangePasswordDto, LockUserDto
│   │   │   ├── Products/                    # ProductDto, CreateUpdateProductDto, ProductQueryDto
│   │   │   ├── Cart/                        # CartDto, AddToCartDto, UpdateCartItemDto
│   │   │   └── Orders/                      # CreateOrderDto, OrderDto, CancelOrderDto, UpdateOrderStatusDto
│   │   ├── Data/
│   │   │   ├── AppDbContext.cs              # Cấu hình Fluent API, Decimal precision, Unique Index
│   │   │   ├── DbSeeder.cs                  # Seed 1 Admin, 2 User mẫu và 18 Laptop đa dạng cấu hình/hãng
│   │   │   └── Migrations/                  # EF Core Code-First Migrations
│   │   ├── Middlewares/
│   │   │   └── ExceptionHandlingMiddleware.cs # Bắt lỗi toàn cục & chuẩn hóa JSON lỗi
│   │   ├── Helpers/
│   │   │   └── JwtTokenGenerator.cs         # Tạo JWT Bearer Token
│   │   ├── appsettings.json                 # Cấu hình ConnectionString, JWT, CORS
│   │   └── Program.cs                       # Đăng ký DI, Auth, Swagger, Validation, Auto-Migrate & Seed
│   │
│   └── LaptopStore.Web/                     # PROJECT 2: FRONTEND ASP.NET CORE MVC + BOOTSTRAP 5
│       ├── Controllers/
│       │   ├── HomeController.cs            # Trang chủ
│       │   ├── ProductsController.cs        # Trang danh sách & chi tiết sản phẩm
│       │   ├── AccountController.cs         # Đăng nhập, đăng ký, hồ sơ cá nhân
│       │   ├── CartController.cs            # Giỏ hàng & Thanh toán
│       │   ├── OrdersController.cs          # Đơn hàng của tôi & Chi tiết đơn
│       │   └── AdminController.cs           # Dashboard quản trị: Sản phẩm, Đơn hàng, Người dùng
│       ├── Views/                           # Razor Views (.cshtml) thiết kế hiện đại với Bootstrap 5
│       ├── wwwroot/
│       │   ├── css/site.css                 # Giao diện tùy chỉnh cửa hàng Laptop
│       │   └── js/
│       │       ├── api-client.js            # Wrapper fetch() tự động gắn JWT Bearer & xử lý lỗi 401/403
│       │       ├── auth.js                  # Xử lý đăng nhập/đăng ký/hồ sơ
│       │       ├── products.js              # Tìm kiếm, lọc, phân trang động
│       │       ├── cart-checkout.js         # Giỏ hàng & đặt hàng COD
│       │       └── admin.js                 # Quản trị CRUD sản phẩm, duyệt đơn, khóa user
│       ├── appsettings.json                 # Cấu hình ApiBaseUrl
│       └── Program.cs
│
├── postman/                                 # PHẦN E: KIỂM THỬ TỰ ĐỘNG POSTMAN / NEWMAN
│   ├── LaptopStore_API.postman_collection.json
│   └── LaptopStore_Local.postman_environment.json
│
└── docs/                                    # TÀI LIỆU ĐỒ ÁN & BÁO CÁO QA
    ├── A_ThietKeHeThong.md                  # Phần A: Thiết kế hệ thống
    ├── D_BoTestCase_80Plus.md               # Phần D: Bộ 80+ Test Cases chi tiết
    └── F_BaoCaoDanhGiaChatLuong.md          # Phần F: Báo cáo đánh giá chất lượng phần mềm
```

---

## 5. Các điểm nhạy cảm dễ phát sinh lỗi thực tế (Ghi chú góc nhìn QA)

Để phục vụ việc thiết kế **80+ Test Cases ở Phần D** và kiểm thử thực tế bằng **Postman ở Phần E** (mà không cần cài lỗi giả), kiến trúc trên có các điểm biên nghiệp vụ quan trọng cần lưu ý:

1. **Hiệu lực tức thời khi khóa tài khoản (`IsLocked`)**: JWT là stateless — nếu Admin khóa tài khoản User trong khi JWT của User vẫn còn hạn, hệ thống cần kiểm tra trạng thái `IsLocked` trong DB (hoặc ở tầng Service/Middleware xác thực) để chặn ngay các thao tác đặt hàng/cập nhật của tài khoản bị khóa.
2. **Tranh chấp & biến động tồn kho giữa Giỏ hàng và Đặt hàng**: Lúc thêm vào giỏ còn 5 máy, nhưng trước khi bấm Đặt hàng người khác đã mua hết 4 máy (chỉ còn 1). API `POST /api/orders` phải kiểm tra lại `Stock` thực tế bên trong **Database Transaction** trước khi trừ kho.
3. **Giá trị biên trong lọc & phân trang**: `minPrice > maxPrice`, `page <= 0`, `pageSize > 50` hoặc âm, `quantity = 0` hoặc số âm, chuỗi tìm kiếm chứa ký tự đặc biệt SQL (`' OR 1=1 --`) hoặc thẻ `<script>`.
4. **Ràng buộc khóa ngoại khi xóa sản phẩm**: Nếu xóa cứng (`DELETE`) một laptop đã nằm trong đơn hàng cũ sẽ gây lỗi `SqlException` (FK constraint). Do đó API xóa cần kiểm tra: nếu đã phát sinh trong `OrderItems` thì chuyển sang xóa mềm (`IsActive = false`) và dọn khỏi các giỏ hàng chưa đặt.
