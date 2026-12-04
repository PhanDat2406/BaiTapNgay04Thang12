#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace BilliardsClub.GUI
{
    partial class frmStatistics
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlHeader = null!;
        private Panel pnlFilter = null!;
        private DateTimePicker dtpTuNgay = null!;
        private DateTimePicker dtpDenNgay = null!;
        private ComboBox cboLoaiBan = null!;
        private Button btnThongKe = null!;
        private Button btnXuatDoanhThuCsv = null!;

        private TabControl tabReports = null!;
        private TabPage tpDoanhThu = null!;
        private TabPage tpDichVuTonKho = null!;

        // Tab 1 KPI labels
        private Label lblKpiTongDoanhThu = null!;
        private Label lblKpiTongDoanhThuSub = null!;
        private Label lblKpiTienGio = null!;
        private Label lblKpiTienGioSub = null!;
        private Label lblKpiTienDichVu = null!;
        private Label lblKpiTienDichVuSub = null!;
        private Label lblKpiSoLuot = null!;
        private Label lblKpiSoLuotSub = null!;

        // Tab 1 Charts & Grids
        private Chart chartDoanhThuNgay = null!;
        private Chart chartTyTrongLoaiBan = null!;
        private TabControl tabBangChiTiet = null!;
        private DataGridView dgvHieuSuatBan = null!;
        private DataGridView dgvDoanhThuNgay = null!;

        // Tab 2 Charts & Inventory Warning Grid
        private Chart chartTopDichVu = null!;
        private Chart chartKhungGio = null!;
        private Label lblCanhBaoTitle = null!;
        private Button btnXuatNhapHangCsv = null!;
        private TabControl tabBangTonKho = null!;
        private DataGridView dgvCanhBaoTonKho = null!;
        private DataGridView dgvTopDichVu = null!;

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

            Text = "Billiards Club Management System — Báo Cáo & Thống Kê Kinh Doanh (frmStatistics)";
            Size = new Size(1340, 840);
            MinimumSize = new Size(1180, 740);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 9.5F);

            // ==================== HEADER ====================
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.FromArgb(27, 54, 93),
                Padding = new Padding(16, 10, 16, 10)
            };
            pnlHeader.Controls.Add(new Label
            {
                Text = "BÁO CÁO && THỐNG KÊ HIỆU QUẢ KINH DOANH — BILLIARDS CLUB",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 14)
            });

            // ==================== FILTER BAR ====================
            pnlFilter = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.White,
                Padding = new Padding(14, 10, 14, 10)
            };

            pnlFilter.Controls.Add(new Label { Text = "Từ ngày:", AutoSize = true, Location = new Point(16, 18), ForeColor = Color.FromArgb(51, 65, 85), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) });
            dtpTuNgay = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Location = new Point(94, 14),
                Width = 132
            };

            pnlFilter.Controls.Add(new Label { Text = "Đến ngày:", AutoSize = true, Location = new Point(242, 18), ForeColor = Color.FromArgb(51, 65, 85), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) });
            dtpDenNgay = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Location = new Point(332, 14),
                Width = 132
            };

            pnlFilter.Controls.Add(new Label { Text = "Loại bàn:", AutoSize = true, Location = new Point(480, 18), ForeColor = Color.FromArgb(51, 65, 85), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) });
            cboLoaiBan = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(564, 14),
                Width = 172
            };

            btnThongKe = new Button
            {
                Text = "Thống kê",
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Size = new Size(132, 34),
                Location = new Point(756, 11),
                Cursor = Cursors.Hand
            };
            btnThongKe.FlatAppearance.BorderSize = 0;
            btnThongKe.Click += btnThongKe_Click;

            btnXuatDoanhThuCsv = new Button
            {
                Text = "Xuất báo cáo CSV",
                BackColor = ColorTranslator.FromHtml("#28A745"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Size = new Size(165, 34),
                Location = new Point(900, 11),
                Cursor = Cursors.Hand
            };
            btnXuatDoanhThuCsv.FlatAppearance.BorderSize = 0;
            btnXuatDoanhThuCsv.Click += btnXuatDoanhThuCsv_Click;

            pnlFilter.Controls.AddRange(new Control[]
            {
                dtpTuNgay, dtpDenNgay, cboLoaiBan, btnThongKe, btnXuatDoanhThuCsv
            });

            // ==================== MAIN TAB CONTROL ====================
            tabReports = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Padding = new Point(16, 6)
            };

            tpDoanhThu = new TabPage("  Cơ cấu Doanh thu & Hiệu suất Bàn  ")
            {
                BackColor = Color.FromArgb(241, 245, 249),
                Padding = new Padding(10)
            };

            tpDichVuTonKho = new TabPage("  Top Dịch vụ, Khung giờ vàng & Cảnh báo Tồn kho  ")
            {
                BackColor = Color.FromArgb(241, 245, 249),
                Padding = new Padding(10)
            };

            BuildTabDoanhThu();
            BuildTabDichVuTonKho();

            tabReports.TabPages.Add(tpDoanhThu);
            tabReports.TabPages.Add(tpDichVuTonKho);

            Controls.Add(tabReports);
            Controls.Add(pnlFilter);
            Controls.Add(pnlHeader);

            Load += frmStatistics_Load;
        }

        private void BuildTabDoanhThu()
        {
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.Transparent
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 54));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 46));

            // Row 0: 4 KPI Cards
            var kpiPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 8)
            };
            for (int i = 0; i < 4; i++)
                kpiPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            kpiPanel.Controls.Add(CreateKpiCard("TỔNG DOANH THU", Color.FromArgb(29, 78, 216), out lblKpiTongDoanhThu, out lblKpiTongDoanhThuSub), 0, 0);
            kpiPanel.Controls.Add(CreateKpiCard("DOANH THU TIỀN GIỜ", Color.FromArgb(21, 128, 61), out lblKpiTienGio, out lblKpiTienGioSub), 1, 0);
            kpiPanel.Controls.Add(CreateKpiCard("DOANH THU DỊCH VỤ", Color.FromArgb(194, 65, 12), out lblKpiTienDichVu, out lblKpiTienDichVuSub), 2, 0);
            kpiPanel.Controls.Add(CreateKpiCard("TỔNG LƯỢT KHÁCH (HÓA ĐƠN)", Color.FromArgb(109, 40, 217), out lblKpiSoLuot, out lblKpiSoLuotSub), 3, 0);

            // Row 1: 2 Charts (Stacked Column + Pie/Doughnut)
            var chartsPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 8)
            };
            chartsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 63));
            chartsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37));

            chartDoanhThuNgay = CreateStyledChart("BIỂU ĐỒ DOANH THU THEO NGÀY (TIỀN GIỜ VS. DỊCH VỤ)");
            chartTyTrongLoaiBan = CreateStyledChart("TỶ TRỌNG DOANH THU THEO LOẠI BÀN");

            chartsPanel.Controls.Add(WrapInCard(chartDoanhThuNgay, new Padding(0, 0, 6, 0)), 0, 0);
            chartsPanel.Controls.Add(WrapInCard(chartTyTrongLoaiBan, new Padding(6, 0, 0, 0)), 1, 0);

            // Row 2: Inner TabControl for Hiệu suất từng bàn & Doanh thu theo ngày
            tabBangChiTiet = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            var tpHieuSuat = new TabPage("Chi tiết hiệu suất khai thác từng bàn (dgvHieuSuatBan)") { BackColor = Color.White, Padding = new Padding(6) };
            dgvHieuSuatBan = CreateStyledGrid();
            dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã Bàn", DataPropertyName = "MaBan", FillWeight = 8, DefaultCellStyle = CenterStyle() });
            dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tên Bàn", DataPropertyName = "TenBan", FillWeight = 17 });
            dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Loại Bàn", DataPropertyName = "LoaiBan", FillWeight = 14 });
            dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Số Lượt Mở", DataPropertyName = "SoLuotMo", FillWeight = 11, DefaultCellStyle = CenterStyle() });
            dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tổng Giờ Chơi", DataPropertyName = "TongGioChoi", FillWeight = 12, DefaultCellStyle = new DataGridViewCellStyle { Format = "0.0 'giờ'", Alignment = DataGridViewContentAlignment.MiddleCenter } });
            dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Doanh Thu Giờ", DataPropertyName = "DoanhThuGio", FillWeight = 13, DefaultCellStyle = MoneyStyle() });
            dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Doanh Thu Dịch Vụ", DataPropertyName = "DoanhThuDichVu", FillWeight = 13, DefaultCellStyle = MoneyStyle() });
            dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tổng Cộng", DataPropertyName = "TongCong", FillWeight = 14, DefaultCellStyle = BoldMoneyStyle() });
            tpHieuSuat.Controls.Add(dgvHieuSuatBan);

            var tpTheoNgay = new TabPage("Bảng thống kê doanh thu chi tiết theo từng ngày") { BackColor = Color.White, Padding = new Padding(6) };
            dgvDoanhThuNgay = CreateStyledGrid();
            dgvDoanhThuNgay.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ngày", DataPropertyName = "Ngay", FillWeight = 15, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy", Alignment = DataGridViewContentAlignment.MiddleCenter } });
            dgvDoanhThuNgay.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Số Hóa Đơn", DataPropertyName = "SoHoaDon", FillWeight = 12, DefaultCellStyle = CenterStyle() });
            dgvDoanhThuNgay.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tiền Giờ Chơi", DataPropertyName = "TienGioChoi", FillWeight = 18, DefaultCellStyle = MoneyStyle() });
            dgvDoanhThuNgay.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tiền Dịch Vụ", DataPropertyName = "TienDichVu", FillWeight = 18, DefaultCellStyle = MoneyStyle() });
            dgvDoanhThuNgay.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Giảm Giá", DataPropertyName = "GiamGia", FillWeight = 15, DefaultCellStyle = MoneyStyle() });
            dgvDoanhThuNgay.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tổng Doanh Thu", DataPropertyName = "TongDoanhThu", FillWeight = 22, DefaultCellStyle = BoldMoneyStyle() });
            tpTheoNgay.Controls.Add(dgvDoanhThuNgay);

            tabBangChiTiet.TabPages.Add(tpHieuSuat);
            tabBangChiTiet.TabPages.Add(tpTheoNgay);

            mainLayout.Controls.Add(kpiPanel, 0, 0);
            mainLayout.Controls.Add(chartsPanel, 0, 1);
            mainLayout.Controls.Add(tabBangChiTiet, 0, 2);

            tpDoanhThu.Controls.Add(mainLayout);
        }

        private void BuildTabDichVuTonKho()
        {
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 54));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 46));

            // Row 0: 2 Charts (Top 5 Horizontal Bar + Khung Giờ Vàng Column)
            var chartsPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 8)
            };
            chartsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            chartsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            chartTopDichVu = CreateStyledChart("TOP 5 DỊCH VỤ & ĐỒ UỐNG BÁN CHẠY NHẤT");
            chartKhungGio = CreateStyledChart("PHÂN BỐ LƯỢT KHÁCH THEO KHUNG GIỜ TRONG NGÀY");

            chartsPanel.Controls.Add(WrapInCard(chartTopDichVu, new Padding(0, 0, 6, 0)), 0, 0);
            chartsPanel.Controls.Add(WrapInCard(chartKhungGio, new Padding(6, 0, 0, 0)), 1, 0);

            // Row 1: Cảnh báo tồn kho + nút Xuất báo cáo nhập hàng (CSV)
            var pnlBottom = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(8)
            };

            var pnlWarnBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 42,
                BackColor = Color.FromArgb(254, 242, 242),
                Padding = new Padding(10, 4, 10, 4)
            };

            lblCanhBaoTitle = new Label
            {
                Text = "⚠ DANH SÁCH CẢNH BÁO TỒN KHO DƯỚI ĐỊNH MỨC (Đồ ăn & Đồ uống có TonKho <= 10)",
                ForeColor = Color.FromArgb(185, 28, 28),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(10, 11)
            };

            btnXuatNhapHangCsv = new Button
            {
                Text = "Xuất báo cáo nhập hàng (CSV)",
                BackColor = ColorTranslator.FromHtml("#DC3545"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Size = new Size(258, 32),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(pnlWarnBar.Width - 268, 5),
                Cursor = Cursors.Hand
            };
            btnXuatNhapHangCsv.FlatAppearance.BorderSize = 0;
            btnXuatNhapHangCsv.Click += btnXuatNhapHangCsv_Click;

            pnlWarnBar.Controls.AddRange(new Control[] { lblCanhBaoTitle, btnXuatNhapHangCsv });

            tabBangTonKho = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            var tpCanhBao = new TabPage("Cảnh báo sắp hết hàng (dgvCanhBaoTonKho)") { BackColor = Color.White, Padding = new Padding(4) };
            dgvCanhBaoTonKho = CreateStyledGrid();
            dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCbMaDV", HeaderText = "Mã DV", DataPropertyName = "MaDV", FillWeight = 9, DefaultCellStyle = CenterStyle() });
            dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCbTenDV", HeaderText = "Tên Dịch Vụ / Mặt Hàng", DataPropertyName = "TenDV", FillWeight = 26 });
            dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCbLoaiDV", HeaderText = "Nhóm Hàng", DataPropertyName = "LoaiDV", FillWeight = 14, DefaultCellStyle = CenterStyle() });
            dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCbDonGia", HeaderText = "Đơn Giá Bán", DataPropertyName = "DonGia", FillWeight = 14, DefaultCellStyle = MoneyStyle() });
            dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCbTonKho", HeaderText = "Tồn Kho Hiện Tại", DataPropertyName = "TonKho", FillWeight = 13, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) } });
            dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCbDinhMuc", HeaderText = "Định Mức", DataPropertyName = "DinhMucToiThieu", FillWeight = 11, DefaultCellStyle = CenterStyle() });
            dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCbTrangThai", HeaderText = "Trạng Thái Cảnh Báo", DataPropertyName = "TrangThaiCanhBao", FillWeight = 22, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 9F, FontStyle.Bold) } });
            dgvCanhBaoTonKho.CellFormatting += dgvCanhBaoTonKho_CellFormatting;
            tpCanhBao.Controls.Add(dgvCanhBaoTonKho);

            var tpTop5 = new TabPage("Bảng chi tiết Top 5 dịch vụ bán chạy") { BackColor = Color.White, Padding = new Padding(4) };
            dgvTopDichVu = CreateStyledGrid();
            dgvTopDichVu.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã DV", DataPropertyName = "MaDV", FillWeight = 10, DefaultCellStyle = CenterStyle() });
            dgvTopDichVu.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tên Dịch Vụ", DataPropertyName = "TenDV", FillWeight = 34 });
            dgvTopDichVu.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Loại Dịch Vụ", DataPropertyName = "LoaiDV", FillWeight = 18, DefaultCellStyle = CenterStyle() });
            dgvTopDichVu.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tổng Số Lượng Bán", DataPropertyName = "TongSoLuong", FillWeight = 16, DefaultCellStyle = CenterStyle() });
            dgvTopDichVu.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tổng Doanh Thu", DataPropertyName = "TongDoanhThu", FillWeight = 22, DefaultCellStyle = BoldMoneyStyle() });
            tpTop5.Controls.Add(dgvTopDichVu);

            tabBangTonKho.TabPages.Add(tpCanhBao);
            tabBangTonKho.TabPages.Add(tpTop5);

            pnlBottom.Controls.Add(tabBangTonKho);
            pnlBottom.Controls.Add(pnlWarnBar);

            mainLayout.Controls.Add(chartsPanel, 0, 0);
            mainLayout.Controls.Add(pnlBottom, 0, 1);

            tpDichVuTonKho.Controls.Add(mainLayout);
        }

        private static Panel CreateKpiCard(string title, Color accentColor, out Label lblValue, out Label lblSub)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(4, 2, 4, 2)
            };

            var accentBar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 6,
                BackColor = accentColor
            };

            var lblTitle = new Label
            {
                Text = title,
                ForeColor = Color.FromArgb(100, 116, 139),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 10)
            };

            lblValue = new Label
            {
                Text = "0 đ",
                ForeColor = accentColor,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(18, 32)
            };

            lblSub = new Label
            {
                Text = "",
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(20, 68)
            };

            card.Controls.AddRange(new Control[] { lblTitle, lblValue, lblSub, accentBar });
            accentBar.SendToBack();
            return card;
        }

        private static Panel WrapInCard(Control inner, Padding margin)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(8),
                Margin = margin
            };
            inner.Dock = DockStyle.Fill;
            panel.Controls.Add(inner);
            return panel;
        }

        private static Chart CreateStyledChart(string titleText)
        {
            var chart = new Chart
            {
                BackColor = Color.White,
                AntiAliasing = AntiAliasingStyles.All,
                TextAntiAliasingQuality = TextAntiAliasingQuality.High
            };

            var area = new ChartArea("MainArea")
            {
                BackColor = Color.White
            };
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            area.AxisX.LineColor = Color.FromArgb(148, 163, 184);
            area.AxisY.LineColor = Color.FromArgb(148, 163, 184);
            chart.ChartAreas.Add(area);

            var title = new Title(titleText)
            {
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Alignment = ContentAlignment.TopLeft
            };
            chart.Titles.Add(title);

            var legend = new Legend("MainLegend")
            {
                Docking = Docking.Bottom,
                Alignment = StringAlignment.Center,
                Font = new Font("Segoe UI", 8.5F)
            };
            chart.Legends.Add(legend);

            return chart;
        }

        private static DataGridView CreateStyledGrid()
        {
            var dgv = new DataGridView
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
                Font = new Font("Segoe UI", 9F)
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 138);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 32;
            dgv.RowTemplate.Height = 28;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            return dgv;
        }

        private static DataGridViewCellStyle CenterStyle() =>
            new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter };

        private static DataGridViewCellStyle MoneyStyle() =>
            new DataGridViewCellStyle { Format = "#,##0 'đ'", Alignment = DataGridViewContentAlignment.MiddleRight };

        private static DataGridViewCellStyle BoldMoneyStyle() =>
            new DataGridViewCellStyle
            {
                Format = "#,##0 'đ'",
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42)
            };
    }
}
