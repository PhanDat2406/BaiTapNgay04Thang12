#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BilliardsClub.GUI
{
    partial class frmQuanLyMenu
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlHeader = null!;
        private Panel pnlFilter = null!;
        private ComboBox cboFilterLoai = null!;
        private TextBox txtSearch = null!;
        private Button btnTimKiem = null!;

        private DataGridView dgvMenu = null!;

        private GroupBox grpChiTiet = null!;
        private TextBox txtMaDV = null!;
        private TextBox txtTenDV = null!;
        private ComboBox cboLoaiDV = null!;
        private NumericUpDown nudDonGia = null!;
        private NumericUpDown nudTonKho = null!;
        private Button btnThem = null!;
        private Button btnSua = null!;
        private Button btnXoa = null!;
        private Button btnLamMoi = null!;

        private GroupBox grpNhapKho = null!;
        private NumericUpDown nudSoLuongNhap = null!;
        private Button btnNhapKho = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            Text = "Quản lý Menu Dịch vụ & Tồn Kho";
            Size = new Size(1060, 660);
            MinimumSize = new Size(960, 580);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 9.5F);

            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.FromArgb(27, 54, 93)
            };
            pnlHeader.Controls.Add(new Label
            {
                Text = "QUẢN LÝ THỰC ĐƠN DỊCH VỤ && NHẬP KHO HÀNG",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 14)
            });

            pnlFilter = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Color.White,
                Padding = new Padding(14, 10, 14, 10)
            };

            var lblLoc = new Label { Text = "Nhóm hàng:", AutoSize = true, Location = new Point(16, 16) };
            cboFilterLoai = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(102, 12),
                Width = 150
            };
            cboFilterLoai.Items.AddRange(new object[] { "Tất cả", "Đồ uống", "Đồ ăn", "Phụ kiện" });
            cboFilterLoai.SelectedIndex = 0;
            cboFilterLoai.SelectedIndexChanged += FilterChanged;

            var lblTim = new Label { Text = "Tìm theo tên:", AutoSize = true, Location = new Point(275, 16) };
            txtSearch = new TextBox { Location = new Point(368, 12), Width = 240 };
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) LoadData(); };

            btnTimKiem = new Button
            {
                Text = "Tìm kiếm",
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Size = new Size(96, 29),
                Location = new Point(618, 11),
                Cursor = Cursors.Hand
            };
            btnTimKiem.FlatAppearance.BorderSize = 0;
            btnTimKiem.Click += (s, e) => LoadData();

            pnlFilter.Controls.AddRange(new Control[] { lblLoc, cboFilterLoai, lblTim, txtSearch, btnTimKiem });

            var pnlRight = new Panel
            {
                Dock = DockStyle.Right,
                Width = 340,
                Padding = new Padding(8, 12, 12, 12),
                BackColor = Color.FromArgb(241, 245, 249)
            };

            grpChiTiet = new GroupBox
            {
                Text = "  Thông tin mặt hàng / dịch vụ  ",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = Color.White,
                Location = new Point(8, 12),
                Size = new Size(320, 355)
            };

            int y = 30;
            grpChiTiet.Controls.Add(new Label { Text = "Mã DV:", Font = new Font("Segoe UI", 9F), Location = new Point(14, y), AutoSize = true });
            txtMaDV = new TextBox { Location = new Point(14, y + 20), Width = 290, ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };

            y += 54;
            grpChiTiet.Controls.Add(new Label { Text = "Tên dịch vụ / Món (*):", Font = new Font("Segoe UI", 9F), Location = new Point(14, y), AutoSize = true });
            txtTenDV = new TextBox { Location = new Point(14, y + 20), Width = 290 };

            y += 54;
            grpChiTiet.Controls.Add(new Label { Text = "Loại dịch vụ:", Font = new Font("Segoe UI", 9F), Location = new Point(14, y), AutoSize = true });
            cboLoaiDV = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(14, y + 20), Width = 290 };
            cboLoaiDV.Items.AddRange(new object[] { "Đồ uống", "Đồ ăn", "Phụ kiện" });
            cboLoaiDV.SelectedIndex = 0;

            y += 54;
            grpChiTiet.Controls.Add(new Label { Text = "Đơn giá (VNĐ):", Font = new Font("Segoe UI", 9F), Location = new Point(14, y), AutoSize = true });
            nudDonGia = new NumericUpDown { Location = new Point(14, y + 20), Width = 140, Minimum = 0, Maximum = 10_000_000, Increment = 1000, ThousandsSeparator = true };

            grpChiTiet.Controls.Add(new Label { Text = "Tồn kho:", Font = new Font("Segoe UI", 9F), Location = new Point(170, y), AutoSize = true });
            nudTonKho = new NumericUpDown { Location = new Point(170, y + 20), Width = 134, Minimum = 0, Maximum = 100_000 };

            y += 66;
            btnThem = CreateBtn("Thêm mới", ColorTranslator.FromHtml("#28A745"), new Point(14, y), new Size(140, 34));
            btnThem.Click += btnThem_Click;

            btnSua = CreateBtn("Cập nhật", Color.FromArgb(37, 99, 235), new Point(164, y), new Size(140, 34));
            btnSua.Click += btnSua_Click;

            y += 42;
            btnXoa = CreateBtn("Xóa món", ColorTranslator.FromHtml("#DC3545"), new Point(14, y), new Size(140, 34));
            btnXoa.Click += btnXoa_Click;

            btnLamMoi = CreateBtn("Nhập mới", ColorTranslator.FromHtml("#6C757D"), new Point(164, y), new Size(140, 34));
            btnLamMoi.Click += (s, e) => ClearInputs();

            grpChiTiet.Controls.AddRange(new Control[]
            {
                txtMaDV, txtTenDV, cboLoaiDV, nudDonGia, nudTonKho,
                btnThem, btnSua, btnXoa, btnLamMoi
            });

            grpNhapKho = new GroupBox
            {
                Text = "  Nhập kho nhanh cho món đang chọn  ",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = Color.White,
                Location = new Point(8, 378),
                Size = new Size(320, 108)
            };

            grpNhapKho.Controls.Add(new Label
            {
                Text = "Số lượng nhập thêm:",
                Font = new Font("Segoe UI", 9F),
                Location = new Point(14, 30),
                AutoSize = true
            });

            nudSoLuongNhap = new NumericUpDown
            {
                Location = new Point(14, 56),
                Width = 115,
                Minimum = 1,
                Maximum = 10_000,
                Value = 20
            };

            btnNhapKho = CreateBtn("+ Nhập kho", Color.FromArgb(13, 148, 136), new Point(140, 52), new Size(164, 34));
            btnNhapKho.Click += btnNhapKho_Click;

            grpNhapKho.Controls.AddRange(new Control[] { nudSoLuongNhap, btnNhapKho });

            pnlRight.Controls.AddRange(new Control[] { grpChiTiet, grpNhapKho });

            var pnlGridWrap = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 12, 4, 12)
            };

            dgvMenu = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                Font = new Font("Segoe UI", 9.5F)
            };
            dgvMenu.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 138);
            dgvMenu.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMenu.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvMenu.ColumnHeadersHeight = 34;
            dgvMenu.RowTemplate.Height = 30;

            dgvMenu.Columns.Add(new DataGridViewTextBoxColumn { Name = "colMaDV", HeaderText = "Mã DV", DataPropertyName = "MaDV", FillWeight = 12, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
            dgvMenu.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTenDV", HeaderText = "Tên dịch vụ / Mặt hàng", DataPropertyName = "TenDV", FillWeight = 38 });
            dgvMenu.Columns.Add(new DataGridViewTextBoxColumn { Name = "colLoaiDV", HeaderText = "Nhóm hàng", DataPropertyName = "LoaiDV", FillWeight = 18 });
            dgvMenu.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDonGia", HeaderText = "Đơn giá", DataPropertyName = "DonGia", FillWeight = 17, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvMenu.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTonKho", HeaderText = "Tồn kho", DataPropertyName = "TonKho", FillWeight = 15, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) } });

            dgvMenu.SelectionChanged += dgvMenu_SelectionChanged;
            dgvMenu.CellFormatting += dgvMenu_CellFormatting;

            pnlGridWrap.Controls.Add(dgvMenu);

            Controls.Add(pnlGridWrap);
            Controls.Add(pnlRight);
            Controls.Add(pnlFilter);
            Controls.Add(pnlHeader);

            Load += (s, e) => LoadData();
        }

        private static Button CreateBtn(string text, Color bg, Point loc, Size size)
        {
            var btn = new Button
            {
                Text = text,
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = loc,
                Size = size,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}
