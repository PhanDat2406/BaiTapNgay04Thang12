using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using BilliardsClub.BUS;

namespace BilliardsClub.GUI
{
    public partial class frmStatistics : Form
    {
        private readonly ThongKeBUS _thongKeBUS = new ThongKeBUS();
        private readonly BanBidaBUS _banBUS = new BanBidaBUS();

        private DataTable _dtHieuSuatBan = new DataTable();
        private DataTable _dtDoanhThuNgay = new DataTable();
        private DataTable _dtCanhBaoTonKho = new DataTable();

        public frmStatistics()
        {
            InitializeComponent();
        }

        private void frmStatistics_Load(object? sender, EventArgs e)
        {
            dtpDenNgay.Value = DateTime.Today;
            dtpTuNgay.Value = DateTime.Today.AddDays(-6);

            cboLoaiBan.Items.Clear();
            cboLoaiBan.Items.Add("Tất cả bàn");
            foreach (string loai in _banBUS.LayDanhSachLoaiBan())
            {
                cboLoaiBan.Items.Add(loai);
            }
            cboLoaiBan.SelectedIndex = 0;

            LoadAllReports();
        }

        private void btnThongKe_Click(object? sender, EventArgs e)
        {
            LoadAllReports();
        }

        private void LoadAllReports()
        {
            try
            {
                DateTime tuNgay = dtpTuNgay.Value.Date;
                DateTime denNgay = dtpDenNgay.Value.Date;
                string? loaiBan = cboLoaiBan.SelectedItem?.ToString();

                // 3.1. KPI tổng quan
                DataTable dtKpi = _thongKeBUS.LayTongQuanKPI(tuNgay, denNgay, loaiBan);
                BindKpiCards(dtKpi);

                // 3.1. Doanh thu theo ngày (Chart + Grid)
                _dtDoanhThuNgay = _thongKeBUS.LayDoanhThuTheoNgay(tuNgay, denNgay, loaiBan);
                dgvDoanhThuNgay.DataSource = _dtDoanhThuNgay;
                RenderChartDoanhThuTheoNgay(_dtDoanhThuNgay);

                // 3.1 & 3.2. Tỷ trọng doanh thu theo loại bàn (Pie/Doughnut)
                DataTable dtLoaiBan = _thongKeBUS.LayDoanhThuTheoLoaiBan(tuNgay, denNgay);
                RenderChartTyTrongLoaiBan(dtLoaiBan);

                // 3.2. Hiệu suất khai thác từng bàn
                _dtHieuSuatBan = _thongKeBUS.LayHieuSuatTungBan(tuNgay, denNgay, loaiBan);
                dgvHieuSuatBan.DataSource = _dtHieuSuatBan;

                // 3.2. Khung giờ vàng (Sáng / Chiều / Tối)
                DataTable dtKhungGio = _thongKeBUS.LayThongKeKhungGio(tuNgay, denNgay, loaiBan);
                RenderChartKhungGio(dtKhungGio);

                // 3.3. Top 5 dịch vụ bán chạy
                DataTable dtTop5 = _thongKeBUS.LayTop5DichVuBanChay(tuNgay, denNgay, loaiBan);
                dgvTopDichVu.DataSource = dtTop5;
                RenderChartTop5DichVu(dtTop5);

                // 3.3. Danh sách cảnh báo tồn kho <= 10 (Đồ ăn, Đồ uống)
                _dtCanhBaoTonKho = _thongKeBUS.LayDanhSachCanhBaoTonKho(10);
                dgvCanhBaoTonKho.DataSource = _dtCanhBaoTonKho;
                lblCanhBaoTitle.Text = $"⚠ DANH SÁCH CẢNH BÁO TỒN KHO DƯỚI ĐỊNH MỨC (TonKho <= 10) — Hiện có {_dtCanhBaoTonKho.Rows.Count} mặt hàng cần nhập";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tải báo cáo thống kê", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BindKpiCards(DataTable dtKpi)
        {
            if (dtKpi.Rows.Count == 0) return;

            DataRow r = dtKpi.Rows[0];
            int soLuot = Convert.ToInt32(r["SoLuotKhach"]);
            decimal tienGio = Convert.ToDecimal(r["TongTienGio"]);
            decimal tienDV = Convert.ToDecimal(r["TongTienDichVu"]);
            decimal giamGia = Convert.ToDecimal(r["TongGiamGia"]);
            decimal tongDT = Convert.ToDecimal(r["TongDoanhThu"]);

            decimal tongTruocGiam = tienGio + tienDV;
            double pctGio = tongTruocGiam > 0 ? (double)(tienGio * 100m / tongTruocGiam) : 0;
            double pctDV = tongTruocGiam > 0 ? (double)(tienDV * 100m / tongTruocGiam) : 0;
            decimal tbHoaDon = soLuot > 0 ? Math.Round(tongDT / soLuot, 0) : 0;

            lblKpiTongDoanhThu.Text = $"{tongDT:N0} đ";
            lblKpiTongDoanhThuSub.Text = $"Đã trừ khuyến mãi: {giamGia:N0} đ";

            lblKpiTienGio.Text = $"{tienGio:N0} đ";
            lblKpiTienGioSub.Text = $"Chiếm {pctGio:0.0}% cơ cấu doanh thu";

            lblKpiTienDichVu.Text = $"{tienDV:N0} đ";
            lblKpiTienDichVuSub.Text = $"Chiếm {pctDV:0.0}% cơ cấu doanh thu";

            lblKpiSoLuot.Text = $"{soLuot:N0} Hóa đơn";
            lblKpiSoLuotSub.Text = $"Trung bình: {tbHoaDon:N0} đ / hóa đơn";
        }

        private void RenderChartDoanhThuTheoNgay(DataTable dt)
        {
            chartDoanhThuNgay.Series.Clear();
            var area = chartDoanhThuNgay.ChartAreas["MainArea"];
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.Title = "Nghìn VNĐ";
            area.AxisY.TitleFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            area.AxisY.LabelStyle.Format = "N0";

            var sGio = new Series("Tiền giờ chơi")
            {
                ChartType = SeriesChartType.StackedColumn,
                Color = Color.FromArgb(59, 130, 246),
                IsValueShownAsLabel = false,
                IsXValueIndexed = true
            };
            sGio["PointWidth"] = "0.55";

            var sDV = new Series("Tiền dịch vụ & đồ uống")
            {
                ChartType = SeriesChartType.StackedColumn,
                Color = Color.FromArgb(249, 115, 22),
                IsValueShownAsLabel = true,
                IsXValueIndexed = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                LabelForeColor = Color.FromArgb(30, 41, 59)
            };
            sDV["PointWidth"] = "0.55";
            sDV["LabelStyle"] = "Top";

            int xIdx = 1;
            foreach (DataRow row in dt.Rows)
            {
                DateTime ngay = Convert.ToDateTime(row["Ngay"]);
                double gioK = Convert.ToDouble(row["TienGioChoi"]) / 1000.0;
                double dvK = Convert.ToDouble(row["TienDichVu"]) / 1000.0;
                double tongK = gioK + dvK;

                string labelNgay = ngay.ToString("dd/MM");
                int p1 = sGio.Points.AddXY(xIdx, gioK);
                sGio.Points[p1].AxisLabel = labelNgay;

                int p2 = sDV.Points.AddXY(xIdx, dvK);
                sDV.Points[p2].AxisLabel = labelNgay;
                sDV.Points[p2].Label = $"{tongK:N0}k";
                sDV.Points[p2].ToolTip = $"Ngày {ngay:dd/MM/yyyy}\nTiền giờ: {gioK * 1000:N0}đ\nDịch vụ: {dvK * 1000:N0}đ";
                xIdx++;
            }

            chartDoanhThuNgay.Series.Add(sGio);
            chartDoanhThuNgay.Series.Add(sDV);
        }

        private void RenderChartTyTrongLoaiBan(DataTable dt)
        {
            chartTyTrongLoaiBan.Series.Clear();
            var sPie = new Series("Tỷ trọng loại bàn")
            {
                ChartType = SeriesChartType.Doughnut,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                IsValueShownAsLabel = true
            };
            sPie["DoughnutRadius"] = "45";
            sPie["PieLabelStyle"] = "Outside";
            sPie["PieLineColor"] = "Gray";

            Color[] palette =
            {
                Color.FromArgb(59, 130, 246),
                Color.FromArgb(34, 197, 94),
                Color.FromArgb(245, 158, 11),
                Color.FromArgb(139, 92, 246)
            };

            int colorIdx = 0;
            foreach (DataRow row in dt.Rows)
            {
                string loaiBan = row["LoaiBan"].ToString() ?? "";
                double doanhThu = Convert.ToDouble(row["TongDoanhThu"]);
                int soLuot = Convert.ToInt32(row["SoLuotMo"]);

                int idx = sPie.Points.AddXY(loaiBan, doanhThu);
                var pt = sPie.Points[idx];
                pt.Color = palette[colorIdx % palette.Length];
                pt.Label = "#PERCENT{P1}";
                pt.LegendText = $"{loaiBan} ({soLuot} lượt)";
                pt.ToolTip = $"{loaiBan}: {doanhThu:N0} đ ({soLuot} hóa đơn)";
                colorIdx++;
            }

            chartTyTrongLoaiBan.Series.Add(sPie);
        }

        private void RenderChartTop5DichVu(DataTable dt)
        {
            chartTopDichVu.Series.Clear();
            chartTopDichVu.Legends["MainLegend"].Enabled = false;

            var area = chartTopDichVu.ChartAreas["MainArea"];
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.IsReversed = true;
            area.AxisY.Title = "Số lượng bán ra";
            area.AxisY.TitleFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            var sBar = new Series("Top 5 Dịch vụ")
            {
                ChartType = SeriesChartType.Bar,
                IsValueShownAsLabel = true,
                IsXValueIndexed = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
            };
            sBar["PointWidth"] = "0.6";
            area.AxisY.Maximum = double.NaN;

            Color[] palette =
            {
                Color.FromArgb(225, 29, 72),
                Color.FromArgb(249, 115, 22),
                Color.FromArgb(59, 130, 246),
                Color.FromArgb(14, 165, 233),
                Color.FromArgb(100, 116, 139)
            };

            int i = 0;
            foreach (DataRow row in dt.Rows)
            {
                string ten = row["TenDV"].ToString() ?? "";
                int sl = Convert.ToInt32(row["TongSoLuong"]);
                decimal doanhThu = Convert.ToDecimal(row["TongDoanhThu"]);

                int idx = sBar.Points.AddXY(i + 1, sl);
                var pt = sBar.Points[idx];
                pt.AxisLabel = ten;
                pt.Color = palette[i % palette.Length];
                pt.Label = $"{sl} ({doanhThu / 1000m:N0}k)";
                pt.ToolTip = $"{ten}\nSố lượng bán: {sl}\nDoanh thu: {doanhThu:N0} đ";
                i++;
            }

            chartTopDichVu.Series.Add(sBar);
        }

        private void RenderChartKhungGio(DataTable dt)
        {
            chartKhungGio.Series.Clear();
            chartKhungGio.Legends["MainLegend"].Enabled = false;

            var area = chartKhungGio.ChartAreas["MainArea"];
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.Title = "Số lượt mở bàn (Hóa đơn)";
            area.AxisY.TitleFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            var sCol = new Series("Khung giờ")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                IsXValueIndexed = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            sCol["PointWidth"] = "0.52";

            int maxCount = 0;
            foreach (DataRow row in dt.Rows)
            {
                int c = Convert.ToInt32(row["SoHoaDon"]);
                if (c > maxCount) maxCount = c;
            }

            Color[] slotColors =
            {
                Color.FromArgb(100, 116, 139), // Sáng
                Color.FromArgb(59, 130, 246),  // Chiều
                Color.FromArgb(220, 38, 38)    // Tối (giờ vàng)
            };

            int i = 0;
            foreach (DataRow row in dt.Rows)
            {
                string khung = row["KhungGio"].ToString() ?? "";
                int soHD = Convert.ToInt32(row["SoHoaDon"]);
                decimal doanhThu = Convert.ToDecimal(row["DoanhThu"]);

                int idx = sCol.Points.AddXY(i + 1, soHD);
                var pt = sCol.Points[idx];
                pt.AxisLabel = khung;
                pt.Color = (soHD == maxCount && maxCount > 0)
                    ? Color.FromArgb(220, 38, 38)
                    : slotColors[i % slotColors.Length];
                pt.Label = $"{soHD} lượt";
                pt.ToolTip = $"{khung}\nSố hóa đơn: {soHD}\nDoanh thu: {doanhThu:N0} đ";
                i++;
            }

            chartKhungGio.Series.Add(sCol);
        }

        /// <summary>
        /// 3.3. Tô màu đỏ nổi bật dòng tồn kho <= 10 trên DataGridView bằng sự kiện CellFormatting.
        /// </summary>
        private void dgvCanhBaoTonKho_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvCanhBaoTonKho.Rows.Count) return;

            var row = dgvCanhBaoTonKho.Rows[e.RowIndex];
            if (row.Cells["colCbTonKho"].Value == null || row.Cells["colCbTonKho"].Value == DBNull.Value)
                return;

            int tonKho = Convert.ToInt32(row.Cells["colCbTonKho"].Value);
            if (tonKho <= 5)
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 38, 38);
                row.DefaultCellStyle.SelectionForeColor = Color.White;
            }
            else if (tonKho <= 10)
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 237, 213);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(194, 65, 12);
                row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(234, 88, 12);
                row.DefaultCellStyle.SelectionForeColor = Color.White;
            }
        }

        private void btnXuatDoanhThuCsv_Click(object? sender, EventArgs e)
        {
            DataTable dtExport = tabBangChiTiet.SelectedIndex == 0 ? _dtHieuSuatBan : _dtDoanhThuNgay;
            string defaultName = tabBangChiTiet.SelectedIndex == 0
                ? $"BaoCao_HieuSuatBan_{DateTime.Now:yyyyMMdd_HHmm}.csv"
                : $"BaoCao_DoanhThuTheoNgay_{DateTime.Now:yyyyMMdd_HHmm}.csv";

            string[] headers = tabBangChiTiet.SelectedIndex == 0
                ? new[] { "Ma Ban", "Ten Ban", "Loai Ban", "So Luot Mo", "Tong Gio Choi", "Doanh Thu Gio", "Doanh Thu Dich Vu", "Tong Cong" }
                : new[] { "Ngay", "So Hoa Don", "Tien Gio Choi", "Tien Dich Vu", "Giam Gia", "Tong Doanh Thu" };

            ExportCsvWithDialog(dtExport, defaultName, headers);
        }

        private void btnXuatNhapHangCsv_Click(object? sender, EventArgs e)
        {
            string defaultName = $"BaoCao_NhapHang_TonKhoThap_{DateTime.Now:yyyyMMdd_HHmm}.csv";
            string[] headers =
            {
                "Ma DV", "Ten Dich Vu", "Nhom Hang", "Don Gia Ban",
                "Ton Kho Hien Tai", "Dinh Muc Toi Thieu", "Trang Thai Canh Bao"
            };

            ExportCsvWithDialog(_dtCanhBaoTonKho, defaultName, headers);
        }

        private void ExportCsvWithDialog(DataTable dt, string defaultFileName, string[] headers)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất file CSV!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Title = "Chọn nơi lưu báo cáo CSV",
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = defaultFileName
            };

            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                _thongKeBUS.XuatDataTableRaCsv(dt, sfd.FileName, headers);
                MessageBox.Show($"Xuất báo cáo CSV thành công!\nĐường dẫn: {sfd.FileName}",
                    "Xuất CSV thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất file CSV:\n{ex.Message}", "Lỗi xuất file", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
