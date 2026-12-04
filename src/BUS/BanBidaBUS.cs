using System;
using System.Collections.Generic;
using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS
{
    public class BanBidaBUS
    {
        private readonly BanBidaDAL _dal = new BanBidaDAL();

        public bool KiemTraKetNoi(out string message) => DBConnection.TestConnection(out message);

        public List<BanBidaDTO> LayTatCaBan() => _dal.GetAllTables();

        public List<BanBidaDTO> LayDanhSachBanTrong() => _dal.GetEmptyTables();

        public List<string> LayDanhSachLoaiBan() => _dal.GetDistinctTableTypes();

        public void ChuyenTrangThaiBaoTri(BanBidaDTO ban)
        {
            if (ban == null)
                throw new ArgumentNullException(nameof(ban));

            if (ban.TrangThai == "Đang chơi")
                throw new InvalidOperationException("Không thể chuyển bàn đang có khách sang trạng thái Bảo trì!");

            string trangThaiMoi = ban.TrangThai == "Bảo trì" ? "Trống" : "Bảo trì";
            _dal.UpdateTrangThai(ban.MaBan, trangThaiMoi);
        }
    }
}
