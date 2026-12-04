using System;
using System.Drawing;
using System.Windows.Forms;
using BilliardsClub.BUS;
using BilliardsClub.DTO;

namespace BilliardsClub.GUI
{
    public partial class frmQuanLyMenu : Form
    {
        private readonly MenuDichVuBUS _menuBUS = new MenuDichVuBUS();

        public frmQuanLyMenu()
        {
            InitializeComponent();
        }

        private void FilterChanged(object? sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            string? loai = cboFilterLoai.SelectedItem?.ToString();
            string keyword = txtSearch.Text.Trim();
            dgvMenu.DataSource = _menuBUS.LayBangMenu(loai, keyword);
        }

        private void ClearInputs()
        {
            txtMaDV.Text = string.Empty;
            txtTenDV.Text = string.Empty;
            cboLoaiDV.SelectedIndex = 0;
            nudDonGia.Value = 15000;
            nudTonKho.Value = 20;
            txtTenDV.Focus();
        }

        private void dgvMenu_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow == null || dgvMenu.CurrentRow.Cells["colMaDV"].Value == null)
                return;

            txtMaDV.Text = dgvMenu.CurrentRow.Cells["colMaDV"].Value.ToString();
            txtTenDV.Text = dgvMenu.CurrentRow.Cells["colTenDV"].Value?.ToString() ?? string.Empty;
            string loai = dgvMenu.CurrentRow.Cells["colLoaiDV"].Value?.ToString() ?? "Đồ uống";
            int idx = cboLoaiDV.Items.IndexOf(loai);
            cboLoaiDV.SelectedIndex = idx >= 0 ? idx : 0;

            decimal donGia = Convert.ToDecimal(dgvMenu.CurrentRow.Cells["colDonGia"].Value);
            int tonKho = Convert.ToInt32(dgvMenu.CurrentRow.Cells["colTonKho"].Value);
            nudDonGia.Value = Math.Clamp(donGia, nudDonGia.Minimum, nudDonGia.Maximum);
            nudTonKho.Value = Math.Clamp(tonKho, nudTonKho.Minimum, nudTonKho.Maximum);
        }

        private void dgvMenu_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvMenu.Rows.Count) return;

            var row = dgvMenu.Rows[e.RowIndex];
            string loai = row.Cells["colLoaiDV"].Value?.ToString() ?? "";
            if (row.Cells["colTonKho"].Value == null || row.Cells["colTonKho"].Value == DBNull.Value) return;

            int tonKho = Convert.ToInt32(row.Cells["colTonKho"].Value);
            if (loai != "Phụ kiện" && tonKho <= 10)
            {
                row.DefaultCellStyle.BackColor = tonKho <= 5
                    ? Color.FromArgb(254, 226, 226)
                    : Color.FromArgb(255, 237, 213);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(185, 28, 28);
            }
            else
            {
                row.DefaultCellStyle.BackColor = e.RowIndex % 2 == 0 ? Color.White : Color.FromArgb(248, 250, 252);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            }
        }

        private MenuDichVuDTO BuildDtoFromInputs()
        {
            int.TryParse(txtMaDV.Text, out int maDV);
            return new MenuDichVuDTO
            {
                MaDV = maDV,
                TenDV = txtTenDV.Text.Trim(),
                LoaiDV = cboLoaiDV.SelectedItem?.ToString() ?? "Đồ uống",
                DonGia = nudDonGia.Value,
                TonKho = (int)nudTonKho.Value
            };
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            try
            {
                _menuBUS.ThemDichVu(BuildDtoFromInputs());
                LoadData();
                ClearInputs();
                MessageBox.Show("Thêm dịch vụ mới thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi thêm dịch vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            try
            {
                _menuBUS.CapNhatDichVu(BuildDtoFromInputs());
                LoadData();
                MessageBox.Show("Cập nhật thông tin dịch vụ thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaDV.Text, out int maDV))
            {
                MessageBox.Show("Vui lòng chọn mặt hàng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa dịch vụ '{txtTenDV.Text}'?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                _menuBUS.XoaDichVu(maDV);
                LoadData();
                ClearInputs();
                MessageBox.Show("Đã xóa dịch vụ thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnNhapKho_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaDV.Text, out int maDV))
            {
                MessageBox.Show("Vui lòng chọn mặt hàng cần nhập thêm kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int sl = (int)nudSoLuongNhap.Value;
                _menuBUS.NhapThemKho(maDV, sl);
                LoadData();
                MessageBox.Show($"Đã nhập thêm {sl} đơn vị cho '{txtTenDV.Text}'!", "Nhập kho thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi nhập kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
