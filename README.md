# ĐỀ TÀI: XÂY DỰNG WEBSITE BÁN LAPTOP VÀ KIỂM THỬ API BẰNG POSTMAN NHẰM ĐÁNH GIÁ CHẤT LƯỢNG PHẦN MỀM

Dự án hoàn chỉnh bao gồm **Backend ASP.NET Core Web API (.NET 8)**, **Frontend ASP.NET Core MVC + Bootstrap 5 (Fetch API)**, **Cơ sở dữ liệu SQL Server (EF Core Code-First + Seed 18 Laptop)**, **Bộ 88 Test Cases**, **Postman Collection & Environment v2.1** và **Báo cáo Đánh giá Chất lượng Phần mềm**.

---

## Danh mục Hồ sơ & Mã nguồn theo cấu trúc Đề tài (A → F)

| Phần | Nội dung bàn giao | Đường dẫn trong dự án |
|:---:|---|---|
| **Phần A** | Thiết kế hệ thống (Kiến trúc, ERD 6 bảng, Đặc tả 25 API, Cấu trúc Solution) | `docs/A_ThietKeHeThong.md` |
| **Phần B** | Mã nguồn Backend `.NET 8 Web API` + Migrations + Seed 18 Laptop & Hướng dẫn cài đặt | `src/LaptopStore.Api/` & `docs/B_Backend_HuongDanCaiDat.md` |
| **Phần C** | Mã nguồn Frontend `ASP.NET Core MVC + Razor + Bootstrap 5 + Fetch JS` (12 trang) | `src/LaptopStore.Web/` & `docs/C_Frontend_HuongDanSuDung.md` |
| **Phần D** | Bộ 88 Test Cases đầy đủ 11 cột & Bảng ghi nhận kết quả thực tế (Markdown + Excel CSV) | `docs/D_BoTestCase_80Plus.md` & `docs/D_BangGhiNhanKetQuaKiemThu.csv` |
| **Phần E** | Postman Collection JSON, Environment JSON, Log thực thi & Hướng dẫn Runner / Newman | `postman/` & `docs/E_Postman_HuongDanChayVaBaoCao.md` |
| **Phần F** | Báo cáo đánh giá chất lượng phần mềm hoàn chỉnh (8 mục, biểu đồ, Bug Report, lộ trình bảo trì) | `docs/F_BaoCaoDanhGiaChatLuong.md` |
| **Phần G** | Cẩm nang Lý thuyết Kiểm thử phần mềm & Bộ câu hỏi vấn đáp bảo vệ đồ án | `docs/G_CamNangLyThuyetVaVanDapKiemThu.md` |
| **Phần H** | Thiết kế Kiểm thử Hộp trắng (Đồ thị CFG, Độ phức tạp McCabe $V(G)$, 24 TC đạt 100% $C_1/C_2$) | `docs/H_ThietKeKiemThuHopTrang_CFG_McCabe.md` |

---

## Khởi chạy nhanh toàn hệ thống

Tại thư mục gốc `d:\KiemThuPhanMemWebsiteBanLaptop`, chạy lệnh PowerShell:

```powershell
.\run-all.ps1
```

- **Giao diện Website (Frontend)**: http://localhost:5180
- **Giao diện Swagger UI (Backend API)**: http://localhost:5080/swagger
- **Tài khoản mẫu**:
  - **Admin**: `admin@laptopstore.vn` / `Admin@123`
  - **Khách hàng**: `khachhang1@laptopstore.vn` / `User@123`
  - **Tài khoản bị khóa (Test 403)**: `locked@laptopstore.vn` / `User@123`
