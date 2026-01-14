using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QuảnLiGaraOTO.BLL;

namespace QuảnLiGaraOTO
{
    public partial class UserControlReport : UserControl
    {
        // Sử dụng ReportBLL để lấy dữ liệu
        private readonly ReportBLL _reportBLL = new ReportBLL();

        public UserControlReport()
        {
            InitializeComponent();
        }

        private void UserControlReport_Load(object sender, EventArgs e)
        {
            // Mặc định chọn từ ngày 1 của tháng hiện tại đến hôm nay
            DateTime now = DateTime.Now;
            dtpFromDate.Value = new DateTime(now.Year, now.Month, 1);
            dtpToDate.Value = now;

            // Tải dữ liệu và hiển thị
            LoadAndFilterData();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            LoadAndFilterData();
        }

        // Hàm chính: Tải dữ liệu từ BLL, lọc theo ngày và hiển thị
        private void LoadAndFilterData()
        {
            try
            {
                // 1. Lấy toàn bộ dữ liệu từ BLL
                _reportBLL.Load();
                DataTable allData = _reportBLL.GetTable();

                if (allData == null || allData.Rows.Count == 0)
                {
                    ClearData();
                    return;
                }

                // 2. Lấy khoảng thời gian từ DateTimePicker
                DateTime from = dtpFromDate.Value.Date;
                DateTime to = dtpToDate.Value.Date.AddDays(1).AddSeconds(-1); // Đến hết ngày

                // 3. Lọc dữ liệu (Sử dụng tên cột chuẩn Tiếng Anh: TransactionDate)
                var filteredRows = allData.AsEnumerable()
                    .Where(r => r.Field<DateTime>("TransactionDate") >= from && r.Field<DateTime>("TransactionDate") <= to)
                    .OrderBy(r => r.Field<DateTime>("TransactionDate"));

                if (!filteredRows.Any())
                {
                    ClearData();
                    MessageBox.Show("Không có số liệu trong khoảng thời gian này!");
                    return;
                }

                // 4. Tạo DataTable mới từ kết quả lọc
                DataTable dtView = filteredRows.CopyToDataTable();

                // 5. Hiển thị lên lưới
                dgvReportDetail.DataSource = dtView;
                FormatGrid();

                // 6. Tính tổng và hiển thị lên Label
                CalculateTotals(dtView);

                // 7. Vẽ biểu đồ
                DrawChart(dtView);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo: " + ex.Message);
            }
        }

        private void CalculateTotals(DataTable dt)
        {
            decimal tongDoanhThu = 0;
            decimal tongLoiNhuan = 0;
            int tongXe = 0;

            if (dt.Columns.Contains("Revenue"))
                tongDoanhThu = dt.AsEnumerable().Sum(r => r.Field<decimal>("Revenue"));

            if (dt.Columns.Contains("Profit"))
                tongLoiNhuan = dt.AsEnumerable().Sum(r => r.Field<decimal>("Profit"));

            if (dt.Columns.Contains("TicketCount"))
                tongXe = dt.AsEnumerable().Sum(r => r.Field<int>("TicketCount"));

            lblTotalRevenue.Text = tongDoanhThu.ToString("N0") + " VNĐ";
            lblProfit.Text = tongLoiNhuan.ToString("N0") + " VNĐ";
            lblTotalCars.Text = tongXe.ToString() + " Xe";
        }

        private void DrawChart(DataTable dt)
        {
            // Xóa dữ liệu cũ
            chartRevenue.Series.Clear();

            // Tạo Series mới
            Series series = new Series("Doanh Thu");
            series.ChartType = SeriesChartType.Column; // Biểu đồ cột
            series.Color = Color.DodgerBlue;

            foreach (DataRow row in dt.Rows)
            {
                DateTime date = (DateTime)row["TransactionDate"];
                decimal revenue = (decimal)row["Revenue"];

                // Thêm điểm vào biểu đồ (Ngày/Tháng - Tiền)
                series.Points.AddXY(date.ToString("dd/MM"), revenue);
            }

            chartRevenue.Series.Add(series);

            // Cấu hình trục
            chartRevenue.ChartAreas[0].AxisX.Title = "Thời gian";
            chartRevenue.ChartAreas[0].AxisY.Title = "VNĐ";
            chartRevenue.ChartAreas[0].AxisY.LabelStyle.Format = "{0:N0}"; // Định dạng số tiền trục Y
        }

