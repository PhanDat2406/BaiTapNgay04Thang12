using System;
using System.Collections.Generic;
using System.Data;
using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS
{
    public class MenuDichVuBUS
    {
        private readonly MenuDichVuDAL _dal = new MenuDichVuDAL();

        public List<MenuDichVuDTO> LayTatCaMenu() => _dal.GetAllMenu();

        public DataTable LayBangMenu(string? loaiDV = null, string? keyword = null)
            => _dal.GetAllMenuTable(loaiDV, keyword);

        public MenuDichVuDTO? LayTheoMa(int maDV) => _dal.GetById(maDV);

        public void ThemDichVu(MenuDichVuDTO item)
        {
            Validate(item);
            if (!_dal.Insert(item))
                throw new InvalidOperationException("Không thể thêm dịch vụ mới.");
        }

        public void CapNhatDichVu(MenuDichVuDTO item)
        {
            if (item.MaDV <= 0)
                throw new ArgumentException("Mã dịch vụ không hợp lệ.");

            Validate(item);
            if (!_dal.Update(item))
                throw new InvalidOperationException("Không thể cập nhật thông tin dịch vụ.");
        }

        public void NhapThemKho(int maDV, int soLuongNhap)
        {
            if (maDV <= 0)
                throw new ArgumentException("Vui lòng chọn mặt hàng cần nhập kho.");
            if (soLuongNhap <= 0)
                throw new ArgumentException("Số lượng nhập kho phải lớn hơn 0.");

            if (!_dal.NhapThemKho(maDV, soLuongNhap))
                throw new InvalidOperationException("Nhập kho thất bại.");
        }

        public void XoaDichVu(int maDV)
        {
            if (maDV <= 0)
                throw new ArgumentException("Vui lòng chọn mặt hàng cần xóa.");

            if (_dal.IsUsedInHoaDon(maDV))
                throw new InvalidOperationException("Không thể xóa dịch vụ đã phát sinh trong hóa đơn! Hãy cập nhật tồn kho về 0 thay vì xóa.");

            if (!_dal.Delete(maDV))
                throw new InvalidOperationException("Không thể xóa dịch vụ.");
        }

        private static void Validate(MenuDichVuDTO item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));
            if (string.IsNullOrWhiteSpace(item.TenDV))
                throw new ArgumentException("Tên dịch vụ không được để trống.");
            if (item.LoaiDV != "Đồ uống" && item.LoaiDV != "Đồ ăn" && item.LoaiDV != "Phụ kiện")
                throw new ArgumentException("Loại dịch vụ phải là 'Đồ uống', 'Đồ ăn' hoặc 'Phụ kiện'.");
            if (item.DonGia < 0)
                throw new ArgumentException("Đơn giá không được âm.");
            if (item.TonKho < 0)
                throw new ArgumentException("Số lượng tồn kho không được âm.");
        }
    }
}
