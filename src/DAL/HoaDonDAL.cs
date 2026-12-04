using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using BilliardsClub.DTO;

namespace BilliardsClub.DAL
{
    public class HoaDonDAL
    {
        public HoaDonDTO? GetOpenHoaDonByBan(int maBan)
        {
            const string sql = @"
                SELECT hd.MaHD, hd.MaBan, b.TenBan, b.LoaiBan, b.GiaTheoGio,
                       hd.GioBatDau, hd.GioKetThuc, hd.TienGioChoi, hd.TienDichVu, hd.GiamGia, hd.TrangThai
                FROM HoaDon hd
                INNER JOIN BanBida b ON hd.MaBan = b.MaBan
                WHERE hd.MaBan = @MaBan AND hd.TrangThai = 0";

            DataTable dt = DBConnection.ExecuteQuery(sql, new[] { new SqlParameter("@MaBan", maBan) });
            if (dt.Rows.Count == 0) return null;

            DataRow row = dt.Rows[0];
            return new HoaDonDTO
            {
                MaHD = Convert.ToInt32(row["MaHD"]),
                MaBan = Convert.ToInt32(row["MaBan"]),
                TenBan = row["TenBan"].ToString() ?? string.Empty,
                LoaiBan = row["LoaiBan"].ToString() ?? string.Empty,
                GiaTheoGio = Convert.ToDecimal(row["GiaTheoGio"]),
                GioBatDau = Convert.ToDateTime(row["GioBatDau"]),
                GioKetThuc = row["GioKetThuc"] == DBNull.Value ? null : Convert.ToDateTime(row["GioKetThuc"]),
                TienGioChoi = Convert.ToDecimal(row["TienGioChoi"]),
                TienDichVu = Convert.ToDecimal(row["TienDichVu"]),
                GiamGia = Convert.ToDecimal(row["GiamGia"]),
                TrangThai = Convert.ToBoolean(row["TrangThai"])
            };
        }

