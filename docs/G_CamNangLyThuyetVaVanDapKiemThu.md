# CẨM NANG LÝ THUYẾT KIỂM THỬ PHẦN MỀM & ỨNG DỤNG THỰC CHIẾN VÀO ĐỀ TÀI LAPTOPSTORE

Tài liệu này được biên soạn theo hướng **dễ hiểu – đi từ bản chất đến thực hành**, giúp bạn nắm vững lý thuyết môn **Kiểm thử phần mềm (Software Testing)** và hiểu rõ từng phần chúng ta đã xây dựng từ **Phần A → Phần F** để tự tin thuyết trình và trả lời vấn đáp.

---

## 1. Bản chất của Kiểm thử phần mềm (Hiểu đúng từ gốc)

### 1.1. Ba khái niệm nền tảng hay bị hỏi nhất: Error → Defect (Bug) → Failure
Trong đời thường ta hay gọi chung là "lỗi", nhưng trong môn Kiểm thử phần mềm (chuẩn quốc tế ISTQB), chúng được phân biệt rất rõ theo chuỗi nhân quả:

```mermaid
flowchart LR
    E["1. Error / Mistake\n(Sai sót của lập trình viên)"] --> D["2. Defect / Fault / Bug\n(Khiếm khuyết nằm trong code)"]
    D --> F["3. Failure\n(Sự cố biểu hiện khi chạy thật)"]
```

