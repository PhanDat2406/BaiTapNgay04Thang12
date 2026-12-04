using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using BilliardsClub.DTO;

namespace BilliardsClub.DAL
{
    public class BanBidaDAL
    {
        public List<BanBidaDTO> GetAllTables()
        {
            const string sql = @"
                SELECT b.MaBan, b.TenBan, b.LoaiBan, b.GiaTheoGio, b.TrangThai,
                       hd.MaHD AS MaHDHienTai, hd.GioBatDau
                FROM BanBida b
                LEFT JOIN HoaDon hd ON b.MaBan = hd.MaBan AND hd.TrangThai = 0
                ORDER BY b.MaBan ASC";

            DataTable dt = DBConnection.ExecuteQuery(sql);
            var list = new List<BanBidaDTO>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new BanBidaDTO
                {
                    MaBan = Convert.ToInt32(row["MaBan"]),
                    TenBan = row["TenBan"].ToString() ?? string.Empty,
                    LoaiBan = row["LoaiBan"].ToString() ?? string.Empty,
                    GiaTheoGio = Convert.ToDecimal(row["GiaTheoGio"]),
                    TrangThai = row["TrangThai"].ToString() ?? "Trống",
                    MaHDHienTai = row["MaHDHienTai"] == DBNull.Value ? null : Convert.ToInt32(row["MaHDHienTai"]),
                    GioBatDau = row["GioBatDau"] == DBNull.Value ? null : Convert.ToDateTime(row["GioBatDau"])
                });
            }

            return list;
        }

        public List<BanBidaDTO> GetEmptyTables()
        {
            const string sql = @"
                SELECT MaBan, TenBan, LoaiBan, GiaTheoGio, TrangThai
                FROM BanBida
                WHERE TrangThai = N'Trống'
                ORDER BY MaBan ASC";

            DataTable dt = DBConnection.ExecuteQuery(sql);
            var list = new List<BanBidaDTO>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new BanBidaDTO
                {
                    MaBan = Convert.ToInt32(row["MaBan"]),
                    TenBan = row["TenBan"].ToString() ?? string.Empty,
                    LoaiBan = row["LoaiBan"].ToString() ?? string.Empty,
                    GiaTheoGio = Convert.ToDecimal(row["GiaTheoGio"]),
                    TrangThai = row["TrangThai"].ToString() ?? "Trống"
                });
            }

            return list;
        }

        public List<string> GetDistinctTableTypes()
        {
            const string sql = "SELECT DISTINCT LoaiBan FROM BanBida ORDER BY LoaiBan";
            DataTable dt = DBConnection.ExecuteQuery(sql);
            var list = new List<string>();
            foreach (DataRow row in dt.Rows)
            {
                string? type = row["LoaiBan"]?.ToString();
                if (!string.IsNullOrWhiteSpace(type))
                {
                    list.Add(type);
                }
            }
            return list;
        }

        public bool UpdateTrangThai(int maBan, string trangThaiMoi)
        {
            const string sql = "UPDATE BanBida SET TrangThai = @TrangThai WHERE MaBan = @MaBan";
            var parameters = new[]
            {
                new SqlParameter("@TrangThai", trangThaiMoi),
                new SqlParameter("@MaBan", maBan)
            };
            return DBConnection.ExecuteNonQuery(sql, parameters) > 0;
        }
    }
}
