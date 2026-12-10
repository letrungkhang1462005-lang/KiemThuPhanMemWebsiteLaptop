# TÀI LIỆU THIẾT KẾ KIỂM THỬ HỘP TRẮNG (WHITE-BOX TESTING)
**Kỹ thuật Đồ thị luồng điều khiển (CFG), Độ phức tạp McCabe $V(G)$ & Đường thi hành cơ sở (Basis Path Testing)**

---

## 1. Cơ sở lý thuyết Kiểm thử Hộp trắng áp dụng trong dự án

### 1.1. Mục tiêu và Độ phủ kiểm thử (Code Coverage Criteria)
Kiểm thử hộp trắng (White-box / Structural Testing) đi sâu vào cấu trúc mã nguồn C# bên trong tầng `Services` của `LaptopStore.Api` để đảm bảo mọi dòng lệnh và mọi nhánh rẽ logic đều được thực thi và kiểm chứng ít nhất một lần:

- **Độ phủ câu lệnh – Statement Coverage ($C_1$):** Tỷ lệ phần trăm các đỉnh câu lệnh trên đồ thị CFG được đi qua ít nhất 1 lần:
  $$C_1 = \frac{\text{Số câu lệnh (Nodes) đã thực thi}}{\text{Tổng số câu lệnh (Nodes)}} \times 100\%$$
- **Độ phủ nhánh / quyết định – Branch / Decision Coverage ($C_2$):** Tỷ lệ phần trăm các nhánh kết quả `True` và `False` của mọi nút điều kiện (`if`, `||`, `??`, `switch`, `foreach`) được đi qua ít nhất 1 lần:
  $$C_2 = \frac{\text{Số nhánh (True/False) đã thực thi}}{\text{Tổng số nhánh quyết định}} \times 100\%$$

*(Lưu ý lý thuyết: Đạt $100\%$ Độ phủ nhánh $C_2$ trên đồ thị không có mã chết luôn kéo theo đạt $100\%$ Độ phủ câu lệnh $C_1$).*

### 1.2. Quy trình Kiểm thử đường cơ sở của Thomas McCabe (Basis Path Testing)
Đối với mỗi hàm nghiệp vụ, ta thực hiện tuần tự 5 bước chuẩn mực:
1. **Đánh số Nút (Nodes):** Chia mã nguồn C# thành các khối lệnh tuần tự (`N1, N2...`) và các nút điều kiện nhị phân đơn (chỉ có 2 nhánh ra `True` / `False`), quy tụ mọi điểm thoát (`return`, `throw`) về một đỉnh kết thúc duy nhất (`End`).
2. **Vẽ Đồ thị luồng điều khiển (Control Flow Graph - CFG):** Biểu diễn các đỉnh ($N$) và các cung có hướng ($E$). Quy ước ký hiệu trên sơ đồ:
   - Hình bo tròn `([ ])`: Điểm bắt đầu (`Start`) và kết thúc (`End`).
   - Hình thoi `{ }`: Nút điều kiện rẽ nhánh nhị phân (Predicate Node).
   - Hình chữ nhật `[ ]`: Khối câu lệnh xử lý tuần tự hoặc lệnh `throw` / `return`.
3. **Tính Độ phức tạp Cyclomatic $V(G)$ bằng 2 công thức đối chứng:**
   $$V(G) = E - N + 2 = P + 1$$
   *(Trong đó: $E$ là tổng số cung, $N$ là tổng số đỉnh tính cả đỉnh `End`, $P$ là tổng số nút điều kiện nhị phân hình thoi).*
4. **Xác định tập Đường thi hành cơ sở độc lập (Independent Basis Paths):** Liệt kê đúng $V(G)$ đường đi từ `Start` đến `End` sao cho mỗi đường mới đi qua ít nhất một cung (edge) chưa từng xuất hiện ở các đường trước đó.
5. **Thiết kế Bảng Test Case Hộp trắng:** Chọn bộ dữ liệu đầu vào (Input) và trạng thái CSDL để ép luồng thực thi chạy chính xác theo từng đường cơ sở, đồng thời đối chiếu với Test Case Postman thực tế.

---

## 2. Danh sách 5 Hàm nghiệp vụ cốt lõi được chọn kiểm thử Hộp trắng

Năm hàm dưới đây đại diện cho **5 phân hệ chức năng chính** và chứa nhiều nhánh logic, vòng lặp, Transaction nhất trong hệ thống:

