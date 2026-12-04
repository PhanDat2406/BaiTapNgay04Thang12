using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BilliardsClub.DAL
{
    public class ThongKeDAL
    {
        private static (string FilterClause, List<SqlParameter> Parameters) BuildCommonFilter(
            DateTime tuNgay, DateTime denNgay, string? loaiBan)
        {
            var start = tuNgay.Date;
            var endExclusive = denNgay.Date.AddDays(1);

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@TuNgay", start),
                new SqlParameter("@DenNgayExclusive", endExclusive)
            };

            string clause = " WHERE hd.TrangThai = 1 AND hd.GioBatDau >= @TuNgay AND hd.GioBatDau < @DenNgayExclusive";

            if (!string.IsNullOrWhiteSpace(loaiBan) && loaiBan != "Tất cả bàn")
            {
                clause += " AND b.LoaiBan = @LoaiBan";
                parameters.Add(new SqlParameter("@LoaiBan", loaiBan));
            }

            return (clause, parameters);
        }

        /// <summary>
        /// 3.1. KPI tổng quan: Tổng doanh thu, Tổng tiền giờ chơi, Tổng tiền dịch vụ, Số lượt khách (Hóa đơn).
        /// </summary>
        public DataTable GetTongQuanKPI(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
        {
            var (filter, parameters) = BuildCommonFilter(tuNgay, denNgay, loaiBan);
            string sql = $@"
                SELECT
                    COUNT(hd.MaHD) AS SoLuotKhach,
                    ISNULL(SUM(hd.TienGioChoi), 0) AS TongTienGio,
                    ISNULL(SUM(hd.TienDichVu), 0) AS TongTienDichVu,
                    ISNULL(SUM(hd.GiamGia), 0) AS TongGiamGia,
                    ISNULL(SUM(CASE WHEN (hd.TienGioChoi + hd.TienDichVu - hd.GiamGia) > 0
                                    THEN (hd.TienGioChoi + hd.TienDichVu - hd.GiamGia) ELSE 0 END), 0) AS TongDoanhThu
                FROM HoaDon hd
                INNER JOIN BanBida b ON hd.MaBan = b.MaBan
                {filter}";

            return DBConnection.ExecuteQuery(sql, parameters.ToArray());
        }

        /// <summary>
        /// 3.1. Bảng thống kê doanh thu chi tiết theo từng ngày (Tiền giờ vs. Dịch vụ).
        /// </summary>
        public DataTable GetDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
        {
            var (filter, parameters) = BuildCommonFilter(tuNgay, denNgay, loaiBan);
            string sql = $@"
                SELECT
                    CAST(hd.GioBatDau AS DATE) AS Ngay,
                    COUNT(hd.MaHD) AS SoHoaDon,
                    ISNULL(SUM(hd.TienGioChoi), 0) AS TienGioChoi,
                    ISNULL(SUM(hd.TienDichVu), 0) AS TienDichVu,
                    ISNULL(SUM(hd.GiamGia), 0) AS GiamGia,
                    ISNULL(SUM(CASE WHEN (hd.TienGioChoi + hd.TienDichVu - hd.GiamGia) > 0
                                    THEN (hd.TienGioChoi + hd.TienDichVu - hd.GiamGia) ELSE 0 END), 0) AS TongDoanhThu
                FROM HoaDon hd
                INNER JOIN BanBida b ON hd.MaBan = b.MaBan
                {filter}
                GROUP BY CAST(hd.GioBatDau AS DATE)
                ORDER BY Ngay ASC";

            return DBConnection.ExecuteQuery(sql, parameters.ToArray());
        }

        /// <summary>
        /// 3.1 & 3.2. Tỷ trọng doanh thu theo loại bàn (Pool, Carom, Snooker) cho biểu đồ tròn.
        /// </summary>
        public DataTable GetDoanhThuTheoLoaiBan(DateTime tuNgay, DateTime denNgay)
        {
            var (filter, parameters) = BuildCommonFilter(tuNgay, denNgay, null);
            string sql = $@"
                SELECT
                    b.LoaiBan,
                    COUNT(DISTINCT b.MaBan) AS SoBanCoKhach,
                    COUNT(hd.MaHD) AS SoLuotMo,
                    ISNULL(SUM(CASE WHEN (hd.TienGioChoi + hd.TienDichVu - hd.GiamGia) > 0
                                    THEN (hd.TienGioChoi + hd.TienDichVu - hd.GiamGia) ELSE 0 END), 0) AS TongDoanhThu
                FROM HoaDon hd
                INNER JOIN BanBida b ON hd.MaBan = b.MaBan
                {filter}
                GROUP BY b.LoaiBan
                ORDER BY TongDoanhThu DESC";

            return DBConnection.ExecuteQuery(sql, parameters.ToArray());
        }

        /// <summary>
        /// 3.2. Thống kê tổng số giờ chơi và doanh thu theo từng bàn (MaBan, TenBan, LoaiBan).
        /// </summary>
        public DataTable GetHieuSuatTungBan(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
        {
            var start = tuNgay.Date;
            var endExclusive = denNgay.Date.AddDays(1);

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@TuNgay", start),
                new SqlParameter("@DenNgayExclusive", endExclusive)
            };

            string tableFilter = "";
            if (!string.IsNullOrWhiteSpace(loaiBan) && loaiBan != "Tất cả bàn")
            {
                tableFilter = " WHERE b.LoaiBan = @LoaiBan";
                parameters.Add(new SqlParameter("@LoaiBan", loaiBan));
            }

            string sql = $@"
                SELECT
                    b.MaBan,
                    b.TenBan,
                    b.LoaiBan,
                    COUNT(hd.MaHD) AS SoLuotMo,
                    CAST(ISNULL(SUM(DATEDIFF(MINUTE, hd.GioBatDau, hd.GioKetThuc)) / 60.0, 0) AS DECIMAL(10,1)) AS TongGioChoi,
                    ISNULL(SUM(hd.TienGioChoi), 0) AS DoanhThuGio,
                    ISNULL(SUM(hd.TienDichVu), 0) AS DoanhThuDichVu,
                    ISNULL(SUM(CASE WHEN (hd.TienGioChoi + hd.TienDichVu - hd.GiamGia) > 0
                                    THEN (hd.TienGioChoi + hd.TienDichVu - hd.GiamGia) ELSE 0 END), 0) AS TongCong
                FROM BanBida b
                LEFT JOIN HoaDon hd
                    ON b.MaBan = hd.MaBan
                   AND hd.TrangThai = 1
                   AND hd.GioBatDau >= @TuNgay
                   AND hd.GioBatDau < @DenNgayExclusive
                {tableFilter}
                GROUP BY b.MaBan, b.TenBan, b.LoaiBan
                ORDER BY TongCong DESC, b.MaBan ASC";

            return DBConnection.ExecuteQuery(sql, parameters.ToArray());
        }

        /// <summary>
        /// 3.2. Thống kê số lượng hóa đơn mở theo khung giờ (Sáng: 08h-12h, Chiều: 12h-18h, Tối: 18h-24h).
        /// </summary>
        public DataTable GetThongKeKhungGio(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
        {
            var (filter, parameters) = BuildCommonFilter(tuNgay, denNgay, loaiBan);
            string sql = $@"
                SELECT
                    kg.ThuTu,
                    kg.KhungGio,
                    ISNULL(tk.SoHoaDon, 0) AS SoHoaDon,
                    ISNULL(tk.DoanhThu, 0) AS DoanhThu
                FROM (
                    VALUES
                        (1, N'Sáng (08h-12h)'),
                        (2, N'Chiều (12h-18h)'),
                        (3, N'Tối (18h-24h)')
                ) AS kg(ThuTu, KhungGio)
                LEFT JOIN (
                    SELECT
                        CASE
                            WHEN DATEPART(HOUR, hd.GioBatDau) >= 8  AND DATEPART(HOUR, hd.GioBatDau) < 12 THEN N'Sáng (08h-12h)'
                            WHEN DATEPART(HOUR, hd.GioBatDau) >= 12 AND DATEPART(HOUR, hd.GioBatDau) < 18 THEN N'Chiều (12h-18h)'
                            ELSE N'Tối (18h-24h)'
                        END AS KhungGio,
                        COUNT(hd.MaHD) AS SoHoaDon,
                        SUM(CASE WHEN (hd.TienGioChoi + hd.TienDichVu - hd.GiamGia) > 0
                                 THEN (hd.TienGioChoi + hd.TienDichVu - hd.GiamGia) ELSE 0 END) AS DoanhThu
                    FROM HoaDon hd
                    INNER JOIN BanBida b ON hd.MaBan = b.MaBan
                    {filter}
                    GROUP BY
                        CASE
                            WHEN DATEPART(HOUR, hd.GioBatDau) >= 8  AND DATEPART(HOUR, hd.GioBatDau) < 12 THEN N'Sáng (08h-12h)'
                            WHEN DATEPART(HOUR, hd.GioBatDau) >= 12 AND DATEPART(HOUR, hd.GioBatDau) < 18 THEN N'Chiều (12h-18h)'
                            ELSE N'Tối (18h-24h)'
                        END
                ) AS tk ON kg.KhungGio = tk.KhungGio
                ORDER BY kg.ThuTu ASC";

            return DBConnection.ExecuteQuery(sql, parameters.ToArray());
        }

        /// <summary>
        /// 3.3. Top 5 dịch vụ bán chạy nhất (xếp theo số lượng bán và tổng doanh thu mang lại).
        /// </summary>
        public DataTable GetTop5DichVuBanChay(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
        {
            var (filter, parameters) = BuildCommonFilter(tuNgay, denNgay, loaiBan);
            string sql = $@"
                SELECT TOP 5
                    m.MaDV,
                    m.TenDV,
                    m.LoaiDV,
                    SUM(ct.SoLuong) AS TongSoLuong,
                    SUM(ct.SoLuong * ct.DonGia) AS TongDoanhThu
                FROM ChiTietHoaDon ct
                INNER JOIN HoaDon hd ON ct.MaHD = hd.MaHD
                INNER JOIN BanBida b ON hd.MaBan = b.MaBan
                INNER JOIN MenuDichVu m ON ct.MaDV = m.MaDV
                {filter}
                GROUP BY m.MaDV, m.TenDV, m.LoaiDV
                ORDER BY TongSoLuong DESC, TongDoanhThu DESC";

            return DBConnection.ExecuteQuery(sql, parameters.ToArray());
        }

        /// <summary>
        /// 3.3. Danh sách cảnh báo sắp hết hàng: Đồ ăn, Đồ uống có TonKho <= 10.
        /// </summary>
        public DataTable GetDanhSachCanhBaoTonKho(int nguong = 10)
        {
            const string sql = @"
                SELECT
                    MaDV,
                    TenDV,
                    LoaiDV,
                    DonGia,
                    TonKho,
                    @Nguong AS DinhMucToiThieu,
                    CASE
                        WHEN TonKho <= 5 THEN N'NGUY HIỂM - CẦN NHẬP GẤP'
                        ELSE N'SẮP HẾT HÀNG'
                    END AS TrangThaiCanhBao
                FROM MenuDichVu
                WHERE LoaiDV IN (N'Đồ ăn', N'Đồ uống')
                  AND TonKho <= @Nguong
                ORDER BY TonKho ASC, TenDV ASC";

            return DBConnection.ExecuteQuery(sql, new[] { new SqlParameter("@Nguong", nguong) });
        }
    }
}
