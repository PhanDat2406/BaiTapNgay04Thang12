using System;
using System.Data;
using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDonDAL _hoaDonDAL = new HoaDonDAL();
        private readonly MenuDichVuDAL _menuDAL = new MenuDichVuDAL();

        public HoaDonDTO? LayHoaDonDangMoTheoBan(int maBan) => _hoaDonDAL.GetOpenHoaDonByBan(maBan);

        public DataTable LayBangChiTietHoaDon(int maHD) => _hoaDonDAL.GetChiTietHoaDonTable(maHD);

        public int MoBan(int maBan)
        {
            if (maBan <= 0)
                throw new ArgumentException("Vui lòng chọn bàn hợp lệ để mở.");

            return _hoaDonDAL.MoBan(maBan);
        }

        public void ChuyenBan(int maBanCu, int maBanMoi)
        {
            if (maBanCu <= 0 || maBanMoi <= 0)
                throw new ArgumentException("Vui lòng chọn bàn nguồn và bàn đích hợp lệ.");
            if (maBanCu == maBanMoi)
                throw new ArgumentException("Bàn đích phải khác bàn hiện tại.");

            _hoaDonDAL.ChuyenBan(maBanCu, maBanMoi);
        }

        public void ThemMonVaoHoaDon(int maHD, int maDV, int soLuong)
        {
            if (maHD <= 0)
                throw new ArgumentException("Hóa đơn không hợp lệ.");
            if (soLuong <= 0)
                throw new ArgumentException("Số lượng gọi phải lớn hơn 0.");

            MenuDichVuDTO? menu = _menuDAL.GetById(maDV);
            if (menu == null)
                throw new InvalidOperationException("Không tìm thấy dịch vụ trong thực đơn.");

            // Kiểm tra tồn kho đối với nhóm "Đồ ăn" và "Đồ uống"
            if (menu.CoTruTonKho)
            {
                int daGoi = _hoaDonDAL.GetSoLuongDaGoiTrongHoaDon(maHD, maDV);
                if (daGoi + soLuong > menu.TonKho)
                {
                    throw new InvalidOperationException(
                        $"Không đủ tồn kho cho '{menu.TenDV}'!\n" +
                        $"• Tồn kho hiện tại: {menu.TonKho}\n" +
                        $"• Đã gọi trong bàn: {daGoi}\n" +
                        $"• Chỉ có thể gọi thêm tối đa: {Math.Max(0, menu.TonKho - daGoi)}");
                }
            }

            _hoaDonDAL.ThemHoacCongDonMon(maHD, maDV, soLuong, menu.DonGia);
        }

        public void CapNhatSoLuongMon(int maHD, int maDV, int soLuongMoi)
        {
            if (maHD <= 0 || maDV <= 0)
                throw new ArgumentException("Dữ liệu hóa đơn hoặc dịch vụ không hợp lệ.");

            if (soLuongMoi <= 0)
            {
                _hoaDonDAL.XoaMonKhoiHoaDon(maHD, maDV);
                return;
            }

            MenuDichVuDTO? menu = _menuDAL.GetById(maDV);
            if (menu != null && menu.CoTruTonKho && soLuongMoi > menu.TonKho)
            {
                throw new InvalidOperationException(
                    $"Số lượng yêu cầu ({soLuongMoi}) vượt quá tồn kho hiện tại ({menu.TonKho}) của '{menu.TenDV}'!");
            }

            _hoaDonDAL.CapNhatSoLuongMon(maHD, maDV, soLuongMoi);
        }

        public void XoaMonKhoiHoaDon(int maHD, int maDV)
        {
            if (maHD <= 0 || maDV <= 0)
                throw new ArgumentException("Vui lòng chọn món cần xóa.");

            _hoaDonDAL.XoaMonKhoiHoaDon(maHD, maDV);
        }

        /// <summary>
        /// Tính tiền giờ chơi:
        /// - Block 15 phút: chơi dưới 15 phút tính tối thiểu 15 phút (0.25 giờ), làm tròn lên mỗi block 15 phút.
        /// - Chính xác theo từng phút: SoGio = TongPhut / 60.0 (tối thiểu 1 phút).
        /// </summary>
        public decimal TinhTienGio(
            DateTime gioBatDau,
            DateTime gioKetThuc,
            decimal giaTheoGio,
            bool lamTronBlock15Phut,
            out double soGioTinh,
            out double tongPhut)
        {
            tongPhut = Math.Max(0, (gioKetThuc - gioBatDau).TotalMinutes);

            if (lamTronBlock15Phut)
            {
                double blocks = Math.Max(1.0, Math.Ceiling(tongPhut / 15.0));
                soGioTinh = blocks * 0.25;
            }
            else
            {
                double phutThucTe = Math.Max(1.0, Math.Ceiling(tongPhut));
                soGioTinh = phutThucTe / 60.0;
            }

            return Math.Round((decimal)soGioTinh * giaTheoGio, 0, MidpointRounding.AwayFromZero);
        }

        public decimal TinhTongTienDichVu(DataTable dtChiTiet)
        {
            decimal tong = 0;
            foreach (DataRow row in dtChiTiet.Rows)
            {
                if (row["ThanhTien"] != DBNull.Value)
                {
                    tong += Convert.ToDecimal(row["ThanhTien"]);
                }
            }
            return tong;
        }

        public void ThanhToan(int maHD, int maBan, decimal tienGioChoi, decimal tienDichVu, decimal giamGia)
        {
            if (maHD <= 0 || maBan <= 0)
                throw new ArgumentException("Thông tin hóa đơn hoặc bàn không hợp lệ.");
            if (tienGioChoi < 0 || tienDichVu < 0 || giamGia < 0)
                throw new ArgumentException("Các khoản tiền và giảm giá không được âm.");
            if (giamGia > tienGioChoi + tienDichVu)
                throw new ArgumentException("Số tiền giảm giá không được vượt quá tổng hóa đơn!");

            _hoaDonDAL.ThanhToanHoaDon(maHD, maBan, tienGioChoi, tienDichVu, giamGia);
        }
    }
}
