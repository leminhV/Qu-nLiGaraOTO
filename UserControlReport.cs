csharp Qu?nLiGaraOTO\UserControlReport.cs
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
// QUAN TR?NG: Thý vi?n ð? v? bi?u ð?
using System.Windows.Forms.DataVisualization.Charting;
using Qu?nLiGaraOTO.DAL;

namespace Qu?nLiGaraOTO
{
    public partial class UserControlReport : UserControl
    {
        // Bi?n toàn c?c lýu d? li?u g?c
        private DataTable _dtDoanhThu;

        public UserControlReport()
        {
            InitializeComponent();
        }

        // --- S? KI?N LOAD FORM (QUAN TR?NG) ---
        private void UserControlReport_Load(object sender, EventArgs e)
        {
            // 1. Cài ð?t ngày m?c ð?nh: T? ð?u tháng ð?n hi?n t?i
            DateTime now = DateTime.Now;
            dtpFromDate.Value = new DateTime(now.Year, now.Month, 1);
            dtpToDate.Value = now;

            // 2. T?i d? li?u 1 l?n t? DB (n?u l?i -> dùng d? li?u gi?)
            LoadDataFromDatabase();
            LoadChartAndGrid();
        }

        private void LoadDataFromDatabase()
        {
            try
            {
                _dtDoanhThu = DataAccess.GetRevenueData();
            }
            catch (Exception ex)
            {
                // N?u l?i k?t n?i, fallback v? d? li?u gi? ð? UI không b? tr?ng
                MessageBox.Show("Không th? t?i d? li?u t? database: " + ex.Message, "L?i", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadFakeData();
            }

            // Ensure table has expected schema if DB returned nothing
            if (_dtDoanhThu == null || _dtDoanhThu.Columns.Count == 0)
            {
                LoadFakeData();
            }
        }

        // --- PH?N 1: T?O D? LI?U GI? ---
        private void LoadFakeData()
        {
            _dtDoanhThu = new DataTable();
            _dtDoanhThu.Columns.Add("Ngày", typeof(DateTime));
            _dtDoanhThu.Columns.Add("S? phi?u", typeof(int));
            _dtDoanhThu.Columns.Add("Doanh thu", typeof(decimal));
            _dtDoanhThu.Columns.Add("L?i nhu?n", typeof(decimal));

            // Sinh d? li?u cho 90 ngày g?n nh?t
            Random rand = new Random();
            DateTime startDate = DateTime.Now.AddDays(-90);

            for (int i = 0; i <= 90; i++)
            {
                DateTime curDate = startDate.AddDays(i);

                // Gi? l?p s? li?u ng?u nhiên
                int soPhieu = rand.Next(0, 15); // 0 ð?n 15 xe/ngày
                decimal doanhThu = 0;

                if (soPhieu > 0)
                {
                    // Doanh thu t? 500k ð?n 3 tri?u m?i xe
                    doanhThu = soPhieu * rand.Next(500000, 3000000);
                }

                // L?i nhu?n gi? ð?nh là 35% doanh thu
                _dtDoanhThu.Rows.Add(curDate, soPhieu, doanhThu, doanhThu * 0.35m);
            }
        }

        // --- PH?N 2: X? L? LOGIC HI?N TH? ---
        private void LoadChartAndGrid()
        {
            // 1. L?c d? li?u theo DateTimePicker
            DateTime from = dtpFromDate.Value.Date;
            DateTime to = dtpToDate.Value.Date.AddDays(1).AddSeconds(-1); // L?y h?t ngày cu?i

            // Dùng LINQ ð? l?c DataRow
            var filteredData = _dtDoanhThu.AsEnumerable()
                .Where(row => row.Field<DateTime>("Ngày") >= from && row.Field<DateTime>("Ngày") <= to)
                .OrderBy(row => row.Field<DateTime>("Ngày"));

            // Ki?m tra n?u không có d? li?u
            if (!filteredData.Any())
            {
                ClearData();
                MessageBox.Show("Không có s? li?u trong kho?ng th?i gian này!");
                return;
            }

            DataTable dtView = filteredData.CopyToDataTable();

            // 2. Ð? d? li?u vào GridView (B?ng chi ti?t)
            dgvReportDetail.DataSource = dtView;
            FormatGrid();

            // 3. Tính toán t?ng s? hi?n th? lên Th? (Cards)
            decimal tongDoanhThu = dtView.AsEnumerable().Sum(r => r.Field<decimal>("Doanh thu"));
            int tongXe = dtView.AsEnumerable().Sum(r => r.Field<int>("S? phi?u"));
            decimal tongLoiNhuan = dtView.AsEnumerable().Sum(r => r.Field<decimal>("L?i nhu?n"));

            lblTotalRevenue.Text = tongDoanhThu.ToString("N0") + " VNÐ";
            lblTotalCars.Text = tongXe.ToString() + " Xe";
            lblProfit.Text = tongLoiNhuan.ToString("N0") + " VNÐ";

            // 4. V? bi?u ð?
            DrawChart(dtView);
        }

        private void DrawChart(DataTable data)
        {
            // Ð?m b?o Chart có Series
            if (chartRevenue.Series.Count == 0)
            {
                chartRevenue.Series.Add("DoanhThu");
                chartRevenue.Series["DoanhThu"].ChartType = SeriesChartType.Column;
            }

            // Xóa d? li?u c?
            Series series = chartRevenue.Series[0]; // L?y Series ð?u tiên
            series.Points.Clear();

            // Duy?t qua b?ng ð? v? c?t
            foreach (DataRow row in data.Rows)
            {
                DateTime ngay = (DateTime)row["Ngày"];
                decimal tien = (decimal)row["Doanh thu"];

                // Tr?c X: Ngày, Tr?c Y: Ti?n
                series.Points.AddXY(ngay.ToString("dd/MM"), tien);
            }

            // Trang trí bi?u ð?
            chartRevenue.ChartAreas[0].AxisX.Title = "Th?i gian";
            chartRevenue.ChartAreas[0].AxisY.Title = "Doanh thu (VNÐ)";
            chartRevenue.ChartAreas[0].AxisY.LabelStyle.Format = "{0:N0}"; // Format s? tr?c Y
            chartRevenue.Titles.Clear();
            chartRevenue.Titles.Add("BI?U Ð? BI?N Ð?NG DOANH THU");
        }

        private void ClearData()
        {
            if (chartRevenue.Series.Count > 0) chartRevenue.Series[0].Points.Clear();
            dgvReportDetail.DataSource = null;
            lblTotalRevenue.Text = "0 VNÐ";
            lblTotalCars.Text = "0";
            lblProfit.Text = "0 VNÐ";
        }

        private void FormatGrid()
        {
            dgvReportDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReportDetail.Columns["Ngày"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvReportDetail.Columns["Doanh thu"].DefaultCellStyle.Format = "N0";
            dgvReportDetail.Columns["L?i nhu?n"].DefaultCellStyle.Format = "N0";
        }

        // --- S? KI?N NÚT B?M ---

        private void btnFilter_Click(object sender, EventArgs e)
        {
            // B?m nút Xem Báo Cáo th? ch?y l?i hàm Load
            LoadChartAndGrid();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Ch?c nãng Xu?t Excel ðang ðý?c phát tri?n!", "Thông báo");
        }

        // --- CÁC S? KI?N TH?A (DO DESIGNER SINH RA) ---
        // Gi? nguyên các hàm r?ng này ð? tránh l?i Designer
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