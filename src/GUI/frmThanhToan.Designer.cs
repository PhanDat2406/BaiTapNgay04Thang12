#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BilliardsClub.GUI
{
    partial class frmThanhToan
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubTitle = null!;

        private GroupBox grpThoiGian = null!;
        private Label lblGioBatDau = null!;
        private Label lblGioKetThuc = null!;
        private Label lblTongPhut = null!;
        private Label lblSoGioTinh = null!;
        private RadioButton rdoBlock15 = null!;
        private RadioButton rdoChinhXac = null!;

        private GroupBox grpDichVu = null!;
        private DataGridView dgvDichVu = null!;
        private Label lblNotePhuKien = null!;

        private GroupBox grpGiamGia = null!;
        private RadioButton rdoGiamPhanTram = null!;
        private RadioButton rdoGiamTienMat = null!;
        private NumericUpDown nudGiamGia = null!;
        private Button btnGiam0 = null!;
        private Button btnGiam10 = null!;
        private Button btnGiam15 = null!;
        private Button btnGiam20 = null!;

        private Panel pnlTongKet = null!;
        private Label lblTienGioVal = null!;
        private Label lblTienDVVal = null!;
        private Label lblGiamGiaVal = null!;
        private Label lblTongThanhToanVal = null!;

        private Panel pnlButtons = null!;
        private Button btnXacNhan = null!;
        private Button btnHuy = null!;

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

            Text = "Xác nhận Thanh toán Hóa đơn (SqlTransaction)";
            Size = new Size(760, 720);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 9.5F);

            // Header
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Color.FromArgb(27, 54, 93),
                Padding = new Padding(16, 10, 16, 10)
            };

            lblTitle = new Label
            {
                Text = "XÁC NHẬN THANH TOÁN HÓA ĐƠN",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 8)
            };

            lblSubTitle = new Label
            {
                Text = "Bàn ... • Giá giờ: ...",
                ForeColor = Color.FromArgb(191, 219, 254),
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = true,
                Location = new Point(18, 38)
            };
            pnlHeader.Controls.AddRange(new Control[] { lblTitle, lblSubTitle });

            // Group 1: Thời gian & Quy tắc tính giờ
            grpThoiGian = new GroupBox
            {
                Text = "  1. Thông tin giờ chơi && Quy tắc tính tiền  ",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                BackColor = Color.White,
                Location = new Point(16, 80),
                Size = new Size(712, 134)
            };

            lblGioBatDau = new Label { Location = new Point(16, 26), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            lblGioKetThuc = new Label { Location = new Point(356, 26), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            lblTongPhut = new Label { Location = new Point(16, 52), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42) };
            lblSoGioTinh = new Label { Location = new Point(16, 76), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(29, 78, 216) };

            rdoBlock15 = new RadioButton
            {
                Text = "Làm tròn theo block 15 phút (tối thiểu 15 phút = 0.25 giờ)",
                Checked = true,
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(16, 102)
            };
            rdoBlock15.CheckedChanged += BillingRule_CheckedChanged;

            rdoChinhXac = new RadioButton
            {
                Text = "Tính chính xác theo từng phút",
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(455, 102)
            };
            rdoChinhXac.CheckedChanged += BillingRule_CheckedChanged;

            grpThoiGian.Controls.AddRange(new Control[]
            {
                lblGioBatDau, lblGioKetThuc, lblTongPhut, lblSoGioTinh, rdoBlock15, rdoChinhXac
            });

            // Group 2: Dịch vụ đã gọi
            grpDichVu = new GroupBox
            {
                Text = "  2. Chi tiết đồ uống / đồ ăn / phụ kiện đã gọi  ",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                BackColor = Color.White,
                Location = new Point(16, 222),
                Size = new Size(712, 182)
            };

            dgvDichVu = new DataGridView
            {
                Location = new Point(12, 26),
                Size = new Size(688, 130),
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                Font = new Font("Segoe UI", 9F)
            };
            dgvDichVu.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 138);
            dgvDichVu.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDichVu.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvDichVu.ColumnHeadersHeight = 28;
            dgvDichVu.RowTemplate.Height = 26;

            dgvDichVu.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tên dịch vụ", DataPropertyName = "TenDV", FillWeight = 40 });
            dgvDichVu.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Loại", DataPropertyName = "LoaiDV", FillWeight = 18 });
            dgvDichVu.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "SL", DataPropertyName = "SoLuong", FillWeight = 10, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
            dgvDichVu.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Đơn giá", DataPropertyName = "DonGia", FillWeight = 16, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvDichVu.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Thành tiền", DataPropertyName = "ThanhTien", FillWeight = 18, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9F, FontStyle.Bold) } });

            lblNotePhuKien = new Label
            {
                Text = "* SqlTransaction: Thanh toán tự động trừ tồn kho 'Đồ ăn' && 'Đồ uống'; bỏ qua trừ kho với 'Phụ kiện'.",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 116, 139),
                AutoSize = true,
                Location = new Point(12, 158)
            };

            grpDichVu.Controls.AddRange(new Control[] { dgvDichVu, lblNotePhuKien });

            // Group 3: Giảm giá / Khuyến mãi
            grpGiamGia = new GroupBox
            {
                Text = "  3. Khuyến mãi giờ vàng / Khách VIP  ",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                BackColor = Color.White,
                Location = new Point(16, 410),
                Size = new Size(712, 74)
            };

            rdoGiamPhanTram = new RadioButton { Text = "Giảm theo %", Checked = true, AutoSize = true, Font = new Font("Segoe UI", 9F), Location = new Point(14, 32) };
            rdoGiamPhanTram.CheckedChanged += DiscountMode_CheckedChanged;

            rdoGiamTienMat = new RadioButton { Text = "Giảm trực tiếp (VNĐ)", AutoSize = true, Font = new Font("Segoe UI", 9F), Location = new Point(128, 32) };
            rdoGiamTienMat.CheckedChanged += DiscountMode_CheckedChanged;

            nudGiamGia = new NumericUpDown
            {
                Location = new Point(312, 29),
                Width = 104,
                Minimum = 0,
                Maximum = 100,
                DecimalPlaces = 0,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            nudGiamGia.ValueChanged += nudGiamGia_ValueChanged;

            btnGiam0 = CreatePresetBtn("0%", new Point(432, 27), 0);
            btnGiam10 = CreatePresetBtn("10%", new Point(498, 27), 10);
            btnGiam15 = CreatePresetBtn("15%", new Point(564, 27), 15);
            btnGiam20 = CreatePresetBtn("20%", new Point(630, 27), 20);

            grpGiamGia.Controls.AddRange(new Control[]
            {
                rdoGiamPhanTram, rdoGiamTienMat, nudGiamGia,
                btnGiam0, btnGiam10, btnGiam15, btnGiam20
            });

            // Panel Tổng kết
            pnlTongKet = new Panel
            {
                BackColor = Color.FromArgb(27, 54, 93),
                Location = new Point(16, 494),
                Size = new Size(712, 118),
                Padding = new Padding(16, 10, 16, 10)
            };

            var lblT1 = new Label { Text = "Tiền giờ chơi:", ForeColor = Color.FromArgb(203, 213, 225), Location = new Point(16, 12), AutoSize = true };
            lblTienGioVal = new Label { Text = "0 đ", ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(180, 12), AutoSize = true };

            var lblT2 = new Label { Text = "Tiền dịch vụ:", ForeColor = Color.FromArgb(203, 213, 225), Location = new Point(16, 40), AutoSize = true };
            lblTienDVVal = new Label { Text = "0 đ", ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(180, 40), AutoSize = true };

            var lblT3 = new Label { Text = "Giảm giá:", ForeColor = Color.FromArgb(203, 213, 225), Location = new Point(16, 68), AutoSize = true };
            lblGiamGiaVal = new Label { Text = "- 0 đ", ForeColor = Color.FromArgb(252, 165, 165), Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(180, 68), AutoSize = true };

            var lblT4 = new Label { Text = "TỔNG TIỀN KHÁCH CẦN TRẢ", ForeColor = Color.FromArgb(253, 224, 71), Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(410, 22), AutoSize = true };
            lblTongThanhToanVal = new Label
            {
                Text = "0 đ",
                ForeColor = Color.FromArgb(253, 224, 71),
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                Location = new Point(408, 48),
                AutoSize = true
            };

            pnlTongKet.Controls.AddRange(new Control[]
            {
                lblT1, lblTienGioVal, lblT2, lblTienDVVal, lblT3, lblGiamGiaVal, lblT4, lblTongThanhToanVal
            });

            // Buttons
            pnlButtons = new Panel
            {
                Location = new Point(16, 622),
                Size = new Size(712, 46)
            };

            btnXacNhan = new Button
            {
                Text = "Xác nhận thanh toán",
                BackColor = ColorTranslator.FromHtml("#28A745"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Size = new Size(220, 40),
                Location = new Point(352, 2),
                Cursor = Cursors.Hand
            };
            btnXacNhan.FlatAppearance.BorderSize = 0;
            btnXacNhan.Click += btnXacNhan_Click;

            btnHuy = new Button
            {
                Text = "Hủy bỏ",
                BackColor = ColorTranslator.FromHtml("#6C757D"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(128, 40),
                Location = new Point(584, 2),
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };
            btnHuy.FlatAppearance.BorderSize = 0;

            pnlButtons.Controls.AddRange(new Control[] { btnXacNhan, btnHuy });

            Controls.AddRange(new Control[]
            {
                pnlHeader, grpThoiGian, grpDichVu, grpGiamGia, pnlTongKet, pnlButtons
            });

            CancelButton = btnHuy;
            Load += frmThanhToan_Load;
        }

        private Button CreatePresetBtn(string text, Point loc, decimal percent)
        {
            var btn = new Button
            {
                Text = text,
                Location = loc,
                Size = new Size(58, 28),
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.FromArgb(30, 41, 59),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Tag = percent
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += PresetDiscount_Click;
            return btn;
        }
    }
}
