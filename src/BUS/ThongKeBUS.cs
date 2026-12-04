using System;
using System.Data;
using System.IO;
using System.Text;
using BilliardsClub.DAL;

namespace BilliardsClub.BUS
{
    public class ThongKeBUS
    {
        private readonly ThongKeDAL _dal = new ThongKeDAL();

        private static void ValidateDateRange(DateTime tuNgay, DateTime denNgay)
        {
            if (tuNgay.Date > denNgay.Date)
                throw new ArgumentException("Ngày bắt đầu ('Từ ngày') không được lớn hơn ngày kết thúc ('Đến ngày')!");
        }

        public DataTable LayTongQuanKPI(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
        {
            ValidateDateRange(tuNgay, denNgay);
            return _dal.GetTongQuanKPI(tuNgay, denNgay, loaiBan);
        }

        public DataTable LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
        {
            ValidateDateRange(tuNgay, denNgay);
            return _dal.GetDoanhThuTheoNgay(tuNgay, denNgay, loaiBan);
        }

        public DataTable LayDoanhThuTheoLoaiBan(DateTime tuNgay, DateTime denNgay)
        {
            ValidateDateRange(tuNgay, denNgay);
            return _dal.GetDoanhThuTheoLoaiBan(tuNgay, denNgay);
        }

        public DataTable LayHieuSuatTungBan(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
        {
            ValidateDateRange(tuNgay, denNgay);
            return _dal.GetHieuSuatTungBan(tuNgay, denNgay, loaiBan);
        }

        public DataTable LayThongKeKhungGio(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
        {
            ValidateDateRange(tuNgay, denNgay);
            return _dal.GetThongKeKhungGio(tuNgay, denNgay, loaiBan);
        }

        public DataTable LayTop5DichVuBanChay(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
        {
            ValidateDateRange(tuNgay, denNgay);
            return _dal.GetTop5DichVuBanChay(tuNgay, denNgay, loaiBan);
        }

        public DataTable LayDanhSachCanhBaoTonKho(int nguong = 10)
        {
            return _dal.GetDanhSachCanhBaoTonKho(nguong);
        }

        /// <summary>
        /// Xuất DataTable ra file CSV (UTF-8 BOM để Microsoft Excel hiển thị chuẩn tiếng Việt).
        /// </summary>
        public void XuatDataTableRaCsv(DataTable dt, string filePath, string[]? customHeaders = null)
        {
            if (dt == null)
                throw new ArgumentNullException(nameof(dt));
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Đường dẫn file xuất không hợp lệ.");

            var sb = new StringBuilder();

            // Dòng tiêu đề
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                if (i > 0) sb.Append(',');
                string header = (customHeaders != null && i < customHeaders.Length)
                    ? customHeaders[i]
                    : dt.Columns[i].ColumnName;
                sb.Append(EscapeCsv(header));
            }
            sb.AppendLine();

            // Các dòng dữ liệu
            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    object val = row[i];
                    string text = val == DBNull.Value
                        ? string.Empty
                        : val is DateTime d
                            ? d.ToString("dd/MM/yyyy")
                            : val.ToString() ?? string.Empty;
                    sb.Append(EscapeCsv(text));
                }
                sb.AppendLine();
            }

            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }

        private static string EscapeCsv(string value)
        {
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }
            return value;
        }
    }
}