| STT | Phân hệ | Tên Lớp & Phương thức | Vị trí mã nguồn | Số đỉnh ($N$) | Số cung ($E$) | Số ĐK ($P$) | Độ phức tạp $V(G)$ |
|:---:|---|---|---|:---:|:---:|:---:|:---:|
| 1 | Tài khoản & Auth | `AuthService.LoginAsync` | [AuthService.cs](file:///d:/KiemThuPhanMemWebsiteBanLaptop/src/LaptopStore.Api/Services/Implementations/AuthService.cs#L51-L76) | 8 | 10 | 3 | **4** |
| 2 | Sản phẩm Laptop | `ProductService.DeleteProductAsync` | [ProductService.cs](file:///d:/KiemThuPhanMemWebsiteBanLaptop/src/LaptopStore.Api/Services/Implementations/ProductService.cs#L124-L146) | 8 | 9 | 2 | **3** |
| 3 | Giỏ hàng | `CartService.AddToCartAsync` | [CartService.cs](file:///d:/KiemThuPhanMemWebsiteBanLaptop/src/LaptopStore.Api/Services/Implementations/CartService.cs#L32-L76) | 13 | 16 | 4 | **5** |
| 4 | Đặt hàng COD | `OrderService.CreateOrderFromCartAsync` | [OrderService.cs](file:///d:/KiemThuPhanMemWebsiteBanLaptop/src/LaptopStore.Api/Services/Implementations/OrderService.cs#L33-L112) | 13 | 16 | 4 | **5** |
| 5 | Quản lý Đơn hàng | `OrderService.UpdateOrderStatusByAdminAsync` | [OrderService.cs](file:///d:/KiemThuPhanMemWebsiteBanLaptop/src/LaptopStore.Api/Services/Implementations/OrderService.cs#L220-L283) | 16 | 21 | 6 | **7** |
| — | **TỔNG HỢP** | **5 Hàm cốt lõi toàn hệ thống** | `Services/Implementations/` | **58** | **72** | **19** | **24 Paths (24 TCs)** |

---

## 3. Phân tích chi tiết từng Hàm nghiệp vụ

---

### HÀM 1: `AuthService.LoginAsync(LoginDto dto)` — Xác thực đăng nhập & Kiểm tra khóa

#### 3.1.1. Mã nguồn C# đánh số nút lệnh ([AuthService.cs](file:///d:/KiemThuPhanMemWebsiteBanLaptop/src/LaptopStore.Api/Services/Implementations/AuthService.cs#L51-L76))

*(Lưu ý: Biểu thức điều kiện ghép `user == null || !BCrypt.Verify(...)` sử dụng toán tử đoản mạch `||` nên được tách thành 2 nút quyết định đơn `N2` và `N3` để kiểm tra triệt để từng điều kiện con).*

```csharp
public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
{
    /* [N1] Khối khởi tạo & Truy vấn Email */
    var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
    var user = await _userRepository.GetByEmailAsync(normalizedEmail);

    /* [N2 - ĐK P1] Kiểm tra Email không tồn tại */
    if (user == null
    /* [N3 - ĐK P2] Kiểm tra sai mật khẩu BCrypt */
        || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
    {
        /* [N4] Ném lỗi xác thực 401 */
        throw new AppException("Email hoặc mật khẩu không chính xác.", 401);
    }

    /* [N5 - ĐK P3] Kiểm tra tài khoản bị Admin khóa */
    if (user.IsLocked)
    {
        /* [N6] Ném lỗi từ chối truy cập 403 */
        throw new AppException("Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên.", 403);
    }

    /* [N7] Sinh JWT Token & Trả kết quả thành công */
    var (token, expiresAt) = _jwtGenerator.GenerateToken(user);
    return new AuthResponseDto
    {
        Token = token,
        ExpiresAt = expiresAt,
        User = MapToProfileDto(user)
    };
    /* [N8] Điểm kết thúc hàm (End) */
}
```

#### 3.1.2. Sơ đồ Đồ thị luồng điều khiển (CFG - Hàm 1)

```mermaid
flowchart TD
    N1(["N1: Start - Chuẩn hóa Email & GetByEmailAsync"]) --> N2{"N2 (P1): user == null ?"}
    N2 -- "True" --> N4["N4: Throw AppException 401"]
    N2 -- "False" --> N3{"N3 (P2): !BCrypt.Verify ?"}
    N3 -- "True" --> N4
    N3 -- "False" --> N5{"N5 (P3): user.IsLocked ?"}
    N4 --> N8(["N8: End"])
    N5 -- "True" --> N6["N6: Throw AppException 403"]
    N5 -- "False" --> N7["N7: GenerateToken & Return AuthResponseDto"]
    N6 --> N8
    N7 --> N8
```

#### 3.1.3. Tính Độ phức tạp McCabe $V(G)$ & Tập đường cơ sở
- Số đỉnh $N = 8$ (`N1` → `N8`).
- Số cung $E = 10$ (`N1→N2`, `N2→N4`, `N2→N3`, `N3→N4`, `N3→N5`, `N4→N8`, `N5→N6`, `N5→N7`, `N6→N8`, `N7→N8`).
- Số nút điều kiện nhị phân $P = 3$ (`N2`, `N3`, `N5`).
- **Độ phức tạp Cyclomatic:**
  $$V(G) = E - N + 2 = 10 - 8 + 2 = 4 \quad (\text{Đối chứng: } P + 1 = 3 + 1 = 4)$$

**Danh sách 4 đường cơ sở độc lập:**
1. **Path 1.1:** `N1 → N2(True) → N4 → N8` *(Email không tồn tại trong hệ thống)*
2. **Path 1.2:** `N1 → N2(False) → N3(True) → N4 → N8` *(Email đúng nhưng mật khẩu sai)*
3. **Path 1.3:** `N1 → N2(False) → N3(False) → N5(True) → N6 → N8` *(Đúng mật khẩu nhưng tài khoản đang bị khóa)*
4. **Path 1.4:** `N1 → N2(False) → N3(False) → N5(False) → N7 → N8` *(Đăng nhập thành công, cấp JWT)*

#### 3.1.4. Bảng Test Case Hộp trắng — Hàm 1 (`WB-01` → `WB-04`)

| Mã TC | Đường cơ sở (Path) | Giá trị nhánh điều kiện | Trạng thái DB & Input `LoginDto` | Kết quả mong đợi (Hộp trắng) | Ánh xạ TC Postman | Độ phủ đóng góp |
|---|---|---|---|---|---|---|
| **WB-01** | `N1-N2(T)-N4-N8` | `P1=T` (`P2` đoản mạch không chạy) | `email = "ghost@laptopstore.vn"`, `password = "User@123"` (DB không có email này) | Rẽ tại `N2(T)`, thực thi `N4` ném `AppException(401)` | Mở rộng `TC-008` | Phủ `N1, N2(T), N4, N8` |
| **WB-02** | `N1-N2(F)-N3(T)-N4-N8` | `P1=F, P2=T` | `email = "khachhang1@laptopstore.vn"`, `password = "WrongPassword!"` | Qua `N2(F)`, rẽ tại `N3(T)`, thực thi `N4` ném `AppException(401)` | `TC-008` (Pass) | Phủ `N2(F), N3(T)` |
| **WB-03** | `N1-N2(F)-N3(F)-N5(T)-N6-N8` | `P1=F, P2=F, P3=T` | `email = "locked@laptopstore.vn"` (`IsLocked = true`), `password = "User@123"` | Qua `N2(F), N3(F)`, rẽ `N5(T)`, thực thi `N6` ném `AppException(403)` | `TC-020` (Pass) | Phủ `N3(F), N5(T), N6` |
| **WB-04** | `N1-N2(F)-N3(F)-N5(F)-N7-N8` | `P1=F, P2=F, P3=F` | `email = "khachhang1@laptopstore.vn"` (`IsLocked = false`), `password = "User@123"` | Đi thẳng tới `N7`, sinh JWT Token và trả `AuthResponseDto` (`200 OK`) | `TC-002` (Pass) | Phủ `N5(F), N7` (**Đạt 100% $C_1, C_2$**) |

---

### HÀM 2: `ProductService.DeleteProductAsync(int id)` — Quyết định Xóa mềm vs Xóa cứng

#### 3.2.1. Mã nguồn C# đánh số nút lệnh ([ProductService.cs](file:///d:/KiemThuPhanMemWebsiteBanLaptop/src/LaptopStore.Api/Services/Implementations/ProductService.cs#L124-L146))

*(Lưu ý: Toán tử hợp nhất null `?? throw` ở dòng 126–127 bản chất được trình biên dịch C# dịch thành lệnh rẽ nhánh `if (product == null) throw ...` nên được đánh số thành nút quyết định `N2` và khối lệnh `N3`).*

```csharp
public async Task<string> DeleteProductAsync(int id)
{
    /* [N1] Truy vấn sản phẩm kể cả sản phẩm đã ẩn */
    var product = await _productRepository.GetByIdAsync(id, includeInactive: true);
    /* [N2 - ĐK P1] Kiểm tra product == null (toán tử ?? throw) */
    if (product == null)
    {
        /* [N3] Ném lỗi 404 Not Found */
        throw new AppException($"Không tìm thấy laptop có mã #{id} để xóa.", 404);
    }

    /* [N4] Xóa khỏi toàn bộ giỏ hàng tạm & Kiểm tra ràng buộc OrderItems */
    await _cartRepository.RemoveProductFromAllCartsAsync(id);
    var hasOrders = await _productRepository.HasOrderItemsAsync(id);

    /* [N5 - ĐK P2] Sản phẩm đã từng nằm trong đơn hàng lịch sử? */
    if (hasOrders)
    {
        /* [N6] Nhánh Xóa mềm (Soft Delete) bảo toàn khóa ngoại FK */
        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;
        _productRepository.Update(product);
        await _productRepository.SaveChangesAsync();
        return "Sản phẩm đã phát sinh trong đơn hàng lịch sử nên được chuyển sang trạng thái ngừng kinh doanh (xóa mềm).";
    }

    /* [N7] Nhánh Xóa cứng (Hard Delete) khỏi bảng Products */
    _productRepository.Delete(product);
    await _productRepository.SaveChangesAsync();
    return "Đã xóa sản phẩm thành công.";
    /* [N8] Điểm kết thúc hàm (End) */
}
```

#### 3.2.2. Sơ đồ Đồ thị luồng điều khiển (CFG - Hàm 2)

```mermaid
flowchart TD
    N1(["N1: Start - GetByIdAsync(id, includeInactive: true)"]) --> N2{"N2 (P1): product == null ?"}
    N2 -- "True" --> N3["N3: Throw AppException 404"]
    N2 -- "False" --> N4["N4: RemoveProductFromAllCarts & HasOrderItemsAsync"]
    N3 --> N8(["N8: End"])
    N4 --> N5{"N5 (P2): hasOrders == true ?"}
    N5 -- "True" --> N6["N6: Xóa mềm (IsActive = false, Update, Return)"]
    N5 -- "False" --> N7["N7: Xóa cứng (Delete, SaveChanges, Return)"]
    N6 --> N8
    N7 --> N8
```

#### 3.2.3. Tính Độ phức tạp McCabe $V(G)$ & Tập đường cơ sở
- Số đỉnh $N = 8$ (`N1` → `N8`).
- Số cung $E = 9$ (`N1→N2`, `N2→N3`, `N2→N4`, `N3→N8`, `N4→N5`, `N5→N6`, `N5→N7`, `N6→N8`, `N7→N8`).
- Số nút điều kiện nhị phân $P = 2$ (`N2`, `N5`).
- **Độ phức tạp Cyclomatic:**
  $$V(G) = E - N + 2 = 9 - 8 + 2 = 3 \quad (\text{Đối chứng: } P + 1 = 2 + 1 = 3)$$

**Danh sách 3 đường cơ sở độc lập:**
1. **Path 2.1:** `N1 → N2(True) → N3 → N8` *(ID sản phẩm không tồn tại)*
2. **Path 2.2:** `N1 → N2(False) → N4 → N5(True) → N6 → N8` *(Sản phẩm đã từng có đơn đặt mua → Xóa mềm)*
3. **Path 2.3:** `N1 → N2(False) → N4 → N5(False) → N7 → N8` *(Sản phẩm mới tạo chưa ai mua → Xóa cứng)*

#### 3.2.4. Bảng Test Case Hộp trắng — Hàm 2 (`WB-05` → `WB-07`)

| Mã TC | Đường cơ sở (Path) | Giá trị nhánh điều kiện | Trạng thái DB & Input `id` | Kết quả mong đợi (Hộp trắng) | Ánh xạ TC Postman | Độ phủ đóng góp |
|---|---|---|---|---|---|---|
| **WB-05** | `N1-N2(T)-N3-N8` | `P1=T` | `id = 99999` (Không tồn tại trong bảng `Products`) | Rẽ nhánh `N2(T)`, thực thi `N3` ném `AppException(404)` | `TC-030` | Phủ `N1, N2(T), N3, N8` |
| **WB-06** | `N1-N2(F)-N4-N5(T)-N6-N8` | `P1=F, P2=T` | `id = softPid` (Laptop đã có dòng tham chiếu trong bảng `OrderItems`) | Dọn giỏ tại `N4`, rẽ `N5(T)` vào `N6`: cập nhật `IsActive = false`, trả chuỗi thông báo xóa mềm (`200 OK`) | `TC-042` (Pass) | Phủ `N2(F), N4, N5(T), N6` |
| **WB-07** | `N1-N2(F)-N4-N5(F)-N7-N8` | `P1=F, P2=F` | `id = createdProductId` (Laptop mới tạo ở `TC-026`, chưa có `OrderItems`) | Qua `N5(F)` vào `N7`: gọi `_productRepository.Delete`, xóa bản ghi vật lý khỏi DB (`200 OK`) | `TC-041` (Pass) | Phủ `N5(F), N7` (**Đạt 100% $C_1, C_2$**) |

---

### HÀM 3: `CartService.AddToCartAsync(int userId, AddToCartDto dto)` — Kiểm tra kho & Cộng dồn giỏ hàng

#### 3.3.1. Mã nguồn C# đánh số nút lệnh ([CartService.cs](file:///d:/KiemThuPhanMemWebsiteBanLaptop/src/LaptopStore.Api/Services/Implementations/CartService.cs#L32-L76))

```csharp
public async Task<CartDto> AddToCartAsync(int userId, AddToCartDto dto)
{
    /* [N1] Kiểm tra tài khoản hoạt động & Truy vấn sản phẩm đang bán */
    await _userService.EnsureActiveUserAsync(userId);
    var product = await _productRepository.GetByIdAsync(dto.ProductId, includeInactive: false);

    /* [N2 - ĐK P1] Sản phẩm không tồn tại hoặc đã ngừng kinh doanh? */
    if (product == null)
    {
        /* [N3] Ném lỗi 404 */
        throw new AppException("Sản phẩm không tồn tại hoặc đã ngừng kinh doanh.", 404);
    }

    /* [N4 - ĐK P2] Sản phẩm đã hết sạch tồn kho? */
    if (product.Stock <= 0)
    {
        /* [N5] Ném lỗi 400 hết hàng */
        throw new AppException($"Sản phẩm '{product.Name}' hiện đã hết hàng.", 400);
    }

    /* [N6] Lấy/tạo giỏ hàng, tìm dòng SP trùng và tính tổng số lượng yêu cầu */
    var cart = await _cartRepository.GetCartByUserIdAsync(userId, createIfMissing: true);
    var existingItem = cart!.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
    var totalRequestedQty = (existingItem?.Quantity ?? 0) + dto.Quantity;

    /* [N7 - ĐK P3] Tổng số lượng yêu cầu vượt quá tồn kho hiện có? */
    if (totalRequestedQty > product.Stock)
    {
        /* [N8] Ném lỗi 400 vượt tồn kho */
        throw new AppException($"Số lượng yêu cầu ({totalRequestedQty}) vượt quá tồn kho...", 400);
    }

    /* [N9 - ĐK P4] Sản phẩm đã có sẵn trong giỏ hàng? */
    if (existingItem != null)
    {
        /* [N10] Nhánh Cộng dồn số lượng vào dòng cũ */
        existingItem.Quantity = totalRequestedQty;
    }
    else
    {
        /* [N11] Nhánh Khởi tạo dòng CartItem mới */
        cart.Items.Add(new CartItem { CartId = cart.Id, ProductId = product.Id, Quantity = dto.Quantity, ... });
    }

    /* [N12] Lưu CSDL & Trả về CartDto mới nhất */
    cart.UpdatedAt = DateTime.UtcNow;
    await _cartRepository.SaveChangesAsync();
    var refreshedCart = await _cartRepository.GetCartByUserIdAsync(userId, createIfMissing: false);
    return MapCartToDto(refreshedCart!);
    /* [N13] Điểm kết thúc hàm (End) */
}
```

#### 3.3.2. Sơ đồ Đồ thị luồng điều khiển (CFG - Hàm 3)

```mermaid
flowchart TD
    N1(["N1: Start - EnsureActiveUser & GetByIdAsync"]) --> N2{"N2 (P1): product == null ?"}
    N2 -- "True" --> N3["N3: Throw AppException 404"]
    N2 -- "False" --> N4{"N4 (P2): product.Stock <= 0 ?"}
    N3 --> N13(["N13: End"])
    N4 -- "True" --> N5["N5: Throw AppException 400 (Hết hàng)"]
    N4 -- "False" --> N6["N6: GetCart, Tìm existingItem, Tính totalRequestedQty"]
    N5 --> N13
    N6 --> N7{"N7 (P3): totalRequestedQty > Stock ?"}
    N7 -- "True" --> N8["N8: Throw AppException 400 (Vượt tồn kho)"]
    N7 -- "False" --> N9{"N9 (P4): existingItem != null ?"}
    N8 --> N13
    N9 -- "True" --> N10["N10: Cộng dồn existingItem.Quantity"]
    N9 -- "False" --> N11["N11: Thêm mới cart.Items.Add(...)"]
    N10 --> N12["N12: SaveChangesAsync & Return CartDto"]
    N11 --> N12
    N12 --> N13
```

#### 3.3.3. Tính Độ phức tạp McCabe $V(G)$ & Tập đường cơ sở
- Số đỉnh $N = 13$ (`N1` → `N13`).
- Số cung $E = 16$.
- Số nút điều kiện nhị phân $P = 4$ (`N2`, `N4`, `N7`, `N9`).
- **Độ phức tạp Cyclomatic:**
  $$V(G) = E - N + 2 = 16 - 13 + 2 = 5 \quad (\text{Đối chứng: } P + 1 = 4 + 1 = 5)$$

**Danh sách 5 đường cơ sở độc lập:**
1. **Path 3.1:** `N1 → N2(T) → N3 → N13` *(Sản phẩm không tồn tại)*
2. **Path 3.2:** `N1 → N2(F) → N4(T) → N5 → N13` *(Sản phẩm hết hàng `Stock = 0`)*
3. **Path 3.3:** `N1 → N2(F) → N4(F) → N6 → N7(T) → N8 → N13` *(Yêu cầu vượt số lượng tồn kho)*
4. **Path 3.4:** `N1 → N2(F) → N4(F) → N6 → N7(F) → N9(F) → N11 → N12 → N13` *(Thêm mới sản phẩm chưa có trong giỏ)*
5. **Path 3.5:** `N1 → N2(F) → N4(F) → N6 → N7(F) → N9(T) → N10 → N12 → N13` *(Cộng dồn sản phẩm đã có sẵn trong giỏ)*

#### 3.3.4. Bảng Test Case Hộp trắng — Hàm 3 (`WB-08` → `WB-12`)

| Mã TC | Đường cơ sở (Path) | Giá trị nhánh điều kiện | Trạng thái DB & Input `AddToCartDto` | Kết quả mong đợi (Hộp trắng) | Ánh xạ TC Postman | Độ phủ đóng góp |
|---|---|---|---|---|---|---|
| **WB-08** | `N1-N2(T)-N3-N13` | `P1=T` | `userId = 2`, `ProductId = 99999, Quantity = 1` | Ném `AppException(404)` tại `N3` | `TC-047` (Pass) | Phủ `N1, N2(T), N3, N13` |
| **WB-09** | `N1-N2(F)-N4(T)-N5-N13` | `P1=F, P2=T` | `userId = 2`, `ProductId = 17` (MSI Prestige 13 có `Stock = 0`), `Quantity = 1` | Rẽ `N4(T)`, ném `AppException(400)` hết hàng tại `N5` | `TC-057` (Pass) | Phủ `N2(F), N4(T), N5` |
| **WB-10** | `N1-N2(F)-N4(F)-N6-N7(T)-N8-N13` | `P1=F, P2=F, P3=T` | `userId = 2`, `ProductId = 16` (`Stock = 1`), `Quantity = 2` | Tính `totalRequestedQty = 2 > 1`, rẽ `N7(T)` ném `AppException(400)` tại `N8` | `TC-056` (Pass) | Phủ `N4(F), N6, N7(T), N8` |
| **WB-11** | `N1-N2(F)-N4(F)-N6-N7(F)-N9(F)-N11-N12-N13` | `P1=F, P2=F, P3=F, P4=F` | Giỏ đang trống (`existingItem == null`); `ProductId = 4` (`Stock = 30`), `Quantity = 2` | Rẽ `N9(F)` vào `N11` tạo `CartItem` mới, lưu tại `N12` (`200 OK`) | `TC-044` (Pass) | Phủ `N7(F), N9(F), N11, N12` |
| **WB-12** | `N1-N2(F)-N4(F)-N6-N7(F)-N9(T)-N10-N12-N13` | `P1=F, P2=F, P3=F, P4=T` | Giỏ đã có SP `#4` (`Quantity = 1`); gửi tiếp `ProductId = 4, Quantity = 2` | Rẽ `N9(T)` vào `N10` cộng dồn `existingItem.Quantity = 3`, lưu tại `N12` (`200 OK`) | `TC-055` (Pass) | Phủ `N9(T), N10` (**Đạt 100% $C_1, C_2$**) |

---

### HÀM 4: `OrderService.CreateOrderFromCartAsync(int userId, CreateOrderDto dto)` — Vòng lặp Đặt hàng & DB Transaction

#### 3.4.1. Mã nguồn C# đánh số nút lệnh ([OrderService.cs](file:///d:/KiemThuPhanMemWebsiteBanLaptop/src/LaptopStore.Api/Services/Implementations/OrderService.cs#L33-L112))

*(Hàm này đặc trưng cho kỹ thuật **Kiểm thử hộp trắng có Vòng lặp `foreach` kết hợp Giao dịch ACID Transaction**: khi bất kỳ nhánh lỗi nào bên trong vòng lặp ném `AppException`, khối `await using var transaction` tự động hủy bỏ / Rollback toàn bộ các lệnh trừ kho ở các vòng lặp trước đó).*

```csharp
public async Task<OrderDto> CreateOrderFromCartAsync(int userId, CreateOrderDto dto)
{
    /* [N1] Kiểm tra tài khoản, Mở Database Transaction & Truy vấn giỏ hàng */
    await _userService.EnsureActiveUserAsync(userId);
    await using var transaction = await _orderRepository.BeginTransactionAsync();
    var cart = await _cartRepository.GetCartByUserIdAsync(userId, createIfMissing: false);

    /* [N2 - ĐK P1] Kiểm tra giỏ hàng trống (cart == null || cart.Items.Count == 0) */
    if (cart == null || cart.Items.Count == 0)
    {
        /* [N3] Ném lỗi 400 giỏ trống (Transaction tự Dispose/Rollback) */
        throw new AppException("Giỏ hàng đang trống, không thể tiến hành đặt hàng.", 400);
    }

    /* [N4] Khởi tạo danh sách OrderItem & Biến cộng tổng tiền */
    var orderItems = new List<OrderItem>();
    decimal totalAmount = 0m;

    /* [N5 - ĐK Vòng lặp P2] Duyệt từng cartItem trong cart.Items (Còn phần tử?) */
    foreach (var cartItem in cart.Items)
    {
        /* [N6] Truy vấn lại sản phẩm mới nhất bên trong phạm vi Transaction */
        var product = await _productRepository.GetByIdAsync(cartItem.ProductId, includeInactive: true);

        /* [N7 - ĐK P3] Sản phẩm không tồn tại hoặc đã bị ngừng kinh doanh (!IsActive)? */
        if (product == null || !product.IsActive)
        {
            /* [N8] Ném lỗi 400 SP ngừng KD -> Rollback Transaction */
            throw new AppException($"Sản phẩm ... đã ngừng kinh doanh...", 400);
        }

        /* [N9 - ĐK P4] Tồn kho thực tế nhỏ hơn số lượng đặt mua? */
        if (product.Stock < cartItem.Quantity)
        {
            /* [N10] Ném lỗi 400 thiếu tồn kho -> Rollback toàn bộ các SP đã trừ trước đó */
            throw new AppException($"Sản phẩm '{product.Name}' chỉ còn {product.Stock} máy...", 400);
        }

        /* [N11] Trừ tồn kho, tính thành tiền, tạo Snapshot OrderItem -> Quay lại [N5] */
        product.Stock -= cartItem.Quantity;
        product.UpdatedAt = DateTime.UtcNow;
        _productRepository.Update(product);
        var lineTotal = product.Price * cartItem.Quantity;
        totalAmount += lineTotal;
        orderItems.Add(new OrderItem { ProductId = product.Id, ProductName = product.Name, UnitPrice = product.Price, ... });
    }

    /* [N12] Sinh mã đơn ORD-*, lưu Order, xóa giỏ hàng & COMMIT TRANSACTION */
    var orderCode = $"ORD-{DateTime.UtcNow:yyyyMMdd}-...";
    var order = new Order { OrderCode = orderCode, UserId = userId, TotalAmount = totalAmount, ... };
    await _orderRepository.AddAsync(order);
    _cartRepository.ClearCartItems(cart.Items);
    await _orderRepository.SaveChangesAsync();
    await transaction.CommitAsync();
    var createdOrder = await _orderRepository.GetByIdWithDetailsAsync(order.Id);
    return MapOrderToDto(createdOrder!);
    /* [N13] Điểm kết thúc hàm (End) */
}
```

#### 3.4.2. Sơ đồ Đồ thị luồng điều khiển (CFG - Hàm 4)

```mermaid
flowchart TD
    N1(["N1: Start - EnsureActiveUser, BeginTransaction & GetCart"]) --> N2{"N2 (P1): Giỏ hàng trống ?"}
    N2 -- "True" --> N3["N3: Throw AppException 400 (Giỏ trống)"]
    N2 -- "False" --> N4["N4: Khởi tạo orderItems = [], totalAmount = 0"]
    N3 --> N13(["N13: End"])
    N4 --> N5{"N5 (P2 - Loop): Còn cartItem trong giỏ ?"}
    N5 -- "True (Vào vòng lặp)" --> N6["N6: GetByIdAsync(cartItem.ProductId)"]
    N5 -- "False (Hết vòng lặp)" --> N12["N12: Tạo Order, Xóa giỏ, CommitAsync & Return 201"]
    N6 --> N7{"N7 (P3): product == null || !IsActive ?"}
    N7 -- "True" --> N8["N8: Throw AppException 400 & Rollback"]
    N7 -- "False" --> N9{"N9 (P4): product.Stock < Quantity ?"}
    N8 --> N13
    N9 -- "True" --> N10["N10: Throw AppException 400 & Rollback"]
    N9 -- "False" --> N11["N11: Trừ Stock, Cộng totalAmount, Thêm OrderItem"]
    N10 --> N13
    N11 -- "Quay lại đầu vòng lặp" --> N5
    N12 --> N13
```

#### 3.4.3. Tính Độ phức tạp McCabe $V(G)$ & Tập đường cơ sở
- Số đỉnh $N = 13$ (`N1` → `N13`).
- Số cung $E = 16$ (bao gồm cung lặp quay ngược `N11 → N5`).
- Số nút điều kiện nhị phân $P = 4$ (`N2`, `N5`, `N7`, `N9`).
- **Độ phức tạp Cyclomatic:**
  $$V(G) = E - N + 2 = 16 - 13 + 2 = 5 \quad (\text{Đối chứng: } P + 1 = 4 + 1 = 5)$$

**Danh sách 5 đường cơ sở độc lập (kết hợp Kiểm thử Vòng lặp 1 lần và $k \ge 2$ lần):**
1. **Path 4.1:** `N1 → N2(T) → N3 → N13` *(Giỏ hàng đang trống)*
2. **Path 4.2:** `N1 → N2(F) → N4 → N5(T) → N6 → N7(T) → N8 → N13` *(Sản phẩm trong giỏ vừa bị ngừng kinh doanh `!IsActive`)*
3. **Path 4.3:** `N1 → N2(F) → N4 → N5(T) → N6 → N7(F) → N9(T) → N10 → N13` *(Vòng lặp 1: Sản phẩm không đủ số lượng tồn kho)*
4. **Path 4.4:** `N1 → N2(F) → N4 → N5(T) → N6 → N7(F) → N9(F) → N11 → N5(F) → N12 → N13` *(Đặt thành công giỏ hàng 1 mặt hàng: chạy 1 chu kỳ lặp rồi Commit)*
5. **Path 4.5:** `N1 → N2(F) → N4 → N5(T) → N6 → N7(F) → N9(F) → N11 → N5(T) → N6 → N7(F) → N9(T) → N10 → N13` *(Chu trình lặp $\ge 2$ phần tử: Mặt hàng 1 đã qua `N11` trừ kho tạm, sang vòng lặp thứ 2 mặt hàng 2 thiếu kho tại `N9(T)` → Ném lỗi tại `N10` và kiểm chứng Transaction Rollback trả lại kho cho mặt hàng 1!)*

#### 3.4.4. Bảng Test Case Hộp trắng — Hàm 4 (`WB-13` → `WB-17`)

| Mã TC | Đường cơ sở (Path) | Giá trị nhánh điều kiện | Trạng thái DB & Input | Kết quả mong đợi (Hộp trắng) | Ánh xạ TC Postman | Độ phủ đóng góp |
|---|---|---|---|---|---|---|
| **WB-13** | `N1-N2(T)-N3-N13` | `P1=T` | Giỏ của User có `0` sản phẩm; gọi `CreateOrderDto` hợp lệ | Thoát sớm tại `N3`, ném `AppException(400)` báo giỏ hàng trống | `TC-070` (Pass) | Phủ `N1, N2(T), N3, N13` |
| **WB-14** | `N1-N2(F)-N4-N5(T)-N6-N7(T)-N8-N13` | `P1=F, P2=T, P3=T` | Giỏ chứa 1 sản phẩm có cờ `IsActive = false` (ngừng kinh doanh) | Vào vòng lặp `N5(T)`, rẽ tại `N7(T)` thực thi `N8` ném `AppException(400)` & Rollback | Mở rộng `TC-072` | Phủ `N2(F), N4, N5(T), N6, N7(T), N8` |
| **WB-15** | `N1-N2(F)-N4-N5(T)-N6-N7(F)-N9(T)-N10-N13` | `P1=F, P2=T, P3=F, P4=T` | Giỏ chứa 1 sản phẩm có `Quantity = 3` nhưng DB hiện chỉ còn `Stock = 1` | Rẽ tại `N9(T)`, thực thi `N10` ném `AppException(400)` báo thiếu kho | Phần đơn của `TC-071` | Phủ `N7(F), N9(T), N10` |
| **WB-16** | `N1-N2(F)-N4-N5(T)-N6-N7(F)-N9(F)-N11-N5(F)-N12-N13` | `P1=F, P2=(T,F), P3=F, P4=F` | Giỏ có SP hợp lệ đủ tồn kho (`Stock >= Quantity`) | Qua `N11` trừ kho, quay lại `N5(F)` thoát vòng lặp, thực thi `N12` `CommitAsync()` trả `OrderDto` (`201 Created`) | `TC-058`, `TC-065` (Pass) | Phủ `N9(F), N11, N5(F), N12` |
| **WB-17** | `N1-...-N11-N5(T)-N6-N7(F)-N9(T)-N10-N13` | Lặp 2 vòng: Vòng 1 `P4=F`, Vòng 2 `P4=T` | Giỏ có 2 món: Món 1 (`#1`, SL 1, đủ kho) & Món 2 (`rbPid`, SL 3, nhưng `Stock` giảm còn `1`) | Vòng 1 chạy qua `N11`; Vòng 2 lặp lại `N5(T)` gặp lỗi tại `N10` → **Rollback**: `Stock` của Món 1 giữ nguyên không bị trừ | `TC-071` (Pass) | Phủ chu trình lặp đa phần tử (**Đạt 100% $C_1, C_2$**) |

---

### HÀM 5: `OrderService.UpdateOrderStatusByAdminAsync(int orderId, UpdateOrderStatusDto dto)` — Máy trạng thái & Hoàn kho

#### 3.5.1. Mã nguồn C# đánh số nút lệnh ([OrderService.cs](file:///d:/KiemThuPhanMemWebsiteBanLaptop/src/LaptopStore.Api/Services/Implementations/OrderService.cs#L220-L283))

```csharp
public async Task<OrderDto> UpdateOrderStatusByAdminAsync(int orderId, UpdateOrderStatusDto dto)
{
    /* [N1] Chuẩn hóa chuỗi trạng thái mới */
    var newStatus = dto.Status.Trim();

    /* [N2 - ĐK P1] Mã trạng thái có nằm ngoài 4 giá trị chuẩn không? */
    if (!OrderStatusConstants.AllStatuses.Contains(newStatus))
    {
        /* [N3] Ném lỗi 400 trạng thái không tồn tại */
        throw new AppException($"Trạng thái '{newStatus}' không hợp lệ...", 400);
    }

    /* [N4] Mở Transaction & Truy vấn đơn hàng kèm danh sách Items */
    await using var transaction = await _orderRepository.BeginTransactionAsync();
    var order = await _orderRepository.GetByIdWithDetailsAsync(orderId);

    /* [N5 - ĐK P2] Không tìm thấy đơn hàng theo ID? */
    if (order == null)
    {
        /* [N6] Ném lỗi 404 Not Found */
        throw new AppException($"Không tìm thấy đơn hàng #{orderId}.", 404);
    }

    /* [N7 - ĐK P3] Trạng thái mới trùng với trạng thái hiện tại? */
    var currentStatus = order.Status;
    if (currentStatus == newStatus)
    {
        /* [N8] Ném lỗi 400 trùng trạng thái */
        throw new AppException($"Đơn hàng hiện đã ở trạng thái...", 400);
    }

    /* [N9 - ĐK P4] Đối chiếu quy tắc chuyển trạng thái (Switch Expression): !isValidTransition ? */
    var isValidTransition = (currentStatus, newStatus) switch
    {
        (OrderStatusConstants.Pending, OrderStatusConstants.Shipping) => true,
        (OrderStatusConstants.Pending, OrderStatusConstants.Cancelled) => true,
        (OrderStatusConstants.Shipping, OrderStatusConstants.Completed) => true,
        (OrderStatusConstants.Shipping, OrderStatusConstants.Cancelled) => true,
        _ => false
    };
    if (!isValidTransition)
    {
        /* [N10] Ném lỗi 400 vi phạm máy trạng thái (nhảy cóc hoặc đi lùi) */
        throw new AppException($"Chuyển trạng thái không hợp lệ...", 400);
    }

    /* [N11 - ĐK P5] Trạng thái mới có phải là Hủy đơn (Cancelled) không? */
    if (newStatus == OrderStatusConstants.Cancelled)
    {
        /* [N12 - ĐK Vòng lặp P6] Duyệt từng item trong order.Items để hoàn lại kho */
        foreach (var item in order.Items)
        {
            /* [N13] Cộng trả lại product.Stock += item.Quantity -> Quay lại [N12] */
            var product = await _productRepository.GetByIdAsync(item.ProductId, includeInactive: true);
            if (product != null) { product.Stock += item.Quantity; _productRepository.Update(product); }
        }
        /* [N14] Ghi nhận lý do hủy đơn */
        order.CancelReason = string.IsNullOrWhiteSpace(dto.CancelReason) ? "Quản trị viên hủy đơn hàng" : dto.CancelReason.Trim();
    }

    /* [N15] Cập nhật order.Status, SaveChanges, CommitAsync & Trả OrderDto */
    order.Status = newStatus;
    order.UpdatedAt = DateTime.UtcNow;
    await _orderRepository.SaveChangesAsync();
    await transaction.CommitAsync();
    return MapOrderToDto(order);
    /* [N16] Điểm kết thúc hàm (End) */
}
```

#### 3.5.2. Sơ đồ Đồ thị luồng điều khiển (CFG - Hàm 5)

```mermaid
flowchart TD
    N1(["N1: Start - Trim dto.Status"]) --> N2{"N2 (P1): !AllStatuses.Contains ?"}
    N2 -- "True" --> N3["N3: Throw AppException 400 (Sai tên trạng thái)"]
    N2 -- "False" --> N4["N4: BeginTransaction & GetByIdWithDetailsAsync"]
    N3 --> N16(["N16: End"])
    N4 --> N5{"N5 (P2): order == null ?"}
    N5 -- "True" --> N6["N6: Throw AppException 404"]
    N5 -- "False" --> N7{"N7 (P3): currentStatus == newStatus ?"}
    N6 --> N16
    N7 -- "True" --> N8["N8: Throw AppException 400 (Trùng trạng thái)"]
    N7 -- "False" --> N9{"N9 (P4): !isValidTransition ?"}
    N8 --> N16
    N9 -- "True" --> N10["N10: Throw AppException 400 (Sai luồng trạng thái)"]
    N9 -- "False" --> N11{"N11 (P5): newStatus == Cancelled ?"}
    N10 --> N16
    N11 -- "False (Shipping / Completed)" --> N15["N15: Gán Status, SaveChanges, CommitAsync & Return"]
    N11 -- "True (Hủy đơn)" --> N12{"N12 (P6 - Loop): Còn item trong order.Items ?"}
    N12 -- "True" --> N13["N13: Hoàn lại tồn kho Stock += item.Quantity"]
    N13 -- "Lặp lại" --> N12
    N12 -- "False" --> N14["N14: Gán order.CancelReason"]
    N14 --> N15
    N15 --> N16
```

#### 3.5.3. Tính Độ phức tạp McCabe $V(G)$ & Tập đường cơ sở
- Số đỉnh $N = 16$ (`N1` → `N16`).
- Số cung $E = 21$.
- Số nút điều kiện nhị phân $P = 6$ (`N2`, `N5`, `N7`, `N9`, `N11`, `N12`).
- **Độ phức tạp Cyclomatic:**
  $$V(G) = E - N + 2 = 21 - 16 + 2 = 7 \quad (\text{Đối chứng: } P + 1 = 6 + 1 = 7)$$

**Danh sách 7 đường cơ sở độc lập:**
1. **Path 5.1:** `N1 → N2(T) → N3 → N16` *(Truyền chuỗi trạng thái không tồn tại)*
2. **Path 5.2:** `N1 → N2(F) → N4 → N5(T) → N6 → N16` *(Mã đơn hàng không tồn tại)*
3. **Path 5.3:** `N1 → N2(F) → N4 → N5(F) → N7(T) → N8 → N16` *(Cập nhật trùng với trạng thái hiện có của đơn)*
4. **Path 5.4:** `N1 → N2(F) → N4 → N5(F) → N7(F) → N9(T) → N10 → N16` *(Nhảy cóc `Pending → Completed` hoặc lùi `Completed → Cancelled`)*
5. **Path 5.5:** `N1 → N2(F) → N4 → N5(F) → N7(F) → N9(F) → N11(F) → N15 → N16` *(Chuyển tiến hợp lệ `Pending → Shipping` hoặc `Shipping → Completed`, không đi qua khối hoàn kho)*
6. **Path 5.6:** `N1 → N2(F) → N4 → N5(F) → N7(F) → N9(F) → N11(T) → N12(T) → N13 → N12(F) → N14 → N15 → N16` *(Admin hủy đơn 1 sản phẩm → chạy 1 chu kỳ hoàn kho & Commit)*
7. **Path 5.7:** `N1 → N2(F) → N4 → N5(F) → N7(F) → N9(F) → N11(T) → N12(T) → N13 → N12(T) → N13 → N12(F) → N14 → N15 → N16` *(Admin hủy đơn nhiều sản phẩm $\ge 2$ dòng → lặp qua tất cả sản phẩm để hoàn kho đầy đủ)*

#### 3.5.4. Bảng Test Case Hộp trắng — Hàm 5 (`WB-18` → `WB-24`)

| Mã TC | Đường cơ sở (Path) | Giá trị nhánh điều kiện | Trạng thái DB & Input | Kết quả mong đợi (Hộp trắng) | Ánh xạ TC Postman | Độ phủ đóng góp |
|---|---|---|---|---|---|---|
| **WB-18** | `N1-N2(T)-N3-N16` | `P1=T` | `orderId = 1`, `dto.Status = "UnknownStatus"` | Rẽ `N2(T)`, ném `AppException(400)` tại `N3` | `TC-078` (Pass) | Phủ `N1, N2(T), N3, N16` |
| **WB-19** | `N1-N2(F)-N4-N5(T)-N6-N16` | `P1=F, P2=T` | `orderId = 99999` (không tồn tại), `dto.Status = "Shipping"` | Rẽ `N5(T)`, ném `AppException(404)` tại `N6` | Mở rộng `TC-077` | Phủ `N2(F), N4, N5(T), N6` |
| **WB-20** | `N1-N2(F)-N4-N5(F)-N7(T)-N8-N16` | `P1..P2=F, P3=T` | Đơn `#2` đang `Pending`, gửi `dto.Status = "Pending"` | Rẽ `N7(T)`, ném `AppException(400)` trùng trạng thái tại `N8` | Kịch bản hộp trắng bổ sung | Phủ `N5(F), N7(T), N8` |
| **WB-21** | `N1-N2(F)-N4-N5(F)-N7(F)-N9(T)-N10-N16` | `P1..P3=F, P4=T` | Đơn `#2` (`Pending`) chuyển thẳng sang `"Completed"`, hoặc đơn `#1` (`Completed`) chuyển sang `"Cancelled"` | `isValidTransition = false`, rẽ `N9(T)` ném `AppException(400)` tại `N10` | `TC-087` (Pass) | Phủ `N7(F), N9(T), N10` |
| **WB-22** | `N1-...-N9(F)-N11(F)-N15-N16` | `P1..P4=F, P5=F` | Đơn `createdOrderId` (`Pending`) chuyển sang `"Shipping"` (và tiếp sang `"Completed"`) | Không vào khối hoàn kho (`N11=F`), lưu trạng thái mới & `CommitAsync()` tại `N15` (`200 OK`) | `TC-076` (Pass) | Phủ `N9(F), N11(F), N15` |
| **WB-23** | `N1-...-N11(T)-N12(T)-N13-N12(F)-N14-N15-N16` | `P1..P4=F, P5=T, P6=(T,F)` | Đơn `ord88Id` (1 mặt hàng `#12`, đang `Shipping`), gửi `dto.Status = "Cancelled"` | Vào `N11(T)`, chạy `N13` hoàn kho `+1` cho SP `#12`, gán `CancelReason` tại `N14`, Commit tại `N15` (`200 OK`) | `TC-088` (Pass) | Phủ `N11(T), N12(T), N13, N12(F), N14` |
| **WB-24** | `N1-...-N12(T)-N13-N12(T)-N13-N12(F)-N14-N15-N16` | `P5=T`, lặp `P6` $\ge 2$ vòng | Đơn hàng gồm 2 dòng sản phẩm khác nhau đang `Pending`, Admin gửi `dto.Status = "Cancelled"` | Chu trình lặp `N12 → N13 → N12` chạy 2 vòng hoàn kho đủ cho cả 2 mã sản phẩm rồi Commit (`200 OK`) | Kiểm thử chu trình hoàn kho đa SP | Phủ cung lặp `N13 → N12(T)` (**Đạt 100% $C_1, C_2$**) |

---

## 4. Tổng hợp Đánh giá Độ phủ Kiểm thử Hộp trắng ($C_1$ & $C_2$)

Bảng dưới đây chứng minh tập **24 Test Cases Hộp trắng (`WB-01` → `WB-24`)** được thiết kế từ phương pháp Đường cơ sở McCabe đã bao phủ trọn vẹn toàn bộ câu lệnh và nhánh điều kiện của 5 hàm trọng tâm:

| STT | Phương thức được kiểm thử | Tổng số Đỉnh câu lệnh ($N$) | Số Đỉnh đã đi qua | Độ phủ Câu lệnh ($C_1$) | Tổng số Nhánh T/F ($2 \times P$) | Số Nhánh đã đi qua | Độ phủ Nhánh ($C_2$) |
|:---:|---|:---:|:---:|:---:|:---:|:---:|:---:|
| 1 | `AuthService.LoginAsync` | 8 | 8 | **100%** | 6 | 6 | **100%** |
| 2 | `ProductService.DeleteProductAsync` | 8 | 8 | **100%** | 4 | 4 | **100%** |
| 3 | `CartService.AddToCartAsync` | 13 | 13 | **100%** | 8 | 8 | **100%** |
| 4 | `OrderService.CreateOrderFromCartAsync` | 13 | 13 | **100%** | 8 | 8 | **100%** |
| 5 | `OrderService.UpdateOrderStatusByAdminAsync` | 16 | 16 | **100%** | 12 | 12 | **100%** |
| — | **TỔNG KẾT TOÀN BỘ 5 HÀM** | **58 / 58** | **58** | **100%** | **38 / 38** | **38** | **100%** |

---

## 5. Hướng dẫn bạn cách Demo Kiểm thử Hộp trắng trực tiếp trước mặt Thầy

Khi bảo vệ trước giảng viên, bạn có thể trình diễn Kiểm thử hộp trắng cực kỳ thuyết phục chỉ trong 2 phút theo đúng 3 bước sau:

1. **Mở song song Tài liệu CFG này và Mã nguồn C# trong IDE (Visual Studio / VS Code):**
   - Ví dụ mở file [OrderService.cs](file:///d:/KiemThuPhanMemWebsiteBanLaptop/src/LaptopStore.Api/Services/Implementations/OrderService.cs#L33-L112) tại hàm `CreateOrderFromCartAsync` (hoặc `LoginAsync` tại [AuthService.cs](file:///d:/KiemThuPhanMemWebsiteBanLaptop/src/LaptopStore.Api/Services/Implementations/AuthService.cs#L51-L76)).
2. **Đặt Breakpoint (Phím `F9`) tại các Nút quyết định hình thoi (`N2`, `N5`, `N7`, `N9`) và chạy chế độ Debug (`F5`):**
   - Chỉ vào sơ đồ CFG trong báo cáo và nói: *"Thưa thầy, hàm này có $P = 4$ nút điều kiện nên độ phức tạp McCabe là $V(G) = 4 + 1 = 5$ đường cơ sở. Em sẽ chạy thử đường **Path 4.5 (`WB-17`)** là đường phức tạp nhất có vòng lặp 2 sản phẩm và Rollback Transaction."*
3. **Bấm Send `TC-071` trên Postman:**
   - Màn hình Debug Visual Studio sẽ dừng lại đúng tại `N2` (`False`) $\rightarrow$ vào vòng lặp `N5` món thứ 1 $\rightarrow$ qua `N11` trừ kho tạm $\rightarrow$ lặp lại `N5` món thứ 2 $\rightarrow$ nhảy đúng vào nhánh `N9 = True` $\rightarrow$ `N10` ném `AppException(400)` và tự động Rollback!
   - Thầy sẽ thấy tận mắt luồng code C# bên trong chạy khớp 100% từng đỉnh, từng mũi tên với sơ đồ Đồ thị luồng điều khiển (CFG) mà bạn đã vẽ!
