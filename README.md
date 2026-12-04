# BÀI 6.8: HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ (BILLIARDS CLUB MANAGEMENT SYSTEM)

## 1. Thông tin sinh viên
- **Họ và tên:** Phan Công Thành Đạt
- **Mã số sinh viên (MSSV):** 24810310223
- **Lớp:** D19CNPM3
- **Môn học:** Lập trình .NET (Windows Forms)


---

## 2. Báo cáo tổng kết hệ thống

Hệ thống **Billiards Club Management System** được xây dựng trên nền tảng **C# WinForms (.NET 8 Windows)** và **SQL Server (`BilliardsDB`)** theo chuẩn kiến trúc phân tầng **3-Tier (`DTO` – `DAL` – `BUS` – `GUI`)**.

### Các kỹ thuật và chức năng trọng tâm đã hoàn thành:
1. **Sơ đồ Bàn Bida Trực Quan & Mở bàn / Chuyển bàn (`frmMain`)**:
   - Sinh Control động từ bảng `BanBida` đưa vào `FlowLayoutPanel` với bộ lọc theo loại bàn (*Pool (Lỗ)*, *Carom (Phăng)*, *Snooker*).
   - Màu sắc trực quan theo trạng thái: **Trống (`#28A745`)**, **Đang chơi (`#DC3545`)**, **Bảo trì (`#6C757D`)** (vô hiệu hóa thao tác mở bàn).
   - Bộ đếm thời gian chơi thực tế theo từng giây bằng `System.Windows.Forms.Timer` hiển thị ngay trên từng thẻ bàn và khung chi tiết.
   - Hỗ trợ **Mở bàn**, **Bảo trì / Mở lại bàn**, và chức năng nâng cao **Chuyển bàn** (đổi `MaBan` trong `HoaDon` và đảo trạng thái 2 bàn trong `SqlTransaction`).
2. **Gọi Đồ Uống / Đồ Ăn / Thuê Phụ Kiện — Disconnected Model (`frmMain` & `frmQuanLyMenu`)**:
   - Nạp chi tiết hóa đơn bằng **`SqlDataAdapter` + `DataTable`** lên `DataGridView` (`AutoGenerateColumns = false`).
   - Tự động cộng dồn `SoLuong` khi gọi trùng món; kiểm tra tồn kho chặt chẽ với nhóm **"Đồ ăn"** và **"Đồ uống"** (cảnh báo khi vượt `TonKho`).
   - Hỗ trợ tăng/giảm số lượng và xóa món khi khách hủy gọi (chưa thanh toán), cùng form **Quản lý Menu & Nhập kho (`frmQuanLyMenu`)**.
3. **Tính Tiền & Thanh Toán Toàn Vẹn bằng `SqlTransaction` (`frmThanhToan` & `HoaDonDAL`)**:
   - Cấu hình linh hoạt quy tắc tính giờ: **Làm tròn theo block 15 phút** (tối thiểu 0.25 giờ) hoặc **Tính chính xác theo từng phút**.
   - Hỗ trợ khuyến mãi giờ vàng / khách VIP theo `%` hoặc trực tiếp bằng `VNĐ`.
   - Giao dịch `SqlTransaction` tại `HoaDonDAL.ThanhToanHoaDon`:
     1. Cập nhật `GioKetThuc = GETDATE()`, `TienGioChoi`, `TienDichVu`, `GiamGia`, `TrangThai = 1` cho `HoaDon`.
     2. Duyệt `ChiTietHoaDon` trừ `TonKho` trong `MenuDichVu` — **bỏ qua trừ kho nếu `LoaiDV = N'Phụ kiện'`**.
     3. Cập nhật `BanBida.TrangThai = N'Trống'`.
     4. `Commit()` khi mọi bước thành công; `Rollback()` và thông báo lỗi an toàn nếu có ngoại lệ.
4. **Phân hệ Báo cáo & Thống kê Kinh doanh Thực tế (`frmStatistics`)**:
   - **Cơ cấu Doanh thu**: 4 thẻ KPI tổng quan (*Tổng doanh thu*, *Doanh thu tiền giờ*, *Doanh thu dịch vụ*, *Tổng lượt khách*), biểu đồ cột chồng theo ngày (`System.Windows.Forms.DataVisualization.Charting.Chart`), biểu đồ tròn tỷ trọng theo loại bàn, bảng doanh thu từng ngày.
   - **Hiệu suất Khai thác Bàn & Khung Giờ Vàng**: Bảng tổng số giờ chơi và doanh thu từng bàn (`dgvHieuSuatBan`) và biểu đồ cột mật độ lượt khách theo 3 khung giờ (*Sáng 08h–12h*, *Chiều 12h–18h*, *Tối 18h–24h*).
   - **Top 5 Dịch Vụ Bán Chạy & Cảnh Báo Tồn Kho**: Biểu đồ cột ngang Top 5 món bán chạy nhất; bảng lọc mặt hàng *Đồ ăn/Đồ uống* có `TonKho <= 10` tô màu đỏ cảnh báo nổi bật bằng sự kiện `CellFormatting` kèm nút **Xuất báo cáo nhập hàng (CSV)** chuẩn UTF-8 BOM.