        private void FormatGrid()
        {
            // Đặt tên cột tiếng Việt cho thân thiện
            if (dgvReportDetail.Columns["TransactionDate"] != null)
            {
                dgvReportDetail.Columns["TransactionDate"].HeaderText = "Ngày giao dịch";
                dgvReportDetail.Columns["TransactionDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvReportDetail.Columns["Revenue"] != null)
            {
                dgvReportDetail.Columns["Revenue"].HeaderText = "Doanh thu";
                dgvReportDetail.Columns["Revenue"].DefaultCellStyle.Format = "N0";
            }
            if (dgvReportDetail.Columns["Profit"] != null)
            {
                dgvReportDetail.Columns["Profit"].HeaderText = "Lợi nhuận";
                dgvReportDetail.Columns["Profit"].DefaultCellStyle.Format = "N0";
            }
            if (dgvReportDetail.Columns["TicketCount"] != null)
            {
                dgvReportDetail.Columns["TicketCount"].HeaderText = "Số xe đã sửa";
            }

            dgvReportDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ClearData()
        {
            dgvReportDetail.DataSource = null;
            chartRevenue.Series.Clear();
            lblTotalRevenue.Text = "0 VNĐ";
            lblProfit.Text = "0 VNĐ";
            lblTotalCars.Text = "0 Xe";
        }

        // --- CHỨC NĂNG XUẤT EXCEL (CSV) ---
        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dtToExport = dgvReportDetail.DataSource as DataTable;

                if (dtToExport == null || dtToExport.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo");
                    return;
                }

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                    sfd.FileName = $"BaoCao_{dtpFromDate.Value:yyyyMMdd}_{dtpToDate.Value:yyyyMMdd}.csv";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        ExportDataTableToCsv(dtToExport, sfd.FileName);
                        MessageBox.Show("Xuất file thành công!", "Thông báo");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất dữ liệu: " + ex.Message);
            }
        }

        private void ExportDataTableToCsv(DataTable table, string filePath)
        {
            var sb = new StringBuilder();

            // Ghi tiêu đề cột
            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append(EscapeCsvValue(table.Columns[i].ColumnName));
            }
            sb.AppendLine();

            // Ghi dữ liệu dòng
            foreach (DataRow row in table.Rows)
            {
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    if (i > 0) sb.Append(",");
                    object val = row[i];
                    string text;

                    if (val == null || val == DBNull.Value) text = "";
                    else if (val is DateTime dt) text = dt.ToString("dd/MM/yyyy");
                    else if (val is decimal dec) text = dec.ToString("F0"); // Số nguyên
                    else text = val.ToString();

                    sb.Append(EscapeCsvValue(text));
                }
                sb.AppendLine();
            }

            // Ghi file với mã hóa UTF8 (có BOM để Excel đọc được tiếng Việt)
            var utf8WithBom = new UTF8Encoding(true);
            File.WriteAllText(filePath, sb.ToString(), utf8WithBom);
        }

        private string EscapeCsvValue(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            // Nếu có dấu phẩy hoặc xuống dòng thì phải bọc trong ngoặc kép
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n"))
            {
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            }
            return s;
        }

        // --- CÁC SỰ KIỆN DESIGNER (Giữ lại để tránh lỗi giao diện) ---
        private void pnlCards_Paint(object sender, PaintEventArgs e) { }
        private void pnlFilter_Paint(object sender, PaintEventArgs e) { }
        private void panelTotalRevenue_Paint(object sender, PaintEventArgs e) { }
        private void panelTotalCars_Paint(object sender, PaintEventArgs e) { }
        private void panelProfit_Paint(object sender, PaintEventArgs e) { }
        private void lblFromDate_Click(object sender, EventArgs e) { }
        private void dtpFromDate_ValueChanged(object sender, EventArgs e) { }
        private void lblToDate_Click(object sender, EventArgs e) { }
        private void dtpToDate_ValueChanged(object sender, EventArgs e) { }
        private void lbl1_Click(object sender, EventArgs e) { }
        private void lbl2_Click(object sender, EventArgs e) { }
        private void lbl3_Click(object sender, EventArgs e) { }
        private void lblTotalRevenue_Click(object sender, EventArgs e) { }
        private void lblTotalCars_Click(object sender, EventArgs e) { }
        private void lblProfit_Click(object sender, EventArgs e) { }
        private void chartRevenue_Click(object sender, EventArgs e) { }
        private void dgvReportDetail_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}