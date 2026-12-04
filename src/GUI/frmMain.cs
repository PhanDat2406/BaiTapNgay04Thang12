using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BilliardsClub.BUS;
using BilliardsClub.DTO;

namespace BilliardsClub.GUI
{
    public partial class frmMain : Form
    {
        private static readonly Color ColorTrong = ColorTranslator.FromHtml("#28A745");
        private static readonly Color ColorDangChoi = ColorTranslator.FromHtml("#DC3545");
        private static readonly Color ColorBaoTri = ColorTranslator.FromHtml("#6C757D");
        private static readonly Color ColorSelectedBorder = ColorTranslator.FromHtml("#FFC107");

        private readonly BanBidaBUS _banBUS = new BanBidaBUS();
        private readonly MenuDichVuBUS _menuBUS = new MenuDichVuBUS();
        private readonly HoaDonBUS _hoaDonBUS = new HoaDonBUS();

        private List<BanBidaDTO> _allTables = new List<BanBidaDTO>();
        private readonly Dictionary<int, Button> _tableButtons = new Dictionary<int, Button>();
        private BanBidaDTO? _selectedBan;
        private HoaDonDTO? _currentHoaDon;
        private DataTable _dtChiTiet = new DataTable();

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object? sender, EventArgs e)
        {
            AdjustSplitterAndAnchors();

            if (_banBUS.KiemTraKetNoi(out string connMsg))
            {
                tsslConnection.Text = "● " + connMsg;
                tsslConnection.ForeColor = Color.FromArgb(22, 101, 52);
            }
            else
            {
                tsslConnection.Text = "● " + connMsg;
                tsslConnection.ForeColor = Color.Crimson;
                MessageBox.Show(connMsg + "\nVui lòng chạy Database/ScriptDB.sql trước khi sử dụng.",
                    "Lỗi kết nối CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadLoaiBanFilter();
            LoadMenuCombo();
            ReloadTablesAndKeepSelection();

            // Tự động chọn bàn đang chơi đầu tiên để hiển thị ngay chi tiết dịch vụ & bộ đếm giờ
            if (_selectedBan == null && _allTables.Count > 0)
            {
                var activeTable = _allTables.FirstOrDefault(t => t.TrangThai == "Đang chơi") ?? _allTables[0];
                SelectTable(activeTable);
            }

            tmrRealtime.Start();
        }

        private void frmMain_Resize(object? sender, EventArgs e)
        {
            AdjustSplitterAndAnchors();
        }

        private void AdjustSplitterAndAnchors()
        {
            if (splitMain != null && splitMain.Width > 1000)
            {
                int desired = (int)(splitMain.Width * 0.56);
                if (desired > 400 && splitMain.Width - desired > 400)
                {
                    splitMain.SplitterDistance = desired;
                    splitMain.Panel1MinSize = 420;
                    splitMain.Panel2MinSize = 420;
                }
            }

            if (pnlSummary != null)
            {
                lblTienGioTamTinh.Left = pnlSummary.Width - lblTienGioTamTinh.Width - 18;
                lblTienDichVu.Left = pnlSummary.Width - lblTienDichVu.Width - 18;
                lblTongTamTinh.Left = pnlSummary.Width - lblTongTamTinh.Width - 18;
            }
        }

        private void LoadLoaiBanFilter()
        {
            cboLocLoaiBan.SelectedIndexChanged -= cboLocLoaiBan_SelectedIndexChanged;
            cboLocLoaiBan.Items.Clear();
            cboLocLoaiBan.Items.Add("Tất cả bàn");
            foreach (string loai in _banBUS.LayDanhSachLoaiBan())
            {
                cboLocLoaiBan.Items.Add(loai);
            }
            cboLocLoaiBan.SelectedIndex = 0;
            cboLocLoaiBan.SelectedIndexChanged += cboLocLoaiBan_SelectedIndexChanged;
        }

        private void LoadMenuCombo()
        {
            int? prevMaDV = (cboMenuDichVu.SelectedItem as MenuDichVuDTO)?.MaDV;
            var menuList = _menuBUS.LayTatCaMenu();
            cboMenuDichVu.DataSource = null;
            cboMenuDichVu.DataSource = menuList;
            cboMenuDichVu.DisplayMember = nameof(MenuDichVuDTO.HienThiMenu);
            cboMenuDichVu.ValueMember = nameof(MenuDichVuDTO.MaDV);

            if (prevMaDV.HasValue)
            {
                for (int i = 0; i < menuList.Count; i++)
                {
                    if (menuList[i].MaDV == prevMaDV.Value)
                    {
                        cboMenuDichVu.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void LoadEmptyTablesForTransfer()
        {
            var emptyTables = _banBUS.LayDanhSachBanTrong();
            cboBanDich.DataSource = null;
            cboBanDich.DataSource = emptyTables;
            cboBanDich.DisplayMember = nameof(BanBidaDTO.TenBan);
            cboBanDich.ValueMember = nameof(BanBidaDTO.MaBan);
        }

        private void ReloadTablesAndKeepSelection(int? focusMaBan = null)
        {
            int? targetMaBan = focusMaBan ?? _selectedBan?.MaBan;
            _allTables = _banBUS.LayTatCaBan();
            RenderVisualTableGrid();
            UpdateLegendAndSummaryBar();
            LoadEmptyTablesForTransfer();

            if (targetMaBan.HasValue)
            {
                var found = _allTables.FirstOrDefault(t => t.MaBan == targetMaBan.Value);
                if (found != null)
                {
                    SelectTable(found);
                    return;
                }
            }

            if (_allTables.Count > 0)
            {
                SelectTable(_allTables[0]);
            }
        }

        /// <summary>
        /// 2.1. Sinh Control động cho sơ đồ bàn bida vào FlowLayoutPanel.
        /// </summary>
        private void RenderVisualTableGrid()
        {
            flpBanBida.SuspendLayout();
            flpBanBida.Controls.Clear();
            _tableButtons.Clear();

            string selectedType = cboLocLoaiBan.SelectedItem?.ToString() ?? "Tất cả bàn";
            var filtered = selectedType == "Tất cả bàn"
                ? _allTables
                : _allTables.Where(b => b.LoaiBan == selectedType).ToList();

            foreach (var ban in filtered)
            {
                var btn = new Button
                {
                    Width = 172,
                    Height = 122,
                    Margin = new Padding(8),
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand,
                    Tag = ban
                };
                btn.FlatAppearance.BorderSize = 2;
                btn.FlatAppearance.BorderColor = Color.White;

                ApplyTableCardStyle(btn, ban);
                btn.Click += TableCard_Click;

                _tableButtons[ban.MaBan] = btn;
                flpBanBida.Controls.Add(btn);
            }

            flpBanBida.ResumeLayout();
        }

        private void ApplyTableCardStyle(Button btn, BanBidaDTO ban)
        {
            Color bg = ban.TrangThai switch
            {
                "Trống" => ColorTrong,
                "Đang chơi" => ColorDangChoi,
                _ => ColorBaoTri
            };

            btn.BackColor = bg;
            btn.Text = BuildTableButtonText(ban);

            bool isSelected = _selectedBan != null && _selectedBan.MaBan == ban.MaBan;
            btn.FlatAppearance.BorderSize = isSelected ? 4 : 1;
            btn.FlatAppearance.BorderColor = isSelected ? ColorSelectedBorder : Color.FromArgb(226, 232, 240);
        }

        private static string BuildTableButtonText(BanBidaDTO ban)
        {
            if (ban.TrangThai == "Đang chơi" && ban.GioBatDau.HasValue)
            {
                TimeSpan elapsed = DateTime.Now - ban.GioBatDau.Value;
                if (elapsed.TotalSeconds < 0) elapsed = TimeSpan.Zero;
                string timeText = $"{(int)elapsed.TotalHours:00}:{elapsed.Minutes:00}:{elapsed.Seconds:00}";
                return $"{ban.TenBan}\n{ban.LoaiBan}\n{ban.GiaTheoGio:N0}đ/giờ\n⏱ {timeText}";
            }

            if (ban.TrangThai == "Bảo trì")
            {
                return $"{ban.TenBan}\n{ban.LoaiBan}\n{ban.GiaTheoGio:N0}đ/giờ\n[ BẢO TRÌ ]";
            }

            return $"{ban.TenBan}\n{ban.LoaiBan}\n{ban.GiaTheoGio:N0}đ/giờ\n[ TRỐNG ]";
        }

        private void UpdateLegendAndSummaryBar()
        {
            int countTrong = _allTables.Count(t => t.TrangThai == "Trống");
            int countDangChoi = _allTables.Count(t => t.TrangThai == "Đang chơi");
            int countBaoTri = _allTables.Count(t => t.TrangThai == "Bảo trì");

            lblLegendTrong.Text = $"Trống ({countTrong})";
            lblLegendDangChoi.Text = $"Đang chơi ({countDangChoi})";
            lblLegendBaoTri.Text = $"Bảo trì ({countBaoTri})";
            tsslSummary.Text = $"Tổng số bàn: {_allTables.Count}  |  Đang chơi: {countDangChoi}  |  Trống: {countTrong}  |  Bảo trì: {countBaoTri}";
        }

        private void TableCard_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is BanBidaDTO ban)
            {
                SelectTable(ban);
            }
        }

        private void SelectTable(BanBidaDTO ban)
        {
            _selectedBan = ban;

            // Cập nhật viền sáng cho bàn đang chọn
            foreach (var kv in _tableButtons)
            {
                if (kv.Value.Tag is BanBidaDTO b)
                {
                    ApplyTableCardStyle(kv.Value, b);
                }
            }

            lblSelectedBan.Text = $"{ban.TenBan}";
            lblSelectedMeta.Text = $"Loại bàn: {ban.LoaiBan}   •   Đơn giá: {ban.GiaTheoGio:N0} VNĐ/giờ";
            lblSelectedStatusBadge.Text = ban.TrangThai.ToUpperInvariant();
            lblSelectedStatusBadge.BackColor = ban.TrangThai switch
            {
                "Trống" => ColorTrong,
                "Đang chơi" => ColorDangChoi,
                _ => ColorBaoTri
            };

            bool isTrong = ban.TrangThai == "Trống";
            bool isDangChoi = ban.TrangThai == "Đang chơi";
            bool isBaoTri = ban.TrangThai == "Bảo trì";

            // Bàn "Bảo trì" vô hiệu hóa thao tác mở bàn
            btnMoBan.Enabled = isTrong;
            btnThanhToan.Enabled = isDangChoi;
            btnBaoTri.Enabled = !isDangChoi;
            btnBaoTri.Text = isBaoTri ? "Mở lại bàn" : "Bảo trì";

            bool canTransfer = isDangChoi && cboBanDich.Items.Count > 0;
            cboBanDich.Enabled = canTransfer;
            btnChuyenBan.Enabled = canTransfer;

            cboMenuDichVu.Enabled = isDangChoi;
            nudSoLuong.Enabled = isDangChoi;
            btnThemMon.Enabled = isDangChoi;
            btnGiamSL.Enabled = isDangChoi;
            btnTangSL.Enabled = isDangChoi;
            btnXoaMon.Enabled = isDangChoi;

            if (isDangChoi)
            {
                _currentHoaDon = _hoaDonBUS.LayHoaDonDangMoTheoBan(ban.MaBan);
                if (_currentHoaDon != null)
                {
                    lblGioBatDauValue.Text = $"Giờ bắt đầu: {_currentHoaDon.GioBatDau:HH:mm:ss dd/MM/yyyy}  (HĐ #{_currentHoaDon.MaHD})";
                    LoadOrderDetails(_currentHoaDon.MaHD);
                }
                else
                {
                    ClearOrderDetails();
                }
            }
            else
            {
                _currentHoaDon = null;
                lblGioBatDauValue.Text = isBaoTri ? "Bàn đang tạm ngừng phục vụ để bảo trì." : "Giờ bắt đầu: --:-- (Bàn đang trống)";
                lblThoiGianChoiValue.Text = "Thời gian chơi: 00:00:00";
                ClearOrderDetails();
            }

            UpdateLivePricing();
        }

        /// <summary>
        /// 2.2. Nạp chi tiết hóa đơn bằng mô hình ngắt kết nối (SqlDataAdapter + DataTable).
        /// </summary>
        private void LoadOrderDetails(int maHD)
        {
            _dtChiTiet = _hoaDonBUS.LayBangChiTietHoaDon(maHD);
            dgvChiTietHoaDon.DataSource = _dtChiTiet;
            UpdateLivePricing();
        }

        private void ClearOrderDetails()
        {
            _dtChiTiet = new DataTable();
            dgvChiTietHoaDon.DataSource = null;
            lblTienGioTamTinh.Text = "0 đ";
            lblTienDichVu.Text = "0 đ";
            lblTongTamTinh.Text = "0 đ";
            AdjustSplitterAndAnchors();
        }

        private void UpdateLivePricing()
        {
            if (_selectedBan == null || _selectedBan.TrangThai != "Đang chơi" || _currentHoaDon == null)
            {
                lblTienGioTamTinh.Text = "0 đ";
                lblTienDichVu.Text = "0 đ";
                lblTongTamTinh.Text = "0 đ";
                AdjustSplitterAndAnchors();
                return;
            }

            TimeSpan elapsed = DateTime.Now - _currentHoaDon.GioBatDau;
            if (elapsed.TotalSeconds < 0) elapsed = TimeSpan.Zero;
            lblThoiGianChoiValue.Text = $"Thời gian chơi: {(int)elapsed.TotalHours:00}:{elapsed.Minutes:00}:{elapsed.Seconds:00}";

            decimal tienGio = _hoaDonBUS.TinhTienGio(
                _currentHoaDon.GioBatDau,
                DateTime.Now,
                _selectedBan.GiaTheoGio,
                lamTronBlock15Phut: true,
                out double soGioTinh,
                out _);

            decimal tienDV = _hoaDonBUS.TinhTongTienDichVu(_dtChiTiet);
            decimal tong = tienGio + tienDV;

            lblTienGioTamTinhTitle.Text = $"Tiền giờ tạm tính ({soGioTinh:0.##} giờ - block 15p):";
            lblTienGioTamTinh.Text = $"{tienGio:N0} đ";
            lblTienDichVu.Text = $"{tienDV:N0} đ";
            lblTongTamTinh.Text = $"{tong:N0} đ";
            AdjustSplitterAndAnchors();
        }

        private void tmrRealtime_Tick(object? sender, EventArgs e)
        {
            tsslClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

            // Cập nhật bộ đếm thời gian trực tiếp trên từng nút bàn đang chơi
            foreach (var ban in _allTables)
            {
                if (ban.TrangThai == "Đang chơi" && _tableButtons.TryGetValue(ban.MaBan, out var btn))
                {
                    btn.Text = BuildTableButtonText(ban);
                }
            }

            if (_selectedBan != null && _selectedBan.TrangThai == "Đang chơi")
            {
                UpdateLivePricing();
            }
        }

        private void cboLocLoaiBan_SelectedIndexChanged(object? sender, EventArgs e)
        {
            RenderVisualTableGrid();
        }

        private void btnMoBan_Click(object? sender, EventArgs e)
        {
            if (_selectedBan == null || _selectedBan.TrangThai != "Trống") return;

            try
            {
                int maHD = _hoaDonBUS.MoBan(_selectedBan.MaBan);
                ReloadTablesAndKeepSelection(_selectedBan.MaBan);
                MessageBox.Show($"Đã mở {_selectedBan.TenBan} thành công!\nMã hóa đơn mới: #{maHD}",
                    "Mở bàn thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể mở bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnChuyenBan_Click(object? sender, EventArgs e)
        {
            if (_selectedBan == null || _selectedBan.TrangThai != "Đang chơi") return;
            if (cboBanDich.SelectedItem is not BanBidaDTO banDich)
            {
                MessageBox.Show("Hiện không có bàn trống nào để chuyển!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Xác nhận chuyển toàn bộ hóa đơn từ [{_selectedBan.TenBan}] sang [{banDich.TenBan}]?",
                "Xác nhận chuyển bàn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _hoaDonBUS.ChuyenBan(_selectedBan.MaBan, banDich.MaBan);
                ReloadTablesAndKeepSelection(banDich.MaBan);
                MessageBox.Show($"Đã chuyển bàn thành công sang {banDich.TenBan}!",
                    "Chuyển bàn", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi chuyển bàn", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBaoTri_Click(object? sender, EventArgs e)
        {
            if (_selectedBan == null) return;

            try
            {
                _banBUS.ChuyenTrangThaiBaoTri(_selectedBan);
                ReloadTablesAndKeepSelection(_selectedBan.MaBan);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnThemMon_Click(object? sender, EventArgs e)
        {
            if (_currentHoaDon == null)
            {
                MessageBox.Show("Vui lòng chọn một bàn đang chơi để gọi dịch vụ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboMenuDichVu.SelectedItem is not MenuDichVuDTO selectedMenu)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ trong thực đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int soLuong = (int)nudSoLuong.Value;

            try
            {
                _hoaDonBUS.ThemMonVaoHoaDon(_currentHoaDon.MaHD, selectedMenu.MaDV, soLuong);
                LoadOrderDetails(_currentHoaDon.MaHD);
                nudSoLuong.Value = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo tồn kho / Gọi món", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGiamSL_Click(object? sender, EventArgs e)
        {
            AdjustSelectedOrderQuantity(-1);
        }

        private void btnTangSL_Click(object? sender, EventArgs e)
        {
            AdjustSelectedOrderQuantity(+1);
        }

        private void AdjustSelectedOrderQuantity(int delta)
        {
            if (_currentHoaDon == null || dgvChiTietHoaDon.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một món trong bảng hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int maDV = Convert.ToInt32(dgvChiTietHoaDon.CurrentRow.Cells["colMaDV"].Value);
            int soLuongHienTai = Convert.ToInt32(dgvChiTietHoaDon.CurrentRow.Cells["colSoLuong"].Value);
            int soLuongMoi = soLuongHienTai + delta;

            try
            {
                _hoaDonBUS.CapNhatSoLuongMon(_currentHoaDon.MaHD, maDV, soLuongMoi);
                LoadOrderDetails(_currentHoaDon.MaHD);
                RestoreGridSelection(maDV);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể cập nhật số lượng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoaMon_Click(object? sender, EventArgs e)
        {
            if (_currentHoaDon == null || dgvChiTietHoaDon.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một món cần xóa khỏi hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int maDV = Convert.ToInt32(dgvChiTietHoaDon.CurrentRow.Cells["colMaDV"].Value);
            string tenDV = dgvChiTietHoaDon.CurrentRow.Cells["colTenDV"].Value?.ToString() ?? "";

            var confirm = MessageBox.Show($"Bạn có chắc muốn hủy món '{tenDV}' khỏi hóa đơn hiện tại?",
                "Xác nhận xóa món", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _hoaDonBUS.XoaMonKhoiHoaDon(_currentHoaDon.MaHD, maDV);
                LoadOrderDetails(_currentHoaDon.MaHD);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi xóa món", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RestoreGridSelection(int maDV)
        {
            foreach (DataGridViewRow row in dgvChiTietHoaDon.Rows)
            {
                if (Convert.ToInt32(row.Cells["colMaDV"].Value) == maDV)
                {
                    row.Selected = true;
                    dgvChiTietHoaDon.CurrentCell = row.Cells["colTenDV"];
                    break;
                }
            }
        }

        private void btnThanhToan_Click(object? sender, EventArgs e)
        {
            if (_selectedBan == null || _selectedBan.TrangThai != "Đang chơi" || _currentHoaDon == null)
                return;

            using var frm = new frmThanhToan(_selectedBan, _currentHoaDon, _dtChiTiet);
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                LoadMenuCombo();
                ReloadTablesAndKeepSelection(_selectedBan.MaBan);
            }
        }

        private void btnQuanLyMenu_Click(object? sender, EventArgs e)
        {
            using var frm = new frmQuanLyMenu();
            frm.ShowDialog(this);
            LoadMenuCombo();
            if (_currentHoaDon != null)
            {
                LoadOrderDetails(_currentHoaDon.MaHD);
            }
        }

        private void btnThongKe_Click(object? sender, EventArgs e)
        {
            using var frm = new frmStatistics();
            frm.ShowDialog(this);
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            LoadMenuCombo();
            ReloadTablesAndKeepSelection();
        }
    }
}
