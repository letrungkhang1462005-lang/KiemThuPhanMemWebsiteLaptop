# PHẦN E: HƯỚNG DẪN KIỂM THỬ API TỰ ĐỘNG BẰNG POSTMAN COLLECTION RUNNER & NEWMAN CLI

Tài liệu này hướng dẫn cách import và thực thi bộ kiểm thử tự động **88 Test Cases (`TC-001` → `TC-088`)** trên **Postman Desktop / Web** và **Newman CLI**, phục vụ thu thập số liệu thực tế cho **Phần D** và **Phần F (Báo cáo đánh giá chất lượng phần mềm)**.

---

## 1. Danh mục file Postman đã xây dựng

Thư mục `postman/` tại gốc dự án bao gồm 2 file chuẩn Schema v2.1:

1. **Postman Collection**: [LaptopStore_API.postman_collection.json](file:///d:/KiemThuPhanMemWebsiteBanLaptop/postman/LaptopStore_API.postman_collection.json)
   - Tổ chức thành **5 Folder chức năng** bám sát 100% bộ 88 Test Cases ở Phần D:
     - `01. Quản lý Tài khoản & Admin User (TC-001 -> TC-022)` *(22 requests)*
     - `02. Quản lý Sản phẩm Laptop (TC-023 -> TC-042)` *(20 requests)*
     - `03. Quản lý Giỏ hàng (TC-043 -> TC-057)` *(15 requests)*
     - `04. Đặt hàng COD & Transaction Tồn kho (TC-058 -> TC-072)` *(15 requests)*
     - `05. Quản lý Đơn hàng & Máy trạng thái (TC-073 -> TC-088)` *(16 requests)*
   - Sử dụng biến chuẩn `{{base_url}}` và `{{token}}` (cùng các biến ngữ cảnh phụ trợ tự động đồng bộ vào `{{token}}` theo từng kịch bản User / Admin / Expired / No-Auth).
   - **Mỗi request đều tích hợp sẵn script `Tests` (`pm.test`)** kiểm tra đủ 4 tiêu chí:
     1. Mã trạng thái HTTP (`200`, `201`, `400`, `401`, `403`, `404`, `409`).
     2. Cấu trúc khung JSON chuẩn `{ success, message, data }` và `Content-Type: application/json`.
     3. Giá trị nghiệp vụ trả về (vai trò, không rò rỉ `passwordHash`, đối chiếu chênh lệch tồn kho trước/sau khi đặt & hủy đơn, rollback Transaction, luồng trạng thái đơn hàng).
     4. Hiệu năng phản hồi: `pm.expect(pm.response.responseTime).to.be.below(1000)` (`< 1000ms`).
   - **Thiết kế Idempotent (chạy lặp lại nhiều lần không lỗi trùng dữ liệu)**: Tự động sinh email có hậu tố `Date.now()` ở `Pre-request Script` và tự động lưu `{{token}}`, `{{created_user_id}}`, `{{created_product_id}}`, `{{created_order_id}}` sau các bước đăng nhập/tạo mới.

2. **Postman Environment**: [LaptopStore_Local.postman_environment.json](file:///d:/KiemThuPhanMemWebsiteBanLaptop/postman/LaptopStore_Local.postman_environment.json)
   - Khai báo sẵn `{{base_url}} = http://localhost:5080`, `{{token}}`, thông tin tài khoản Seed (`admin@laptopstore.vn`, `khachhang1@laptopstore.vn`, `locked@laptopstore.vn`) và một chuỗi `{{expired_token}}` được ký đúng khóa HMAC-SHA256 nhưng đã hết hạn (`exp` trong quá khứ) để kiểm thử chính xác nhánh `SecurityTokenExpiredException`.

---

## 2. Bước chuẩn bị trước khi chạy kiểm thử

Đảm bảo Backend `LaptopStore.Api` đang chạy tại `http://localhost:5080`:

```powershell
# Mở Terminal tại d:\KiemThuPhanMemWebsiteBanLaptop
dotnet run --project src/LaptopStore.Api
```

*(Kiểm tra nhanh bằng trình duyệt tại `http://localhost:5080/api/health` thấy `"success": true` là sẵn sàng).*

---

## 3. Cách 1: Chạy trực tiếp trên giao diện Postman (Collection Runner)

1. Mở phần mềm **Postman**.
2. Nhấn nút **Import** (góc trên bên trái) → Kéo thả cả 2 file trong thư mục `postman/`:
   - `LaptopStore_API.postman_collection.json`
   - `LaptopStore_Local.postman_environment.json`
3. Ở góc trên bên phải của Postman, mở ô chọn Environment và chọn **`LaptopStore - Local (.NET 8 API)`**.
4. Nhấp chuột phải vào Collection **`LaptopStore API - Bộ Kiểm Thử 88 Test Cases (.NET 8)`** → Chọn **Run collection**.
5. Thiết lập thông số trên màn hình **Runner**:
   - **Run order**: Giữ nguyên thứ tự mặc định từ Folder `01` → `05` (`TC-001` → `TC-088`).
   - **Iterations**: `1` (hoặc đặt `3 - 5` nếu muốn đo hiệu năng gửi nhiều request liên tiếp).
   - **Delay**: `0 ms` (hoặc `50 ms`).
   - Tích chọn **Persist responses for a session** để dễ xem lại JSON thực tế khi điền bảng kết quả.
6. Nhấn **Run LaptopStore API...** để xem toàn bộ kết quả Pass/Fail và thời gian phản hồi (ms) theo thời gian thực.
7. **Xuất kết quả từ Postman UI**: Nhấn nút **Export Results** (góc phải màn hình kết quả Runner) để lưu file `.json` làm minh chứng đính kèm đồ án.

---

## 4. Cách 2: Chạy tự động bằng dòng lệnh Newman CLI & Xuất báo cáo HTML

**Newman** là công cụ dòng lệnh chính thức của Postman giúp chạy Collection tự động và xuất báo cáo HTML trực quan (`newman-reporter-htmlextra`) rất chuyên nghiệp khi nộp báo cáo đánh giá chất lượng phần mềm.

### 4.1. Cài đặt Node.js LTS & Newman (nếu máy chưa cài Node.js)

1. Tải và cài đặt **Node.js LTS** từ trang chủ https://nodejs.org (hoặc chạy `winget install OpenJS.NodeJS.LTS`).
2. Mở lại PowerShell và cài đặt Newman cùng HTML Reporter:
   ```powershell
   npm install -g newman newman-reporter-htmlextra
   ```

### 4.2. Chạy toàn bộ 88 Test Cases và xuất báo cáo CLI + JSON + HTML

Tại thư mục gốc `d:\KiemThuPhanMemWebsiteBanLaptop`, chạy lệnh:

```powershell
newman run postman/LaptopStore_API.postman_collection.json `
  -e postman/LaptopStore_Local.postman_environment.json `
  -r cli,json,htmlextra `
  --reporter-json-export postman/reports/newman-summary.json `
  --reporter-htmlextra-export postman/reports/LaptopStore_Newman_Report.html `
  --reporter-htmlextra-title "Báo cáo Kiểm thử API Website Bán Laptop"
```

Sau khi chạy xong:
- Mở file `postman/reports/LaptopStore_Newman_Report.html` bằng trình duyệt để xem biểu đồ tỷ lệ Pass/Fail, tổng thời gian thực thi, thời gian phản hồi trung bình (Mean response time), danh sách từng request kèm Request Body / Response Body và chi tiết từng `pm.test` assertion.
- Dựa vào báo cáo này để điền cột **"Kết quả thực tế"** và **"Trạng thái (Pass/Fail)"** trong file [D_BangGhiNhanKetQuaKiemThu.csv](file:///d:/KiemThuPhanMemWebsiteBanLaptop/docs/D_BangGhiNhanKetQuaKiemThu.csv).

### 4.3. Chạy kiểm thử tải nhẹ / nhiều vòng lặp liên tiếp (phục vụ Đánh giá hiệu năng)

```powershell
newman run postman/LaptopStore_API.postman_collection.json `
  -e postman/LaptopStore_Local.postman_environment.json `
  -n 3 `
  -r cli
```
*(Tham số `-n 3` chạy liên tiếp 3 vòng lặp qua toàn bộ hệ thống API để đo độ ổn định và thời gian phản hồi trung bình/tối đa khi xử lý chuỗi hàng trăm request liên tục).*
