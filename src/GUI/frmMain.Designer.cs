#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BilliardsClub.GUI
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlHeader = null!;
        private Label lblAppTitle = null!;
        private Label lblAppSubtitle = null!;
        private Button btnQuanLyMenu = null!;
        private Button btnThongKe = null!;
        private Button btnLamMoi = null!;

        private SplitContainer splitMain = null!;

        // Left: Sơ đồ bàn trực quan
        private Panel pnlLeftTop = null!;
        private Label lblSoDoTitle = null!;
        private ComboBox cboLocLoaiBan = null!;
        private Label lblLegendTrong = null!;
        private Label lblLegendDangChoi = null!;
        private Label lblLegendBaoTri = null!;
        private FlowLayoutPanel flpBanBida = null!;

        // Right: Chi tiết bàn, thao tác & Gọi dịch vụ
        private Panel pnlTableInfo = null!;
        private Label lblSelectedBan = null!;
        private Label lblSelectedMeta = null!;
        private Label lblSelectedStatusBadge = null!;
        private Label lblGioBatDauValue = null!;
        private Label lblThoiGianChoiValue = null!;

        private Panel pnlTableActions = null!;
        private Button btnMoBan = null!;
        private Button btnThanhToan = null!;
        private Button btnBaoTri = null!;
        private Label lblChuyenBan = null!;
        private ComboBox cboBanDich = null!;
        private Button btnChuyenBan = null!;

        private GroupBox grpGoiDichVu = null!;
        private Panel pnlOrderAdd = null!;
        private Label lblChonMon = null!;
        private ComboBox cboMenuDichVu = null!;
        private Label lblSoLuong = null!;
        private NumericUpDown nudSoLuong = null!;
        private Button btnThemMon = null!;
        private DataGridView dgvChiTietHoaDon = null!;
        private Panel pnlOrderRowActions = null!;
        private Button btnGiamSL = null!;
        private Button btnTangSL = null!;
        private Button btnXoaMon = null!;

        private Panel pnlSummary = null!;
        private Label lblTienGioTamTinhTitle = null!;
        private Label lblTienGioTamTinh = null!;
        private Label lblTienDichVuTitle = null!;
        private Label lblTienDichVu = null!;
        private Label lblTongTamTinhTitle = null!;
        private Label lblTongTamTinh = null!;

        private StatusStrip statusStrip = null!;
        private ToolStripStatusLabel tsslConnection = null!;
        private ToolStripStatusLabel tsslSummary = null!;
        private ToolStripStatusLabel tsslClock = null!;

        private System.Windows.Forms.Timer tmrRealtime = null!;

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

            Text = "Billiards Club Management System — Quản lý Bàn Bida & Dịch vụ";
            Size = new Size(1340, 820);
            MinimumSize = new Size(1180, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            // ==================== HEADER ====================
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.FromArgb(27, 54, 93),
                Padding = new Padding(16, 8, 16, 8)
            };

            lblAppTitle = new Label
            {
                Text = "BILLIARDS CLUB MANAGEMENT SYSTEM",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 8)
            };

            lblAppSubtitle = new Label
            {
                Text = "Sơ đồ bàn bida trực quan thời gian thực  •  Gọi dịch vụ && Thanh toán SqlTransaction",
                ForeColor = Color.FromArgb(191, 219, 254),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(18, 36)
            };

            btnLamMoi = CreateHeaderButton("Làm mới", Color.FromArgb(71, 85, 105), 110);
            btnLamMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoi.Location = new Point(pnlHeader.Width - 126, 13);
            btnLamMoi.Click += btnLamMoi_Click;

            btnQuanLyMenu = CreateHeaderButton("Quản lý Menu && Kho", Color.FromArgb(14, 116, 144), 198);
            btnQuanLyMenu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnQuanLyMenu.Location = new Point(pnlHeader.Width - 334, 13);
            btnQuanLyMenu.Click += btnQuanLyMenu_Click;

            btnThongKe = CreateHeaderButton("Báo cáo && Thống kê", Color.FromArgb(217, 119, 6), 192);
            btnThongKe.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThongKe.Location = new Point(pnlHeader.Width - 536, 13);
            btnThongKe.Click += btnThongKe_Click;

            pnlHeader.Controls.AddRange(new Control[] { lblAppTitle, lblAppSubtitle, btnThongKe, btnQuanLyMenu, btnLamMoi });

            // ==================== STATUS STRIP ====================
            statusStrip = new StatusStrip
            {
                BackColor = Color.White,
                SizingGrip = false
            };
            tsslConnection = new ToolStripStatusLabel("Đang kiểm tra kết nối...") { ForeColor = Color.FromArgb(22, 101, 52) };
            tsslSummary = new ToolStripStatusLabel(" | ") { Spring = true, TextAlign = ContentAlignment.MiddleCenter };
            tsslClock = new ToolStripStatusLabel(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")) { ForeColor = Color.FromArgb(51, 65, 85) };
            statusStrip.Items.AddRange(new ToolStripItem[] { tsslConnection, tsslSummary, tsslClock });

            // ==================== MAIN SPLIT ====================
            splitMain = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterWidth = 6,
                BackColor = Color.FromArgb(226, 232, 240)
            };

            // -------------------- LEFT PANEL: VISUAL TABLE GRID --------------------
            splitMain.Panel1.BackColor = Color.FromArgb(248, 250, 252);
            splitMain.Panel1.Padding = new Padding(12);

            pnlLeftTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 82,
                BackColor = Color.White,
                Padding = new Padding(12, 8, 12, 8)
            };

            lblSoDoTitle = new Label
            {
                Text = "SƠ ĐỒ BÀN BIDA TRỰC QUAN",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                AutoSize = true,
                Location = new Point(12, 10)
            };

            var lblLoc = new Label
            {
                Text = "Loại bàn:",
                AutoSize = true,
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(435, 12)
            };

            cboLocLoaiBan = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 170,
                Location = new Point(500, 8),
                Font = new Font("Segoe UI", 9.5F)
            };
            cboLocLoaiBan.SelectedIndexChanged += cboLocLoaiBan_SelectedIndexChanged;

            lblLegendTrong = CreateLegendChip("Trống (0)", ColorTranslator.FromHtml("#28A745"), new Point(12, 44));
            lblLegendDangChoi = CreateLegendChip("Đang chơi (0)", ColorTranslator.FromHtml("#DC3545"), new Point(148, 44));
            lblLegendBaoTri = CreateLegendChip("Bảo trì (0)", ColorTranslator.FromHtml("#6C757D"), new Point(306, 44));

            pnlLeftTop.Controls.AddRange(new Control[]
            {
                lblSoDoTitle, lblLoc, cboLocLoaiBan,
                lblLegendTrong, lblLegendDangChoi, lblLegendBaoTri
            });

            flpBanBida = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(241, 245, 249),
                Padding = new Padding(8, 12, 8, 12),
                WrapContents = true
            };

            splitMain.Panel1.Controls.Add(flpBanBida);
            splitMain.Panel1.Controls.Add(pnlLeftTop);

            // -------------------- RIGHT PANEL: CONTROLS & ORDER --------------------
            splitMain.Panel2.BackColor = Color.FromArgb(248, 250, 252);
            splitMain.Panel2.Padding = new Padding(10, 12, 12, 12);

            // 1. Selected Table Info Card
            pnlTableInfo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 114,
                BackColor = Color.White,
                Padding = new Padding(14, 10, 14, 10)
            };

            lblSelectedBan = new Label
            {
                Text = "Chưa chọn bàn",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                AutoSize = true,
                Location = new Point(14, 8)
            };

            lblSelectedStatusBadge = new Label
            {
                Text = "TRỐNG",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = ColorTranslator.FromHtml("#6C757D"),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(108, 26),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(pnlTableInfo.Width - 122, 10)
            };

            lblSelectedMeta = new Label
            {
                Text = "Chọn một bàn từ sơ đồ bên trái để xem thông tin và thao tác",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(100, 116, 139),
                AutoSize = true,
                Location = new Point(14, 38)
            };

            lblGioBatDauValue = new Label
            {
                Text = "Giờ bắt đầu: --:--",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(51, 65, 85),
                AutoSize = true,
                Location = new Point(14, 64)
            };

            lblThoiGianChoiValue = new Label
            {
                Text = "Thời gian chơi: 00:00:00",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#DC3545"),
                AutoSize = true,
                Location = new Point(14, 86)
            };

            pnlTableInfo.Controls.AddRange(new Control[]
            {
                lblSelectedBan, lblSelectedStatusBadge, lblSelectedMeta,
                lblGioBatDauValue, lblThoiGianChoiValue
            });

            // 2. Table Actions (Mở bàn, Thanh toán, Bảo trì, Chuyển bàn)
            pnlTableActions = new Panel
            {
                Dock = DockStyle.Top,
                Height = 96,
                BackColor = Color.FromArgb(241, 245, 249),
                Padding = new Padding(0, 8, 0, 8)
            };

            btnMoBan = CreateActionButton("Mở bàn", ColorTranslator.FromHtml("#28A745"), new Point(0, 8), new Size(145, 38));
            btnMoBan.Click += btnMoBan_Click;

            btnThanhToan = CreateActionButton("Thanh toán", ColorTranslator.FromHtml("#DC3545"), new Point(155, 8), new Size(155, 38));
            btnThanhToan.Click += btnThanhToan_Click;

            btnBaoTri = CreateActionButton("Bảo trì", ColorTranslator.FromHtml("#6C757D"), new Point(320, 8), new Size(135, 38));
            btnBaoTri.Click += btnBaoTri_Click;

            lblChuyenBan = new Label
            {
                Text = "Chuyển sang bàn trống:",
                AutoSize = true,
                ForeColor = Color.FromArgb(51, 65, 85),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(2, 60)
            };

            cboBanDich = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(188, 56),
                Width = 178,
                Font = new Font("Segoe UI", 9F)
            };

            btnChuyenBan = CreateActionButton("Chuyển bàn", Color.FromArgb(37, 99, 235), new Point(374, 54), new Size(108, 30));
            btnChuyenBan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnChuyenBan.Click += btnChuyenBan_Click;

            pnlTableActions.Controls.AddRange(new Control[]
            {
                btnMoBan, btnThanhToan, btnBaoTri,
                lblChuyenBan, cboBanDich, btnChuyenBan
            });

            // 3. Summary Footer (dock bottom)
            pnlSummary = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 104,
                BackColor = Color.FromArgb(27, 54, 93),
                Padding = new Padding(14, 10, 14, 10)
            };

            lblTienGioTamTinhTitle = new Label
            {
                Text = "Tiền giờ tạm tính (block 15p):",
                ForeColor = Color.FromArgb(203, 213, 225),
                AutoSize = true,
                Location = new Point(14, 10)
            };
            lblTienGioTamTinh = new Label
            {
                Text = "0 đ",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(350, 10)
            };

            lblTienDichVuTitle = new Label
            {
                Text = "Tiền đồ uống && dịch vụ:",
                ForeColor = Color.FromArgb(203, 213, 225),
                AutoSize = true,
                Location = new Point(14, 36)
            };
            lblTienDichVu = new Label
            {
                Text = "0 đ",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(350, 36)
            };

            lblTongTamTinhTitle = new Label
            {
                Text = "TỔNG TẠM TÍNH:",
                ForeColor = Color.FromArgb(253, 224, 71),
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(14, 66)
            };
            lblTongTamTinh = new Label
            {
                Text = "0 đ",
                ForeColor = Color.FromArgb(253, 224, 71),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(330, 62)
            };

            pnlSummary.Controls.AddRange(new Control[]
            {
                lblTienGioTamTinhTitle, lblTienGioTamTinh,
                lblTienDichVuTitle, lblTienDichVu,
                lblTongTamTinhTitle, lblTongTamTinh
            });

            // 4. Order Services GroupBox (Fill middle)
            grpGoiDichVu = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "  GỌI ĐỒ UỐNG / ĐỒ ĂN / THUÊ PHỤ KIỆN (HÓA ĐƠN HIỆN TẠI)  ",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                BackColor = Color.White,
                Padding = new Padding(10, 8, 10, 8)
            };

            pnlOrderAdd = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.White,
                Padding = new Padding(0, 2, 0, 4)
            };

            var tblOrderAdd = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                BackColor = Color.White
            };
            tblOrderAdd.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tblOrderAdd.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68));
            tblOrderAdd.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118));
            tblOrderAdd.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            tblOrderAdd.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));

            lblChonMon = new Label
            {
                Text = "Dịch vụ / Món:",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                AutoSize = true,
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom,
                Margin = new Padding(0, 0, 0, 2)
            };

            cboMenuDichVu = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 3, 6, 0)
            };

            lblSoLuong = new Label
            {
                Text = "SL:",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                AutoSize = true,
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom,
                Margin = new Padding(2, 0, 0, 2)
            };

            nudSoLuong = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 99,
                Value = 1,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Dock = DockStyle.Fill,
                Margin = new Padding(2, 3, 6, 0)
            };

            btnThemMon = CreateActionButton("+ Thêm món", Color.FromArgb(13, 148, 136), Point.Empty, new Size(112, 30));
            btnThemMon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThemMon.Dock = DockStyle.Fill;
            btnThemMon.Margin = new Padding(2, 2, 0, 2);
            btnThemMon.Click += btnThemMon_Click;

            tblOrderAdd.Controls.Add(lblChonMon, 0, 0);
            tblOrderAdd.Controls.Add(lblSoLuong, 1, 0);
            tblOrderAdd.Controls.Add(cboMenuDichVu, 0, 1);
            tblOrderAdd.Controls.Add(nudSoLuong, 1, 1);
            tblOrderAdd.Controls.Add(btnThemMon, 2, 1);
            pnlOrderAdd.Controls.Add(tblOrderAdd);

            pnlOrderRowActions = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = Color.White,
                Padding = new Padding(0, 6, 0, 2)
            };

            btnGiamSL = CreateActionButton("- Giảm 1", Color.FromArgb(245, 158, 11), new Point(0, 6), new Size(92, 30));
            btnGiamSL.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGiamSL.Click += btnGiamSL_Click;

            btnTangSL = CreateActionButton("+ Tăng 1", Color.FromArgb(14, 165, 233), new Point(100, 6), new Size(92, 30));
            btnTangSL.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTangSL.Click += btnTangSL_Click;

            btnXoaMon = CreateActionButton("Xóa món", Color.FromArgb(220, 38, 38), new Point(200, 6), new Size(96, 30));
            btnXoaMon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoaMon.Click += btnXoaMon_Click;

            pnlOrderRowActions.Controls.AddRange(new Control[] { btnGiamSL, btnTangSL, btnXoaMon });

            dgvChiTietHoaDon = new DataGridView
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
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
            };
            dgvChiTietHoaDon.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 138);
            dgvChiTietHoaDon.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvChiTietHoaDon.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvChiTietHoaDon.ColumnHeadersHeight = 32;
            dgvChiTietHoaDon.RowTemplate.Height = 30;
            dgvChiTietHoaDon.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            dgvChiTietHoaDon.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaDV",
                HeaderText = "Mã",
                DataPropertyName = "MaDV",
                Visible = false
            });
            dgvChiTietHoaDon.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTenDV",
                HeaderText = "Tên dịch vụ",
                DataPropertyName = "TenDV",
                FillWeight = 40
            });
            dgvChiTietHoaDon.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colLoaiDV",
                HeaderText = "Loại",
                DataPropertyName = "LoaiDV",
                FillWeight = 18
            });
            dgvChiTietHoaDon.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSoLuong",
                HeaderText = "SL",
                DataPropertyName = "SoLuong",
                FillWeight = 10,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvChiTietHoaDon.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDonGia",
                HeaderText = "Đơn giá",
                DataPropertyName = "DonGia",
                FillWeight = 16,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvChiTietHoaDon.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colThanhTien",
                HeaderText = "Thành tiền",
                DataPropertyName = "ThanhTien",
                FillWeight = 18,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
                }
            });

            grpGoiDichVu.Controls.Add(dgvChiTietHoaDon);
            grpGoiDichVu.Controls.Add(pnlOrderRowActions);
            grpGoiDichVu.Controls.Add(pnlOrderAdd);

            splitMain.Panel2.Controls.Add(grpGoiDichVu);
            splitMain.Panel2.Controls.Add(pnlSummary);
            splitMain.Panel2.Controls.Add(pnlTableActions);
            splitMain.Panel2.Controls.Add(pnlTableInfo);

            // ==================== TIMER ====================
            tmrRealtime = new System.Windows.Forms.Timer(components)
            {
                Interval = 1000
            };
            tmrRealtime.Tick += tmrRealtime_Tick;

            Controls.Add(splitMain);
            Controls.Add(pnlHeader);
            Controls.Add(statusStrip);

            Load += frmMain_Load;
            Resize += frmMain_Resize;
        }

        private static Button CreateHeaderButton(string text, Color backColor, int width)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, 38),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private static Button CreateActionButton(string text, Color backColor, Point location, Size size)
        {
            var btn = new Button
            {
                Text = text,
                Location = location,
                Size = size,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private static Label CreateLegendChip(string text, Color backColor, Point location)
        {
            return new Label
            {
                Text = text,
                BackColor = backColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(128, 26),
                Location = location
            };
        }
    }
}