        /// <summary>
        /// Dùng SqlDataAdapter + DataTable (Disconnected Model) để nạp chi tiết dịch vụ của hóa đơn.
        /// </summary>
        public DataTable GetChiTietHoaDonTable(int maHD)
        {
            const string sql = @"
                SELECT ct.MaHD,
                       ct.MaDV,
                       m.TenDV,
                       m.LoaiDV,
                       ct.SoLuong,
                       ct.DonGia,
                       CAST(ct.SoLuong * ct.DonGia AS DECIMAL(18,2)) AS ThanhTien
                FROM ChiTietHoaDon ct
                INNER JOIN MenuDichVu m ON ct.MaDV = m.MaDV
                WHERE ct.MaHD = @MaHD
                ORDER BY m.LoaiDV, m.TenDV";

            using var conn = DBConnection.GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaHD", maHD);

            using var adapter = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public int GetSoLuongDaGoiTrongHoaDon(int maHD, int maDV)
        {
            const string sql = "SELECT ISNULL(SoLuong, 0) FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV";
            object? result = DBConnection.ExecuteScalar(sql, new[]
            {
                new SqlParameter("@MaHD", maHD),
                new SqlParameter("@MaDV", maDV)
            });
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }

        /// <summary>
        /// Mở bàn: Tạo HoaDon (TrangThai = 0) và cập nhật BanBida.TrangThai = N'Đang chơi' trong SqlTransaction.
        /// </summary>
        public int MoBan(int maBan)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                using (var cmdCheck = new SqlCommand("SELECT TrangThai FROM BanBida WHERE MaBan = @MaBan", conn, tran))
                {
                    cmdCheck.Parameters.AddWithValue("@MaBan", maBan);
                    string? status = cmdCheck.ExecuteScalar()?.ToString();
                    if (status != "Trống")
                    {
                        throw new InvalidOperationException($"Bàn hiện không ở trạng thái Trống (đang là: {status}).");
                    }
                }

                int maHD;
                const string sqlInsert = @"
                    INSERT INTO HoaDon (MaBan, GioBatDau, TrangThai)
                    VALUES (@MaBan, GETDATE(), 0);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (var cmdInsert = new SqlCommand(sqlInsert, conn, tran))
                {
                    cmdInsert.Parameters.AddWithValue("@MaBan", maBan);
                    maHD = Convert.ToInt32(cmdInsert.ExecuteScalar());
                }

                using (var cmdUpdate = new SqlCommand("UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBan", conn, tran))
                {
                    cmdUpdate.Parameters.AddWithValue("@MaBan", maBan);
                    cmdUpdate.ExecuteNonQuery();
                }

                tran.Commit();
                return maHD;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Chuyển bàn (Nâng cao): Đổi MaBan trong HoaDon đang mở và đảo trạng thái 2 bàn trong SqlTransaction.
        /// </summary>
        public void ChuyenBan(int maBanCu, int maBanMoi)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                using (var cmdCheckNew = new SqlCommand("SELECT TrangThai FROM BanBida WHERE MaBan = @MaBanMoi", conn, tran))
                {
                    cmdCheckNew.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                    string? statusNew = cmdCheckNew.ExecuteScalar()?.ToString();
                    if (statusNew != "Trống")
                    {
                        throw new InvalidOperationException("Bàn đích không còn ở trạng thái Trống!");
                    }
                }

                int rowsHoaDon;
                using (var cmdMove = new SqlCommand(
                    "UPDATE HoaDon SET MaBan = @MaBanMoi WHERE MaBan = @MaBanCu AND TrangThai = 0", conn, tran))
                {
                    cmdMove.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                    cmdMove.Parameters.AddWithValue("@MaBanCu", maBanCu);
                    rowsHoaDon = cmdMove.ExecuteNonQuery();
                }

                if (rowsHoaDon == 0)
                {
                    throw new InvalidOperationException("Không tìm thấy hóa đơn đang mở tại bàn nguồn!");
                }

                using (var cmdOld = new SqlCommand("UPDATE BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBanCu", conn, tran))
                {
                    cmdOld.Parameters.AddWithValue("@MaBanCu", maBanCu);
                    cmdOld.ExecuteNonQuery();
                }

                using (var cmdNew = new SqlCommand("UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBanMoi", conn, tran))
                {
                    cmdNew.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                    cmdNew.ExecuteNonQuery();
                }

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public void ThemHoacCongDonMon(int maHD, int maDV, int soLuong, decimal donGia)
        {
            const string sql = @"
                IF EXISTS (SELECT 1 FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV)
                    UPDATE ChiTietHoaDon
                    SET SoLuong = SoLuong + @SoLuong
                    WHERE MaHD = @MaHD AND MaDV = @MaDV
                ELSE
                    INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia)
                    VALUES (@MaHD, @MaDV, @SoLuong, @DonGia)";

            DBConnection.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@MaHD", maHD),
                new SqlParameter("@MaDV", maDV),
                new SqlParameter("@SoLuong", soLuong),
                new SqlParameter("@DonGia", donGia)
            });
        }

        public void CapNhatSoLuongMon(int maHD, int maDV, int soLuongMoi)
        {
            if (soLuongMoi <= 0)
            {
                XoaMonKhoiHoaDon(maHD, maDV);
                return;
            }

            const string sql = "UPDATE ChiTietHoaDon SET SoLuong = @SoLuong WHERE MaHD = @MaHD AND MaDV = @MaDV";
            DBConnection.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@SoLuong", soLuongMoi),
                new SqlParameter("@MaHD", maHD),
                new SqlParameter("@MaDV", maDV)
            });
        }

        public void XoaMonKhoiHoaDon(int maHD, int maDV)
        {
            const string sql = "DELETE FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV";
            DBConnection.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@MaHD", maHD),
                new SqlParameter("@MaDV", maDV)
            });
        }

        /// <summary>
        /// Thanh toán hóa đơn đảm bảo toàn vẹn dữ liệu bằng SqlTransaction:
        /// 1. Cập nhật HoaDon (GioKetThuc = GETDATE(), TienGioChoi, TienDichVu, GiamGia, TrangThai = 1).
        /// 2. Duyệt ChiTietHoaDon trừ TonKho trong MenuDichVu (BỎ QUA nếu LoaiDV = N'Phụ kiện').
        /// 3. Cập nhật BanBida.TrangThai = N'Trống'.
        /// 4. Commit nếu thành công; Rollback nếu phát sinh lỗi.
        /// </summary>
        public void ThanhToanHoaDon(int maHD, int maBan, decimal tienGioChoi, decimal tienDichVu, decimal giamGia)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                // Bước 1: Cập nhật hóa đơn
                const string sqlUpdateHD = @"
                    UPDATE HoaDon
                    SET GioKetThuc  = GETDATE(),
                        TienGioChoi = @TienGioChoi,
                        TienDichVu  = @TienDichVu,
                        GiamGia     = @GiamGia,
                        TrangThai   = 1
                    WHERE MaHD = @MaHD AND TrangThai = 0";

                using (var cmdHD = new SqlCommand(sqlUpdateHD, conn, transaction))
                {
                    cmdHD.Parameters.AddWithValue("@TienGioChoi", tienGioChoi);
                    cmdHD.Parameters.AddWithValue("@TienDichVu", tienDichVu);
                    cmdHD.Parameters.AddWithValue("@GiamGia", giamGia);
                    cmdHD.Parameters.AddWithValue("@MaHD", maHD);

                    int affected = cmdHD.ExecuteNonQuery();
                    if (affected == 0)
                    {
                        throw new InvalidOperationException("Hóa đơn không tồn tại hoặc đã được thanh toán trước đó.");
                    }
                }

                // Bước 2: Đọc danh sách chi tiết hóa đơn để trừ tồn kho
                var itemsToDeduct = new List<(int MaDV, string TenDV, string LoaiDV, int SoLuong)>();
                const string sqlSelectCT = @"
                    SELECT ct.MaDV, m.TenDV, m.LoaiDV, ct.SoLuong
                    FROM ChiTietHoaDon ct
                    INNER JOIN MenuDichVu m ON ct.MaDV = m.MaDV
                    WHERE ct.MaHD = @MaHD";

                using (var cmdSelect = new SqlCommand(sqlSelectCT, conn, transaction))
                {
                    cmdSelect.Parameters.AddWithValue("@MaHD", maHD);
                    using var reader = cmdSelect.ExecuteReader();
                    while (reader.Read())
                    {
                        itemsToDeduct.Add((
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetString(2),
                            reader.GetInt32(3)
                        ));
                    }
                }

                const string sqlDeductStock = @"
                    UPDATE MenuDichVu
                    SET TonKho = TonKho - @SoLuong
                    WHERE MaDV = @MaDV AND TonKho >= @SoLuong";

                foreach (var item in itemsToDeduct)
                {
                    // Bỏ qua bước trừ kho nếu là Phụ kiện (thuê gậy, phấn bida...)
                    if (string.Equals(item.LoaiDV, "Phụ kiện", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    using var cmdDeduct = new SqlCommand(sqlDeductStock, conn, transaction);
                    cmdDeduct.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                    cmdDeduct.Parameters.AddWithValue("@MaDV", item.MaDV);

                    int rows = cmdDeduct.ExecuteNonQuery();
                    if (rows == 0)
                    {
                        throw new InvalidOperationException(
                            $"Không đủ tồn kho cho mặt hàng '{item.TenDV}' (cần trừ {item.SoLuong}). Giao dịch đã được hoàn tác!");
                    }
                }

                // Bước 3: Cập nhật trạng thái bàn về 'Trống'
                const string sqlUpdateBan = "UPDATE BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBan";
                using (var cmdBan = new SqlCommand(sqlUpdateBan, conn, transaction))
                {
                    cmdBan.Parameters.AddWithValue("@MaBan", maBan);
                    cmdBan.ExecuteNonQuery();
                }

                // Bước 4: Commit transaction
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