---

## 3. Cấu trúc thư mục Solution 3-Tier

```text
D19CNPM3_24810310223_PhanCongThanhDat_BilliardsClub/
├── .gitignore
├── README.md
├── Database/
│   └── ScriptDB.sql                      # Script tạo CSDL BilliardsDB, ràng buộc & dữ liệu mẫu
├── docs/                                 # 5 ảnh chụp màn hình chức năng thực tế
│   ├── 01_so_do_ban.png
│   ├── 02_goi_dich_vu.png
│   ├── 03_thanh_toan.png
│   ├── 04_bao_cao_doanh_thu.png
│   └── 05_canh_bao_ton_kho.png
└── src/
    ├── BilliardsClub.sln
    ├── DTO/                              # BanBidaDTO, MenuDichVuDTO, HoaDonDTO, ChiTietHoaDonDTO
    ├── DAL/                              # DBConnection, BanBidaDAL, MenuDichVuDAL, HoaDonDAL, ThongKeDAL
    ├── BUS/                              # BanBidaBUS, MenuDichVuBUS, HoaDonBUS, ThongKeBUS
    └── GUI/                              # frmMain, frmThanhToan, frmStatistics, frmQuanLyMenu
```

---

## 4. Hướng dẫn cài đặt và chạy chương trình

### Bước 1: Khởi tạo Cơ sở dữ liệu (`BilliardsDB`)
1. Mở **SQL Server Management Studio (SSMS)** (hoặc dùng `sqlcmd`), kết nối tới SQL Server LocalDB `(localdb)\mssqllocaldb` hoặc SQL Server instance của máy bạn.
2. Mở và chạy toàn bộ file [`Database/ScriptDB.sql`](Database/ScriptDB.sql) để tạo CSDL `BilliardsDB`, 4 bảng dữ liệu (`BanBida`, `MenuDichVu`, `HoaDon`, `ChiTietHoaDon`) cùng dữ liệu mẫu.

### Bước 2: Cấu hình chuỗi kết nối (nếu dùng SQL Server khác LocalDB)
Mở file [`src/GUI/App.config`](src/GUI/App.config) và cập nhật `Server=...` cho phù hợp với máy của bạn:
```xml
<add name="BilliardsDBConn"
     connectionString="Server=(localdb)\mssqllocaldb;Database=BilliardsDB;Integrated Security=True;TrustServerCertificate=True;"
     providerName="System.Data.SqlClient" />
```

### Bước 3: Biên dịch và chạy ứng dụng
- **Cách 1 (Visual Studio 2022):** Mở [`src/BilliardsClub.sln`](src/BilliardsClub.sln), đặt project `GUI` làm *Startup Project* và nhấn **F5**.
- **Cách 2 (.NET CLI):**
  ```powershell
  cd src
  dotnet run --project GUI\GUI.csproj
  ```

---

## 5. Ảnh chụp màn hình các chức năng chính

### 5.1. Sơ đồ bàn bida trực quan (Trống / Đang chơi / Bảo trì / Đếm giờ thực)
![Sơ đồ bàn bida trực quan](docs/01_so_do_ban.png)

### 5.2. Giao diện gọi đồ uống, đồ ăn, phụ kiện & DataGridView (Disconnected Model)
![Giao diện gọi dịch vụ](docs/02_goi_dich_vu.png)

### 5.3. Xác nhận thanh toán, quy tắc tính giờ tự động & giao dịch `SqlTransaction`
![Xác nhận thanh toán](docs/03_thanh_toan.png)

### 5.4. Báo cáo cơ cấu doanh thu (Tiền giờ vs. Dịch vụ) & Hiệu suất khai thác bàn
![Báo cáo doanh thu và hiệu suất bàn](docs/04_bao_cao_doanh_thu.png)

### 5.5. Top 5 dịch vụ bán chạy, Khung giờ vàng & Cảnh báo tồn kho (`TonKho <= 10`)
![Thống kê dịch vụ bán chạy và cảnh báo tồn kho](docs/05_canh_bao_ton_kho.png)