- **Ví dụ gắn ngay vào dự án LaptopStore của bạn:**
  1. **Error (Sai sót con người):** Giả sử lúc viết hàm hủy đơn, lập trình viên quên mất quy định *"chỉ được hủy khi đơn còn Chờ xác nhận"*.
  2. **Defect / Bug (Lỗi trong mã nguồn):** Trong file [OrderService.cs](file:///d:/KiemThuPhanMemWebsiteBanLaptop/src/LaptopStore.Api/Services/Implementations/OrderService.cs) thiếu dòng `if (order.Status != OrderStatusConstants.Pending) throw ...`.
  3. **Failure (Sự cố thực thi):** Khi Tester chạy `TC-086` trên Postman gửi lệnh hủy một đơn đã `"Hoàn thành"`, API lại trả về `200 OK` và cộng dư thêm 1 máy vào kho! *(Trong dự án của chúng ta, nhờ code đã rào chặt điều kiện này nên `TC-086` trả về đúng `400 Bad Request` → Không xảy ra Failure).*

### 1.2. Tại sao đề tài lại chọn "Kiểm thử API bằng Postman" thay vì chỉ bấm trên giao diện Web?
Hãy hình dung mô hình **Kim tự tháp Kiểm thử (Testing Pyramid)** gồm 3 tầng:
1. **Đáy tháp – Unit Test:** Kiểm tra từng hàm C# riêng lẻ.
2. **Thân tháp – Integration & API Test (Trọng tâm đề tài của bạn):** Kiểm tra trực tiếp tầng giao tiếp HTTP/JSON giữa Client – Backend – SQL Server thông qua Postman.
3. **Đỉnh tháp – UI / End-to-End Test:** Mở trình duyệt bấm nút như người dùng thật.

> [!IMPORTANT]
> **Tại sao chỉ test trên giao diện Web là KHÔNG ĐỦ?**
> Trên giao diện Web ([Products/Detail.cshtml](file:///d:/KiemThuPhanMemWebsiteBanLaptop/src/LaptopStore.Web/Views/Products/Detail.cshtml)), ô nhập số lượng có `min="1"` nên người dùng bình thường không gõ số `-5` được, và nút *"Quản trị Admin"* cũng bị ẩn đi nếu bạn đăng nhập tài khoản `USER`.
> **NHƯNG** kẻ tấn công hoặc một ứng dụng Mobile bị lỗi không dùng giao diện Web đó — họ dùng công cụ như Postman gọi thẳng vào `POST http://localhost:5080/api/cart/items` với `"quantity": -5`, `"unitPrice": 1000`, hoặc mang Token của `USER` gọi thẳng vào `DELETE /api/products/1`!
> **Kiểm thử API bằng Postman** chính là bóc bỏ lớp vỏ giao diện để kiểm tra trực tiếp "bộ não" Backend có thực sự an toàn, đúng nghiệp vụ và chịu tải tốt hay không.

---

## 2. Phương pháp Kiểm thử Hộp đen vs Hộp trắng vs Hộp xám trong dự án này

| Phương pháp | Khái niệm lý thuyết | Cách chúng ta đã áp dụng vào LaptopStore |
|---|---|---|
| **Kiểm thử Hộp đen (Black-box Testing)** | Coi hệ thống như chiếc hộp kín: không nhìn code bên trong, chỉ dựa vào tài liệu yêu cầu để đưa **Đầu vào (Input)** và đối chiếu **Đầu ra (Expected Output)**. | Dựa vào bảng đặc tả 25 API ở [A_ThietKeHeThong.md](file:///d:/KiemThuPhanMemWebsiteBanLaptop/docs/A_ThietKeHeThong.md): Gửi đăng ký thiếu Email (`TC-006`) → kỳ vọng nhận mã `400 Bad Request`; lọc laptop ASUS 16GB (`TC-024`) → kỳ vọng danh sách trả về toàn máy ASUS 16GB. |
| **Kiểm thử Hộp trắng (White-box Testing)** | Nhìn trực tiếp vào từng dòng code, nhánh `if/else`, vòng lặp để kiểm tra độ phủ câu lệnh. | Thường dùng khi lập trình viên tự viết Unit Test cho hàm C#. |
| **Kiểm thử Hộp xám (Gray-box Testing)** *(Điểm sáng của đồ án!)* | Kết hợp cả hai: Kiểm thử từ bên ngoài qua Postman (như hộp đen), **nhưng hiểu rõ kiến trúc CSDL, JWT và Transaction bên trong** để đánh trúng những điểm yếu hiểm hóc nhất. | 1. Biết **JWT không lưu trạng thái (Stateless)** → Thiết kế `TC-021`: Admin vừa khóa User thì dùng ngay JWT cũ chưa hết hạn của User đó gọi API xem có chặn được không (`403`).<br>2. Biết CSDL có **Khóa ngoại `OrderItems → Products`** → Thiết kế `TC-042`: Xóa laptop đã từng bán xem có bị văng lỗi `500 SQL FK` hay tự chuyển sang xóa mềm.<br>3. Biết đặt hàng dùng **DB Transaction** → Thiết kế `TC-071`: Giỏ có 2 món, làm món 2 thiếu kho để xem món 1 có được **Rollback** trả lại kho không. |

---

## 3. Năm (05) Kỹ thuật Thiết kế Test Case chuẩn học thuật áp vào 88 Test Cases

Khi giảng viên hỏi: *"Em dựa vào cơ sở lý thuyết nào để nghĩ ra được 88 Test Cases ở Phần D chứ không phải viết ngẫu nhiên?"*, câu trả lời chính là **5 kỹ thuật thiết kế Test Case kinh điển** dưới đây:

### Kỹ thuật 1: Phân hoạch tương đương (Equivalence Partitioning - EP)
- **Lý thuyết:** Miền dữ liệu đầu vào có vô số giá trị (ví dụ giá laptop từ âm vô cùng đến dương vô cùng). Ta không thể test hết mọi con số, mà chia chúng thành các **vùng tương đương** sao cho mọi giá trị trong cùng một vùng đều được hệ thống xử lý giống hệt nhau. Mỗi vùng chỉ cần chọn 1 giá trị đại diện để test.
- **Áp dụng trong dự án (Ví dụ trường Giá bán `Price` của Laptop từ `1.000` đến `999.999.999` VNĐ):**
  - *Vùng không hợp lệ 1 (`< 1.000`):* Chọn giá âm hoặc `0` → Kỳ vọng `400`.
  - *Vùng hợp lệ (`1.000` – `999.999.999`):* Chọn `20.990.000` (`TC-026`) → Kỳ vọng `201 Created`.
  - *Vùng không hợp lệ 2 (`> 999.999.999` hoặc sai kiểu chuỗi):* Kỳ vọng `400`.
  - *Ví dụ khác:* Số điện thoại người nhận chia thành vùng đúng chuẩn VN (`0912345678` - `TC-058`) và vùng sai định dạng (`12345abc` - `TC-062`).

### Kỹ thuật 2: Phân tích giá trị biên (Boundary Value Analysis - BVA)
- **Lý thuyết:** Lập trình viên rất hay nhầm dấu `<` với `<=`, hoặc `>` với `>=`. Do đó **70% lỗi logic nằm ngay ở ranh giới giữa vùng hợp lệ và vùng không hợp lệ**. Kỹ thuật BVA yêu cầu test ngay tại: `Biên - 1`, `Đúng tại Biên`, và `Biên + 1`.
- **Áp dụng trực tiếp trong dự án:**
  - **Độ dài mật khẩu (`MinimumLength = 6`):**
    - Sát dưới biên (`5` ký tự `"12345"`): `TC-010` → Phải bị chặn (`400`).
    - Đúng tại biên (`6` ký tự `"123456"`): `TC-011` → Phải thành công (`201`).
  - **Số lượng đặt mua so với Tồn kho (Laptop #16 có `Stock = 1`):**
    - Biên dưới không hợp lệ (`quantity = 0`): `TC-049` → Bị chặn (`400`).
    - Đúng biên tồn kho (`quantity = 1 == Stock`): `TC-051` → Thành công (`200`).
    - Sát trên biên tồn kho (`quantity = 2 > Stock`): `TC-056` → Bị chặn (`400`).
  - **Phân trang (`MaxPageSize = 50`):** Test `pageSize = 50` vs `pageSize = 51` (`TC-034`), và lý do hủy đơn tối đa `300` ký tự → test chuỗi `301` ký tự (`TC-080`).

### Kỹ thuật 3: Bảng quyết định (Decision Table Testing)
- **Lý thuyết:** Dùng khi một API có nhiều điều kiện kết hợp với nhau để quyết định kết quả.
- **Áp dụng cho cơ chế Xác thực & Phân quyền trên API Quản trị (VD `GET /api/admin/users`):**

| Điều kiện / Quy tắc | Quy tắc 1 (`TC-013`) | Quy tắc 2 (`TC-014`) | Quy tắc 3 (`TC-015`) | Quy tắc 4 (`TC-021`) | Quy tắc 5 (`TC-016`) |
|---|:---:|:---:|:---:|:---:|:---:|
| Có gửi JWT Token? | Không | Có | Có | Có | Có |
| Token còn hạn (`exp > now`)? | — | **Không (Hết hạn)** | Có | Có | Có |
| Tài khoản không bị khóa (`!IsLocked`)? | — | — | Có | **Không (Bị khóa)** | Có |
| Có Role = `ADMIN`? | — | — | **Không (`USER`)** | — | **Có (`ADMIN`)** |
| **Kết quả mong đợi** | **`401 Unauthorized`** | **`401 Unauthorized`** | **`403 Forbidden`** | **`403 Forbidden`** | **`200 OK`** |

### Kỹ thuật 4: Kiểm thử chuyển đổi trạng thái (State Transition Testing)
- **Lý thuyết:** Hệ thống có các trạng thái hữu hạn; ta phải kiểm thử **cả những bước chuyển hợp lệ** lẫn **cố tình ép hệ thống chuyển theo chiều bị cấm**.
- **Áp dụng cho Máy trạng thái Đơn hàng (`Orders.Status`):**

```mermaid
stateDiagram-v2
    [*] --> Pending : Khách đặt hàng COD (TC-058)\n[Trừ tồn kho]
    Pending --> Shipping : Admin duyệt giao (TC-076)
    Pending --> Cancelled : Khách hủy (TC-074) hoặc Admin hủy\n[Hoàn lại tồn kho]
    Shipping --> Completed : Admin xác nhận giao xong (TC-076)
    Shipping --> Cancelled : Admin hủy do giao thất bại (TC-088)\n[Hoàn lại tồn kho]
    Completed --> [*]
    Cancelled --> [*]
```

- **Test chuyển hợp lệ:** `Pending → Cancelled` bởi User (`TC-074`), `Pending → Shipping → Completed` bởi Admin (`TC-076`), `Shipping → Cancelled` hoàn kho bởi Admin (`TC-088`).
- **Test chuyển bất hợp lệ (Negative State Transition):**
  - User cố hủy đơn đã `Completed` (`TC-086` → Chặn `400`).
  - Admin nhảy cóc `Pending → Completed` bỏ qua bước giao hàng, hoặc lùi từ `Completed → Cancelled` (`TC-087` → Chặn `400`).

### Kỹ thuật 5: Đoán lỗi & Kiểm thử Bảo mật (Error Guessing & Security Testing)
Dựa trên kinh nghiệm QA về các lỗ hổng phổ biến của website thương mại điện tử:
1. **SQL Injection (`TC-017`, `TC-038`, `TC-069`, `TC-085`):** Gửi `' OR 1=1; DROP TABLE Products; --` để xem Backend có nối chuỗi SQL thủ công hay không (EF Core dùng Parameterized Query nên an toàn 100%).
2. **XSS - Cross-Site Scripting (`TC-018`, `TC-039`, `TC-068`, `TC-084`):** Khách hàng đặt đơn ghi chú `<script>...</script>` nhằm tấn công trình duyệt của Admin lúc Admin mở xem đơn (Blind XSS) → Bị `[NoHtmlScript]` chặn ngay từ cửa API với mã `400`.
3. **IDOR - Xem/sửa trộm tài nguyên người khác (`TC-083`):** User B đăng nhập hợp lệ rồi đoán ID đơn hàng `#3` của User A để gọi `GET /api/orders/3` → Bị `OrderService` chặn `403 Forbidden`.
4. **Price Tampering - Sửa giá trong Request (`TC-054`):** Khi gọi `POST /api/cart/items`, cố tình truyền thêm `"unitPrice": 1000` vào JSON → Backend chỉ nhận `ProductId` và `Quantity`, tự truy vấn giá thật `15.490.000đ` từ DB.

---

## 4. Giải mã cách hoạt động của Postman Tự động (Phần E)

Khi bạn mở file [LaptopStore_API.postman_collection.json](file:///d:/KiemThuPhanMemWebsiteBanLaptop/postman/LaptopStore_API.postman_collection.json) trong Postman, mỗi một Test Case chạy tự động qua **3 bước khép kín**:

```mermaid
sequenceDiagram
    participant Pre as 1. Pre-request Script (JS)
    participant API as 2. LaptopStore.Api (.NET 8)
    participant Test as 3. Tests Script (pm.test)
    participant Env as Biến Environment

    Pre->>Env: Chuẩn bị dữ liệu động (email mới, gán {{token}} đúng vai trò)
    Pre->>API: Gửi HTTP Request ({{base_url}}/api/...) + Bearer {{token}}
    API-->>Test: Trả về HTTP Status + Thời gian (ms) + JSON {success, message, data}
    Test->>Test: Tự động chấm 4 tiêu chí (Status, JSON Schema, Giá trị, < 1000ms)
    Test->>Env: Lưu token / created_id mới vào Environment cho TC kế tiếp dùng!
```

### Đọc hiểu nhanh một đoạn Script `pm.test` trong Postman của bạn:
```javascript
// Tiêu chí 1: Kiểm tra hiệu năng (SLA < 1000ms)
pm.test('Thời gian phản hồi < 1000ms', function () {
    pm.expect(pm.response.responseTime).to.be.below(1000);
});

// Tiêu chí 2: Kiểm tra cấu trúc khung JSON thống nhất
pm.test('Đúng cấu trúc { success, message, data }', function () {
    const json = pm.response.json();
    pm.expect(json).to.have.all.keys('success', 'message', 'data');
});

// Tiêu chí 3 & 4: Kiểm tra mã HTTP, nghiệp vụ và lưu biến dây chuyền
pm.test('TC-002: HTTP 200 OK và lưu JWT Token', function () {
    pm.response.to.have.status(200);
    const json = pm.response.json();
    pm.expect(json.success).to.eql(true);
    pm.expect(json.data.user.role).to.eql('USER');
    // Tự động cất token vào biến môi trường để các API Giỏ hàng/Đặt hàng sau tự lấy dùng!
    pm.environment.set('token', json.data.token);
});
```

---

## 5. Tại sao 88/88 Test Case đều Pass mà Báo cáo Phần F vẫn nêu được 4 Bug?

Đây là điểm thể hiện **tư duy QA chuyên sâu** dựa trên **7 Nguyên lý Kiểm thử của ISTQB**:
1. **Nguyên lý 1:** *"Kiểm thử chỉ chứng minh sự hiện diện của lỗi, không bao giờ chứng minh phần mềm hoàn toàn không có lỗi."*
2. **Nguyên lý 5 (Nghịch lý thuốc trừ sâu - Pesticide Paradox):** *"Nếu chỉ lặp đi lặp lại một bộ test case cố định, bộ test đó sẽ không tìm thêm được lỗi mới."*

Trong dự án của bạn:
- Bộ **88 Test Cases** kiểm tra toàn bộ **yêu cầu chức năng, phân quyền, giá trị biên và bảo mật dữ liệu đầu vào** → Đạt **88/88 Pass (100%)**, chứng minh code đáp ứng đúng đặc tả đề bài.
- Tuy nhiên, một kỹ sư QA giỏi không dừng lại ở đó mà thực hiện thêm **Kiểm thử thăm dò phi chức năng (Exploratory Non-Functional Testing)**:
  - Bắn liên tiếp 20 lần đăng nhập sai trong vài giây → Phát hiện **`BUG-001` (Thiếu Rate Limiting chống Brute-force / nghẽn CPU do BCrypt)**.
  - Phân tích cơ chế khóa dòng khi nhiều giao dịch mua cùng 1 chiếc laptop cuối cùng trong mili-giây cao điểm → Phát hiện rủi ro **`BUG-002` (Thiếu `RowVersion` Optimistic Concurrency)**.
  - Đóng vai Admin vận hành sau khi sản phẩm bị xóa mềm ở `TC-042` → Phát hiện **`BUG-003` (Sản phẩm xóa mềm bị ẩn khỏi bảng Admin nên khó mở bán lại trên UI)** và **`BUG-004` (`ImageUrl` chưa kiểm tra chuẩn `http/https`)**.

Cách làm này vừa giữ cho mã nguồn sạch (không cài lỗi giả ngô nghê), vừa có mục **Bug Report & Đề xuất bảo trì** cực kỳ thuyết phục, thực tế và đúng chuẩn kỹ nghệ phần mềm!

---

## 6. Bộ 8 Câu hỏi Vấn đáp Giảng viên hay hỏi nhất & Gợi ý trả lời

> [!TIP]
> Bạn có thể đọc kỹ 8 câu hỏi – đáp ngắn gọn dưới đây để chuẩn bị cho buổi báo cáo / bảo vệ đồ án.

1. **Hỏi: Tại sao mọi API của em đều bọc trong `{ success, message, data }`, kể cả khi lỗi 400, 401, 403, 500?**
   - **Đáp:** Mặc định ASP.NET Core trả body rỗng khi lỗi `401/403` và trả `ProblemDetails` khi lỗi `400`, làm Frontend `fetch()` và script Postman rất khó xử lý đồng nhất. Em đã tùy biến `ExceptionHandlingMiddleware`, `InvalidModelStateResponseFactory` và `JwtBearerEvents` ở [Program.cs](file:///d:/KiemThuPhanMemWebsiteBanLaptop/src/LaptopStore.Api/Program.cs) để chuẩn hóa 100% phản hồi về một hợp đồng JSON duy nhất, đồng thời không bao giờ làm lộ StackTrace nội bộ ra ngoài.

2. **Hỏi: Tại sao nhóm API Đăng nhập/Đăng ký có thời gian phản hồi ~250–480ms, trong khi API Sản phẩm/Giỏ hàng chỉ mất ~2–15ms? Có phải API Đăng nhập bị viết chậm không?**
   - **Đáp:** Không phải lỗi chậm mà là **chủ đích bảo mật**. Em sử dụng thuật toán băm mật khẩu **BCrypt với `WorkFactor = 11`** ($2^{11} = 2048$ vòng lặp). BCrypt được thiết kế tốn khoảng ~250ms CPU mỗi lần kiểm tra để nếu hacker lấy trộm được DB cũng không thể dùng GPU dò hàng tỷ mật khẩu mỗi giây như MD5/SHA256. Và toàn bộ các request này vẫn nằm dưới ngưỡng yêu cầu `< 1000ms`.

3. **Hỏi: JWT là Stateless (không lưu phiên trên Server), vậy khi Admin bấm khóa một tài khoản đang đăng nhập dở thì người đó có tiếp tục đặt hàng được không?**
   - **Đáp:** Nếu chỉ dùng `[Authorize]` mặc định thì họ vẫn đặt hàng được cho đến khi JWT hết hạn (24h). Để xử lý rủi ro này, ở tầng `UserService` em cài đặt hàm `EnsureActiveUserAsync()` đối chiếu cờ `IsLocked` trong DB trước mọi thao tác nhạy cảm (hồ sơ, giỏ hàng, đặt/hủy đơn) và đã kiểm chứng thực tế bằng `TC-021` và `TC-067` (chặn `403` ngay tức thì).

4. **Hỏi: Chuyện gì xảy ra nếu giỏ hàng có 2 chiếc laptop, chiếc thứ 1 còn hàng nhưng chiếc thứ 2 vừa hết hàng ngay lúc bấm Đặt hàng?**
   - **Đáp:** Toàn bộ hàm `CreateOrderFromCartAsync` trong [OrderService.cs](file:///d:/KiemThuPhanMemWebsiteBanLaptop/src/LaptopStore.Api/Services/Implementations/OrderService.cs) được đặt trong **Database Transaction (`BeginTransactionAsync`)**. Khi phát hiện chiếc thứ 2 không đủ tồn kho, hệ thống ném ngoại lệ nghiệp vụ `400 Bad Request` và tự động **Rollback** toàn bộ Transaction — chiếc thứ 1 không bị trừ kho oan và giỏ hàng vẫn giữ nguyên. Kịch bản này đã được kiểm chứng tự động ở `TC-071`.

5. **Hỏi: Tại sao trong bảng `OrderItems` em lại lưu thêm `ProductName` và `UnitPrice` trong khi đã có khóa ngoại `ProductId` trỏ sang bảng `Products`? Có bị dư thừa dữ liệu không?**
   - **Đáp:** Đây là thiết kế **Snapshot lịch sử giao dịch** bắt buộc trong thương mại điện tử. Giá laptop thay đổi liên tục theo thị trường; nếu không lưu `UnitPrice` tại thời điểm mua vào `OrderItems`, khi Admin tăng giá laptop vào tháng sau thì tổng tiền trên hóa đơn cũ của khách hàng tháng trước sẽ bị tính sai lệch. Em đã kiểm chứng tính bất biến này ở `TC-060`.

6. **Hỏi: Nếu Admin xóa một sản phẩm laptop đã từng có khách đặt mua trong quá khứ thì hệ thống xử lý thế nào?**
   - **Đáp:** Khóa ngoại `OrderItems -> Products` được cấu hình `DeleteBehavior.Restrict` để bảo vệ lịch sử hóa đơn. Khi Admin gọi `DELETE /api/products/{id}`, hệ thống kiểm tra sản phẩm đã từng phát sinh trong `OrderItems` chưa: nếu chưa có đơn thì **xóa cứng (Hard Delete)** (`TC-041`); nếu đã có đơn thì tự động chuyển sang **xóa mềm (`IsActive = false`)** và dọn khỏi các giỏ hàng chưa thanh toán (`TC-042`), vừa tránh lỗi `500 Foreign Key Constraint`, vừa giữ nguyên hóa đơn cũ.

7. **Hỏi: Làm sao bộ Postman Collection của em có thể chạy lặp đi lặp lại nhiều lần bằng Collection Runner hoặc Newman mà không bị lỗi trùng Email đăng ký?**
   - **Đáp:** Tại `Pre-request Script` của `TC-001`, em dùng `Date.now()` để sinh email động theo dấu thời gian thực (`testuser_<timestamp>@laptopstore.vn`), sau đó lưu `{{dynamic_email}}`, `{{token}}`, `{{created_product_id}}`, `{{created_order_id}}` vào biến môi trường để truyền tự động xuyên suốt từ `TC-001` đến `TC-088`, đồng thời không làm hỏng dữ liệu Seed gốc.

8. **Hỏi: Qua quá trình kiểm thử, nếu được cải tiến hệ thống tiếp theo em sẽ ưu tiên làm gì nhất?**
   - **Đáp:** Ngắn hạn em ưu tiên xử lý ngay `BUG-001` bằng cách bật `RateLimiter` của .NET 8 cho endpoint `/api/auth/login` để chặn tấn công Brute-force, và thêm `[Timestamp] RowVersion` vào bảng `Products` (`BUG-002`) để chống tranh chấp tồn kho khi có Flash Sale lượng truy cập đồng thời cực lớn. Dài hạn em sẽ tích hợp lệnh `newman run` vào GitHub Actions để tự động chạy 88 Test Cases mỗi khi có code mới (Regression Testing).
