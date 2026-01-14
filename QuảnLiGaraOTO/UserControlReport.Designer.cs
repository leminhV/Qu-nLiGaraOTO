namespace QuảnLiGaraOTO
{
    partial class UserControlReport
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.Title title2 = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.btnExport = new System.Windows.Forms.Button();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.lblToDate = new System.Windows.Forms.Label();
            this.btnFilter = new System.Windows.Forms.Button();
            this.pnlCards = new System.Windows.Forms.Panel();
            this.panelTotalCars = new System.Windows.Forms.Panel();
            this.lblTotalCars = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.panelProfit = new System.Windows.Forms.Panel();
            this.lblProfit = new System.Windows.Forms.Label();
            this.lbl3 = new System.Windows.Forms.Label();
            this.panelTotalRevenue = new System.Windows.Forms.Panel();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.lbl1 = new System.Windows.Forms.Label();
            this.splitBody = new System.Windows.Forms.SplitContainer();
            this.chartRevenue = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvReportDetail = new System.Windows.Forms.DataGridView();
            this.pnlFilter.SuspendLayout();
            this.pnlCards.SuspendLayout();
            this.panelTotalCars.SuspendLayout();
            this.panelProfit.SuspendLayout();
            this.panelTotalRevenue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitBody)).BeginInit();
            this.splitBody.Panel1.SuspendLayout();
            this.splitBody.Panel2.SuspendLayout();
            this.splitBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportDetail)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFilter
            // 
            this.pnlFilter.Controls.Add(this.btnExport);
            this.pnlFilter.Controls.Add(this.dtpToDate);
            this.pnlFilter.Controls.Add(this.lblFromDate);
            this.pnlFilter.Controls.Add(this.dtpFromDate);
            this.pnlFilter.Controls.Add(this.lblToDate);
            this.pnlFilter.Controls.Add(this.btnFilter);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(0, 0);
            this.pnlFilter.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(743, 44);
            this.pnlFilter.TabIndex = 0;
            this.pnlFilter.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlFilter_Paint);
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(450, 12);
            this.btnExport.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(89, 19);
            this.btnExport.TabIndex = 10;
            this.btnExport.Text = "Xuất Excel";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // dtpToDate
            // 
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpToDate.Location = new System.Drawing.Point(233, 12);
            this.dtpToDate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(115, 20);
            this.dtpToDate.TabIndex = 8;
            this.dtpToDate.ValueChanged += new System.EventHandler(this.dtpToDate_ValueChanged);
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Location = new System.Drawing.Point(5, 13);
            this.lblFromDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(46, 13);
            this.lblFromDate.TabIndex = 5;
            this.lblFromDate.Text = "Từ ngày";
            this.lblFromDate.Click += new System.EventHandler(this.lblFromDate_Click);
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFromDate.Location = new System.Drawing.Point(53, 13);
            this.dtpFromDate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(110, 20);
            this.dtpFromDate.TabIndex = 6;
            this.dtpFromDate.ValueChanged += new System.EventHandler(this.dtpFromDate_ValueChanged);
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Location = new System.Drawing.Point(178, 13);
            this.lblToDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(53, 13);
            this.lblToDate.TabIndex = 7;
            this.lblToDate.Text = "Đến ngày";
            this.lblToDate.Click += new System.EventHandler(this.lblToDate_Click);
            // 
            // btnFilter
            // 
            this.btnFilter.Location = new System.Drawing.Point(359, 12);
            this.btnFilter.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(87, 19);
            this.btnFilter.TabIndex = 9;
            this.btnFilter.Text = "Xem Báo Cáo";
            this.btnFilter.UseVisualStyleBackColor = true;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // pnlCards
            // 
            this.pnlCards.Controls.Add(this.panelTotalCars);
            this.pnlCards.Controls.Add(this.panelProfit);
            this.pnlCards.Controls.Add(this.panelTotalRevenue);
            this.pnlCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCards.Location = new System.Drawing.Point(0, 44);
            this.pnlCards.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlCards.Name = "pnlCards";
            this.pnlCards.Size = new System.Drawing.Size(743, 96);
            this.pnlCards.TabIndex = 1;
            this.pnlCards.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCards_Paint);
            // 
            // panelTotalCars
            // 
            this.panelTotalCars.Controls.Add(this.lblTotalCars);
            this.panelTotalCars.Controls.Add(this.lbl2);
            this.panelTotalCars.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTotalCars.Location = new System.Drawing.Point(186, 0);
            this.panelTotalCars.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelTotalCars.Name = "panelTotalCars";
            this.panelTotalCars.Size = new System.Drawing.Size(246, 96);
            this.panelTotalCars.TabIndex = 0;
            this.panelTotalCars.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTotalCars_Paint);
            // 
            // lblTotalCars
            // 
            this.lblTotalCars.AutoSize = true;
            this.lblTotalCars.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTotalCars.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblTotalCars.Location = new System.Drawing.Point(99, 46);
            this.lblTotalCars.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalCars.Name = "lblTotalCars";
            this.lblTotalCars.Size = new System.Drawing.Size(25, 26);
            this.lblTotalCars.TabIndex = 1;
            this.lblTotalCars.Text = "0";
            this.lblTotalCars.Click += new System.EventHandler(this.lblTotalCars_Click);
            // 
            // lbl2
            // 
            this.lbl2.AutoSize = true;
            this.lbl2.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lbl2.Location = new System.Drawing.Point(0, 0);
            this.lbl2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(216, 31);
            this.lbl2.TabIndex = 0;
            this.lbl2.Text = "SỐ XE ĐÃ SỬA";
            this.lbl2.Click += new System.EventHandler(this.lbl2_Click);
            // 
            // panelProfit
            // 
            this.panelProfit.Controls.Add(this.lblProfit);
            this.panelProfit.Controls.Add(this.lbl3);
            this.panelProfit.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelProfit.Location = new System.Drawing.Point(432, 0);
            this.panelProfit.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelProfit.Name = "panelProfit";
            this.panelProfit.Size = new System.Drawing.Size(311, 96);
            this.panelProfit.TabIndex = 1;
            this.panelProfit.Paint += new System.Windows.Forms.PaintEventHandler(this.panelProfit_Paint);
            // 
            // lblProfit
            // 
            this.lblProfit.AutoSize = true;
            this.lblProfit.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblProfit.ForeColor = System.Drawing.Color.Magenta;
            this.lblProfit.Location = new System.Drawing.Point(120, 46);
            this.lblProfit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblProfit.Name = "lblProfit";
            this.lblProfit.Size = new System.Drawing.Size(82, 26);
            this.lblProfit.TabIndex = 1;
            this.lblProfit.Text = "0 VNĐ";
            this.lblProfit.Click += new System.EventHandler(this.lblProfit_Click);
            // 
            // lbl3
            // 
            this.lbl3.AutoSize = true;
            this.lbl3.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lbl3.Location = new System.Drawing.Point(0, 0);
            this.lbl3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(321, 31);
            this.lbl3.TabIndex = 0;
            this.lbl3.Text = "LỢI NHUẬN ƯỚC TÍNH";
            this.lbl3.Click += new System.EventHandler(this.lbl3_Click);
            // 
            // panelTotalRevenue
            // 
            this.panelTotalRevenue.Controls.Add(this.lblTotalRevenue);
            this.panelTotalRevenue.Controls.Add(this.lbl1);
            this.panelTotalRevenue.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelTotalRevenue.Location = new System.Drawing.Point(0, 0);
            this.panelTotalRevenue.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelTotalRevenue.Name = "panelTotalRevenue";
            this.panelTotalRevenue.Size = new System.Drawing.Size(186, 96);
            this.panelTotalRevenue.TabIndex = 0;
            this.panelTotalRevenue.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTotalRevenue_Paint);
            // 
            // lblTotalRevenue
            // 
            this.lblTotalRevenue.AutoSize = true;
            this.lblTotalRevenue.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTotalRevenue.ForeColor = System.Drawing.Color.Red;
            this.lblTotalRevenue.Location = new System.Drawing.Point(48, 46);
            this.lblTotalRevenue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(82, 26);
            this.lblTotalRevenue.TabIndex = 2;
            this.lblTotalRevenue.Text = "0 VNĐ";
            this.lblTotalRevenue.Click += new System.EventHandler(this.lblTotalRevenue_Click);
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lbl1.Location = new System.Drawing.Point(0, 0);
            this.lbl1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(186, 31);
            this.lbl1.TabIndex = 0;
            this.lbl1.Text = "DOANH THU";
            this.lbl1.Click += new System.EventHandler(this.lbl1_Click);
            // 
            // splitBody
            // 
            this.splitBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitBody.Location = new System.Drawing.Point(0, 140);
            this.splitBody.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.splitBody.Name = "splitBody";
            this.splitBody.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitBody.Panel1
            // 
            this.splitBody.Panel1.Controls.Add(this.chartRevenue);
            // 
            // splitBody.Panel2
            // 
            this.splitBody.Panel2.Controls.Add(this.dgvReportDetail);
            this.splitBody.Size = new System.Drawing.Size(743, 327);
            this.splitBody.SplitterDistance = 173;
            this.splitBody.SplitterWidth = 3;
            this.splitBody.TabIndex = 2;
            // 
            // chartRevenue
            // 
            chartArea1.Name = "ChartArea1";
            this.chartRevenue.ChartAreas.Add(chartArea1);
            this.chartRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chartRevenue.Legends.Add(legend1);
            this.chartRevenue.Location = new System.Drawing.Point(0, 0);
            this.chartRevenue.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chartRevenue.Name = "chartRevenue";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "DoanhThu";
            this.chartRevenue.Series.Add(series1);
            this.chartRevenue.Size = new System.Drawing.Size(743, 173);
            this.chartRevenue.TabIndex = 0;
            this.chartRevenue.Text = "chart1";
            title1.Name = "Biểu đồ biến động doanh thu theo thời gian";
            title2.Name = "Title1";
            title2.Text = "BIỂU ĐỒ DOANH THU THEO THỜI GIAN";
            this.chartRevenue.Titles.Add(title1);
            this.chartRevenue.Titles.Add(title2);
            this.chartRevenue.Click += new System.EventHandler(this.chartRevenue_Click);
            // 
            // dgvReportDetail
            // 
            this.dgvReportDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReportDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReportDetail.Location = new System.Drawing.Point(0, 0);
            this.dgvReportDetail.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvReportDetail.Name = "dgvReportDetail";
            this.dgvReportDetail.ReadOnly = true;
            this.dgvReportDetail.RowHeadersWidth = 62;
            this.dgvReportDetail.RowTemplate.Height = 28;
            this.dgvReportDetail.Size = new System.Drawing.Size(743, 151);
            this.dgvReportDetail.TabIndex = 0;
            this.dgvReportDetail.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReportDetail_CellContentClick);
            // 
            // UserControlReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitBody);
            this.Controls.Add(this.pnlCards);
            this.Controls.Add(this.pnlFilter);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "UserControlReport";
            this.Size = new System.Drawing.Size(743, 467);
            this.Load += new System.EventHandler(this.UserControlReport_Load);
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.pnlCards.ResumeLayout(false);
            this.panelTotalCars.ResumeLayout(false);
            this.panelTotalCars.PerformLayout();
            this.panelProfit.ResumeLayout(false);
            this.panelProfit.PerformLayout();
            this.panelTotalRevenue.ResumeLayout(false);
            this.panelTotalRevenue.PerformLayout();
            this.splitBody.Panel1.ResumeLayout(false);
            this.splitBody.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitBody)).EndInit();
            this.splitBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportDetail)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Panel pnlCards;
        private System.Windows.Forms.Panel panelTotalCars;
        private System.Windows.Forms.Panel panelProfit;
        private System.Windows.Forms.Panel panelTotalRevenue;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lblTotalCars;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lblProfit;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.SplitContainer splitBody;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRevenue;
        private System.Windows.Forms.DataGridView dgvReportDetail;
    }
}
