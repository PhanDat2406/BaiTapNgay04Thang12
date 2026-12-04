using System;
using System.Data;
using System.Windows.Forms;
using BilliardsClub.BUS;
using BilliardsClub.DTO;

namespace BilliardsClub.GUI
{
    public partial class frmThanhToan : Form
    {
        private readonly HoaDonBUS _hoaDonBUS = new HoaDonBUS();
        private readonly BanBidaDTO _ban;
        private readonly HoaDonDTO _hoaDon;
        private readonly DataTable _dtChiTiet;
        private readonly DateTime _gioKetThuc;

        private decimal _tienGioChoi;
        private decimal _tienDichVu;
        private decimal _giamGia;

        public frmThanhToan(BanBidaDTO ban, HoaDonDTO hoaDon, DataTable dtChiTiet)
        {
            InitializeComponent();
            _ban = ban;
            _hoaDon = hoaDon;
            _dtChiTiet = dtChiTiet;
            _gioKetThuc = DateTime.Now;
        }

        private void frmThanhToan_Load(object? sender, EventArgs e)
        {
            lblTitle.Text = $"XÁC NHẬN THANH TOÁN — HÓA ĐƠN #{_hoaDon.MaHD}";
            lblSubTitle.Text = $"{_ban.TenBan}  •  Loại: {_ban.LoaiBan}  •  Giá giờ: {_ban.GiaTheoGio:N0} VNĐ/giờ";

            lblGioBatDau.Text = $"Giờ bắt đầu: {_hoaDon.GioBatDau:HH:mm:ss dd/MM/yyyy}";
            lblGioKetThuc.Text = $"Giờ kết thúc: {_gioKetThuc:HH:mm:ss dd/MM/yyyy}";

            dgvDichVu.DataSource = _dtChiTiet;
            _tienDichVu = _hoaDonBUS.TinhTongTienDichVu(_dtChiTiet);

            RecalculateTotals();
        }

        private void BillingRule_CheckedChanged(object? sender, EventArgs e)
        {
            RecalculateTotals();
        }

        private void DiscountMode_CheckedChanged(object? sender, EventArgs e)
        {
            nudGiamGia.ValueChanged -= nudGiamGia_ValueChanged;
            if (rdoGiamPhanTram.Checked)
            {
                nudGiamGia.Maximum = 100;
                nudGiamGia.Increment = 5;
                nudGiamGia.Value = Math.Min(nudGiamGia.Value, 100);
            }
            else
            {
                nudGiamGia.Maximum = 100_000_000;
                nudGiamGia.Increment = 10_000;
                nudGiamGia.Value = 0;
            }
            nudGiamGia.ValueChanged += nudGiamGia_ValueChanged;
            RecalculateTotals();
        }

        private void PresetDiscount_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is decimal pct)
            {
                rdoGiamPhanTram.Checked = true;
                nudGiamGia.Value = pct;
            }
        }

        private void nudGiamGia_ValueChanged(object? sender, EventArgs e)
        {
            RecalculateTotals();
        }

        private void RecalculateTotals()
        {
            bool useBlock15 = rdoBlock15.Checked;
            _tienGioChoi = _hoaDonBUS.TinhTienGio(
                _hoaDon.GioBatDau,
                _gioKetThuc,
                _ban.GiaTheoGio,
                useBlock15,
                out double soGioTinh,
                out double tongPhut);

            int gio = (int)(tongPhut / 60);
            int phut = (int)(tongPhut % 60);
            lblTongPhut.Text = $"Thời gian chơi thực tế: {gio} giờ {phut} phút ({tongPhut:N1} phút)";
            lblSoGioTinh.Text = useBlock15
                ? $"Quy đổi tính tiền: {soGioTinh:0.##} giờ (Block 15 phút)"
                : $"Quy đổi tính tiền: {soGioTinh:0.##} giờ (Chính xác từng phút)";

            decimal tamTinh = _tienGioChoi + _tienDichVu;
            if (rdoGiamPhanTram.Checked)
            {
                _giamGia = Math.Round(tamTinh * (nudGiamGia.Value / 100m), 0, MidpointRounding.AwayFromZero);
            }
            else
            {
                _giamGia = nudGiamGia.Value;
                if (_giamGia > tamTinh)
                {
                    _giamGia = tamTinh;
                }
            }

            decimal tongThanhToan = Math.Max(0, tamTinh - _giamGia);

            lblTienGioVal.Text = $"{_tienGioChoi:N0} đ";
            lblTienDVVal.Text = $"{_tienDichVu:N0} đ";
            lblGiamGiaVal.Text = $"- {_giamGia:N0} đ";
            lblTongThanhToanVal.Text = $"{tongThanhToan:N0} đ";
        }

        private void btnXacNhan_Click(object? sender, EventArgs e)
        {
            decimal tongThanhToan = Math.Max(0, _tienGioChoi + _tienDichVu - _giamGia);

            var confirm = MessageBox.Show(
                $"Xác nhận thanh toán hóa đơn #{_hoaDon.MaHD} ({_ban.TenBan})?\n\n" +
                $"• Tiền giờ chơi: {_tienGioChoi:N0} đ\n" +
                $"• Tiền dịch vụ: {_tienDichVu:N0} đ\n" +
                $"• Giảm giá: {_giamGia:N0} đ\n" +
                $"• TỔNG THU: {tongThanhToan:N0} đ\n\n" +
                $"Hệ thống sẽ trừ tồn kho đồ ăn/đồ uống và trả bàn về trạng thái Trống.",
                "Xác nhận giao dịch",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _hoaDonBUS.ThanhToan(_hoaDon.MaHD, _ban.MaBan, _tienGioChoi, _tienDichVu, _giamGia);
                MessageBox.Show(
                    $"Thanh toán hóa đơn #{_hoaDon.MaHD} thành công!\nTổng tiền đã thu: {tongThanhToan:N0} đ.",
                    "Thanh toán hoàn tất",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Giao dịch thanh toán thất bại và đã được hoàn tác (Rollback) an toàn:\n\n{ex.Message}",
                    "Lỗi giao dịch SqlTransaction",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
