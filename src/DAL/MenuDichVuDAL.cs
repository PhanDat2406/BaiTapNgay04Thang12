using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using BilliardsClub.DTO;

namespace BilliardsClub.DAL
{
    public class MenuDichVuDAL
    {
        public List<MenuDichVuDTO> GetAllMenu()
        {
            const string sql = @"
                SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho
                FROM MenuDichVu
                ORDER BY LoaiDV, TenDV";

            DataTable dt = DBConnection.ExecuteQuery(sql);
            var list = new List<MenuDichVuDTO>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapRow(row));
            }
            return list;
        }

        public DataTable GetAllMenuTable(string? loaiDV = null, string? keyword = null)
        {
            string sql = @"
                SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho
                FROM MenuDichVu
                WHERE 1 = 1";

            var parameters = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(loaiDV) && loaiDV != "Tất cả")
            {
                sql += " AND LoaiDV = @LoaiDV";
                parameters.Add(new SqlParameter("@LoaiDV", loaiDV));
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                sql += " AND TenDV LIKE @Keyword";
                parameters.Add(new SqlParameter("@Keyword", $"%{keyword.Trim()}%"));
            }

            sql += " ORDER BY MaDV ASC";
            return DBConnection.ExecuteQuery(sql, parameters.ToArray());
        }

        public MenuDichVuDTO? GetById(int maDV)
        {
            const string sql = "SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho FROM MenuDichVu WHERE MaDV = @MaDV";
            DataTable dt = DBConnection.ExecuteQuery(sql, new[] { new SqlParameter("@MaDV", maDV) });
            if (dt.Rows.Count == 0) return null;
            return MapRow(dt.Rows[0]);
        }

        public bool Insert(MenuDichVuDTO item)
        {
            const string sql = @"
                INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho)
                VALUES (@TenDV, @LoaiDV, @DonGia, @TonKho)";

            var parameters = new[]
            {
                new SqlParameter("@TenDV", item.TenDV),
                new SqlParameter("@LoaiDV", item.LoaiDV),
                new SqlParameter("@DonGia", item.DonGia),
                new SqlParameter("@TonKho", item.TonKho)
            };
            return DBConnection.ExecuteNonQuery(sql, parameters) > 0;
        }

        public bool Update(MenuDichVuDTO item)
        {
            const string sql = @"
                UPDATE MenuDichVu
                SET TenDV = @TenDV, LoaiDV = @LoaiDV, DonGia = @DonGia, TonKho = @TonKho
                WHERE MaDV = @MaDV";

            var parameters = new[]
            {
                new SqlParameter("@TenDV", item.TenDV),
                new SqlParameter("@LoaiDV", item.LoaiDV),
                new SqlParameter("@DonGia", item.DonGia),
                new SqlParameter("@TonKho", item.TonKho),
                new SqlParameter("@MaDV", item.MaDV)
            };
            return DBConnection.ExecuteNonQuery(sql, parameters) > 0;
        }

        public bool NhapThemKho(int maDV, int soLuongNhap)
        {
            const string sql = "UPDATE MenuDichVu SET TonKho = TonKho + @SoLuongNhap WHERE MaDV = @MaDV";
            var parameters = new[]
            {
                new SqlParameter("@SoLuongNhap", soLuongNhap),
                new SqlParameter("@MaDV", maDV)
            };
            return DBConnection.ExecuteNonQuery(sql, parameters) > 0;
        }

        public bool Delete(int maDV)
        {
            const string sql = "DELETE FROM MenuDichVu WHERE MaDV = @MaDV";
            return DBConnection.ExecuteNonQuery(sql, new[] { new SqlParameter("@MaDV", maDV) }) > 0;
        }

        public bool IsUsedInHoaDon(int maDV)
        {
            const string sql = "SELECT COUNT(1) FROM ChiTietHoaDon WHERE MaDV = @MaDV";
            object? result = DBConnection.ExecuteScalar(sql, new[] { new SqlParameter("@MaDV", maDV) });
            return Convert.ToInt32(result) > 0;
        }

        private static MenuDichVuDTO MapRow(DataRow row)
        {
            return new MenuDichVuDTO
            {
                MaDV = Convert.ToInt32(row["MaDV"]),
                TenDV = row["TenDV"].ToString() ?? string.Empty,
                LoaiDV = row["LoaiDV"].ToString() ?? "Đồ uống",
                DonGia = Convert.ToDecimal(row["DonGia"]),
                TonKho = Convert.ToInt32(row["TonKho"])
            };
        }
    }
}
