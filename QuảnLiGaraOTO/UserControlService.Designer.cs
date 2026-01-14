using System;

namespace QuảnLiGaraOTO
{
    partial class UserControlService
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
            this.panelFooter = new System.Windows.Forms.Panel();
            this.pnlList = new System.Windows.Forms.Panel();
            this.dgvTicketList = new System.Windows.Forms.DataGridView();
            this.panelTim = new System.Windows.Forms.Panel();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.txtSearchTicket = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.lblToDate = new System.Windows.Forms.Label();
            this.btnFilter = new System.Windows.Forms.Button();
            this.pnlDetail = new System.Windows.Forms.Panel();
            this.dgvTicketDetail = new System.Windows.Forms.DataGridView();
            this.panelActionBar = new System.Windows.Forms.Panel();
            this.btnAddPart = new System.Windows.Forms.Button();
            this.txtDonGia = new System.Windows.Forms.TextBox();
            this.lblDonGia = new System.Windows.Forms.Label();
            this.lblPhuTung = new System.Windows.Forms.Label();
            this.cbbPhuTung = new System.Windows.Forms.ComboBox();
            this.numSoLuong = new System.Windows.Forms.NumericUpDown();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.groupBoxHeader = new System.Windows.Forms.GroupBox();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.lblTenKH = new System.Windows.Forms.Label();
            this.txtTenKH = new System.Windows.Forms.TextBox();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.btnChonXe = new System.Windows.Forms.Button();
            this.txtBienSo = new System.Windows.Forms.TextBox();
            this.lblBienSo = new System.Windows.Forms.Label();
            this.dtpNgayLap = new System.Windows.Forms.DateTimePicker();
            this.lblNgayLap = new System.Windows.Forms.Label();
            this.txtMaPhieu = new System.Windows.Forms.TextBox();
            this.lblMaPhieu = new System.Windows.Forms.Label();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.cbbTrangThai = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSaveTicket = new System.Windows.Forms.Button();
            this.btnCreateNew = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panelFooter.SuspendLayout();
            this.pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTicketList)).BeginInit();
            this.panelTim.SuspendLayout();
            this.pnlDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTicketDetail)).BeginInit();
            this.panelActionBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).BeginInit();
            this.groupBoxHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelFooter
            // 
            this.panelFooter.Controls.Add(this.btnSaveTicket);
            this.panelFooter.Controls.Add(this.btnCreateNew);
            this.panelFooter.Controls.Add(this.btnPrint);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Controls.Add(this.label1);
            this.panelFooter.Controls.Add(this.cbbTrangThai);
            this.panelFooter.Controls.Add(this.lblTongTien);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 742);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(860, 100);
            this.panelFooter.TabIndex = 2;
            this.panelFooter.Paint += new System.Windows.Forms.PaintEventHandler(this.panelFooter_Paint);
            // 
            // pnlList
            // 
            this.pnlList.Controls.Add(this.dgvTicketList);
            this.pnlList.Controls.Add(this.panelTim);
            this.pnlList.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlList.Location = new System.Drawing.Point(0, 0);
            this.pnlList.Name = "pnlList";
            this.pnlList.Size = new System.Drawing.Size(437, 742);
            this.pnlList.TabIndex = 3;
            this.pnlList.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlList_Paint_1);
            // 
            // dgvTicketList
            // 
            this.dgvTicketList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTicketList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTicketList.Location = new System.Drawing.Point(0, 246);
            this.dgvTicketList.Name = "dgvTicketList";
            this.dgvTicketList.RowHeadersVisible = false;
            this.dgvTicketList.RowHeadersWidth = 62;
            this.dgvTicketList.RowTemplate.Height = 28;
            this.dgvTicketList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTicketList.Size = new System.Drawing.Size(437, 496);
            this.dgvTicketList.TabIndex = 12;
            this.dgvTicketList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTicketList_CellContentClick_1);
            // 
            // panelTim
            // 
            this.panelTim.Controls.Add(this.dtpToDate);
            this.panelTim.Controls.Add(this.lblFromDate);
            this.panelTim.Controls.Add(this.btnSearch);
            this.panelTim.Controls.Add(this.dtpFromDate);
            this.panelTim.Controls.Add(this.txtSearchTicket);
            this.panelTim.Controls.Add(this.lblSearch);
            this.panelTim.Controls.Add(this.lblToDate);
            this.panelTim.Controls.Add(this.btnFilter);
            this.panelTim.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTim.Location = new System.Drawing.Point(0, 0);
            this.panelTim.Name = "panelTim";
            this.panelTim.Size = new System.Drawing.Size(437, 246);
            this.panelTim.TabIndex = 11;
            this.panelTim.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTim_Paint_1);
            // 
            // dtpToDate
            // 
            this.dtpToDate.Location = new System.Drawing.Point(115, 66);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(305, 26);
            this.dtpToDate.TabIndex = 3;
            this.dtpToDate.ValueChanged += new System.EventHandler(this.dtpToDate_ValueChanged);
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Location = new System.Drawing.Point(16, 17);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(65, 20);
            this.lblFromDate.TabIndex = 0;
            this.lblFromDate.Text = "Từ ngày";
            this.lblFromDate.Click += new System.EventHandler(this.lblFromDate_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.Yellow;
            this.btnSearch.ForeColor = System.Drawing.Color.Black;
            this.btnSearch.Location = new System.Drawing.Point(20, 201);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(170, 27);
            this.btnSearch.TabIndex = 9;
            this.btnSearch.Text = "Tìm kiếm ";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.Location = new System.Drawing.Point(115, 17);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(305, 26);
            this.dtpFromDate.TabIndex = 1;
            this.dtpFromDate.ValueChanged += new System.EventHandler(this.dtpFromDate_ValueChanged);
            // 
            // txtSearchTicket
            // 
            this.txtSearchTicket.Location = new System.Drawing.Point(20, 169);
            this.txtSearchTicket.Name = "txtSearchTicket";
            this.txtSearchTicket.Size = new System.Drawing.Size(400, 26);
            this.txtSearchTicket.TabIndex = 8;
            this.txtSearchTicket.TextChanged += new System.EventHandler(this.txtSearchTicket_TextChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(16, 139);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(191, 20);
            this.lblSearch.TabIndex = 7;
            this.lblSearch.Text = "Tìm kiếm (Biển số/Chủ xe)";
            this.lblSearch.Click += new System.EventHandler(this.lblSearch_Click_1);
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Location = new System.Drawing.Point(16, 66);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(77, 20);
            this.lblToDate.TabIndex = 2;
            this.lblToDate.Text = "Đến ngày";
            this.lblToDate.Click += new System.EventHandler(this.lblToDate_Click);
            // 
            // btnFilter
            // 
            this.btnFilter.Location = new System.Drawing.Point(115, 98);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(75, 29);
            this.btnFilter.TabIndex = 4;
            this.btnFilter.Text = "Xem";
            this.btnFilter.UseVisualStyleBackColor = true;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // pnlDetail
            // 
            this.pnlDetail.Controls.Add(this.dgvTicketDetail);
            this.pnlDetail.Controls.Add(this.panelActionBar);
            this.pnlDetail.Controls.Add(this.groupBoxHeader);
            this.pnlDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDetail.Location = new System.Drawing.Point(437, 0);
            this.pnlDetail.Name = "pnlDetail";
            this.pnlDetail.Size = new System.Drawing.Size(423, 742);
            this.pnlDetail.TabIndex = 4;
            // 
            // dgvTicketDetail
            // 
            this.dgvTicketDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTicketDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTicketDetail.Location = new System.Drawing.Point(0, 479);
            this.dgvTicketDetail.Name = "dgvTicketDetail";
            this.dgvTicketDetail.RowHeadersWidth = 62;
            this.dgvTicketDetail.RowTemplate.Height = 28;
            this.dgvTicketDetail.Size = new System.Drawing.Size(423, 263);
            this.dgvTicketDetail.TabIndex = 2;
            this.dgvTicketDetail.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTicketDetail_CellContentClick);
            // 
            // panelActionBar
            // 
            this.panelActionBar.Controls.Add(this.btnAddPart);
            this.panelActionBar.Controls.Add(this.txtDonGia);
            this.panelActionBar.Controls.Add(this.lblDonGia);
            this.panelActionBar.Controls.Add(this.lblPhuTung);
            this.panelActionBar.Controls.Add(this.cbbPhuTung);
            this.panelActionBar.Controls.Add(this.numSoLuong);
            this.panelActionBar.Controls.Add(this.lblSoLuong);
            this.panelActionBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelActionBar.Location = new System.Drawing.Point(0, 298);
            this.panelActionBar.Name = "panelActionBar";
            this.panelActionBar.Size = new System.Drawing.Size(423, 181);
            this.panelActionBar.TabIndex = 1;
            this.panelActionBar.Paint += new System.Windows.Forms.PaintEventHandler(this.panelActionBar_Paint_1);
            // 
            // btnAddPart
            // 
            this.btnAddPart.Location = new System.Drawing.Point(136, 135);
            this.btnAddPart.Name = "btnAddPart";
            this.btnAddPart.Size = new System.Drawing.Size(87, 32);
            this.btnAddPart.TabIndex = 35;
            this.btnAddPart.Text = "Thêm";
            this.btnAddPart.UseVisualStyleBackColor = true;
            this.btnAddPart.Click += new System.EventHandler(this.btnAddPart_Click);
            // 
            // txtDonGia
            // 
            this.txtDonGia.Location = new System.Drawing.Point(136, 91);
            this.txtDonGia.Name = "txtDonGia";
            this.txtDonGia.ReadOnly = true;
            this.txtDonGia.Size = new System.Drawing.Size(273, 26);
            this.txtDonGia.TabIndex = 34;
            this.txtDonGia.TextChanged += new System.EventHandler(this.txtDonGia_TextChanged);
            // 
            // lblDonGia
            // 
            this.lblDonGia.AutoSize = true;
            this.lblDonGia.Location = new System.Drawing.Point(9, 91);
            this.lblDonGia.Name = "lblDonGia";
            this.lblDonGia.Size = new System.Drawing.Size(64, 20);
            this.lblDonGia.TabIndex = 33;
            this.lblDonGia.Text = "Đơn giá";
            this.lblDonGia.Click += new System.EventHandler(this.lblDonGia_Click);
            // 
            // lblPhuTung
            // 
            this.lblPhuTung.AutoSize = true;
            this.lblPhuTung.Location = new System.Drawing.Point(9, 14);
            this.lblPhuTung.Name = "lblPhuTung";
            this.lblPhuTung.Size = new System.Drawing.Size(119, 20);
            this.lblPhuTung.TabIndex = 32;
            this.lblPhuTung.Text = "Chọn Phụ Tùng";
            this.lblPhuTung.Click += new System.EventHandler(this.lblPhuTung_Click);
            // 
            // cbbPhuTung
            // 
            this.cbbPhuTung.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbPhuTung.FormattingEnabled = true;
            this.cbbPhuTung.Location = new System.Drawing.Point(134, 11);
            this.cbbPhuTung.Name = "cbbPhuTung";
            this.cbbPhuTung.Size = new System.Drawing.Size(275, 28);
            this.cbbPhuTung.TabIndex = 31;
            this.cbbPhuTung.SelectedIndexChanged += new System.EventHandler(this.cbbPhuTung_SelectedIndexChanged);
            // 
            // numSoLuong
            // 
            this.numSoLuong.Location = new System.Drawing.Point(134, 48);
            this.numSoLuong.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numSoLuong.Name = "numSoLuong";
            this.numSoLuong.Size = new System.Drawing.Size(273, 26);
            this.numSoLuong.TabIndex = 30;
            this.numSoLuong.ValueChanged += new System.EventHandler(this.numSoLuong_ValueChanged);
            // 
            // lblSoLuong
            // 
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Location = new System.Drawing.Point(11, 48);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(76, 20);
            this.lblSoLuong.TabIndex = 29;
            this.lblSoLuong.Text = "Số lượng ";
            this.lblSoLuong.Click += new System.EventHandler(this.lblSoLuong_Click);
            // 
            // groupBoxHeader
            // 
            this.groupBoxHeader.Controls.Add(this.txtGhiChu);
            this.groupBoxHeader.Controls.Add(this.lblGhiChu);
            this.groupBoxHeader.Controls.Add(this.lblTenKH);
            this.groupBoxHeader.Controls.Add(this.txtTenKH);
            this.groupBoxHeader.Controls.Add(this.txtSDT);
            this.groupBoxHeader.Controls.Add(this.lblSDT);
            this.groupBoxHeader.Controls.Add(this.btnChonXe);
            this.groupBoxHeader.Controls.Add(this.txtBienSo);
            this.groupBoxHeader.Controls.Add(this.lblBienSo);
            this.groupBoxHeader.Controls.Add(this.dtpNgayLap);
            this.groupBoxHeader.Controls.Add(this.lblNgayLap);
            this.groupBoxHeader.Controls.Add(this.txtMaPhieu);
            this.groupBoxHeader.Controls.Add(this.lblMaPhieu);
            this.groupBoxHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxHeader.Location = new System.Drawing.Point(0, 0);
            this.groupBoxHeader.Name = "groupBoxHeader";
            this.groupBoxHeader.Size = new System.Drawing.Size(423, 298);
            this.groupBoxHeader.TabIndex = 0;
            this.groupBoxHeader.TabStop = false;
            this.groupBoxHeader.Text = "Thông tin chung";
            this.groupBoxHeader.Enter += new System.EventHandler(this.groupBoxHeader_Enter_1);
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new System.Drawing.Point(116, 260);
            this.txtGhiChu.Multiline = true;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(273, 26);
            this.txtGhiChu.TabIndex = 17;
            this.txtGhiChu.TextChanged += new System.EventHandler(this.GhiChu_TextChanged);
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Location = new System.Drawing.Point(9, 263);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(64, 20);
            this.lblGhiChu.TabIndex = 16;
            this.lblGhiChu.Text = "Ghi chú";
            this.lblGhiChu.Click += new System.EventHandler(this.lblGhiChu_Click);
            // 
            // lblTenKH
            // 
            this.lblTenKH.AutoSize = true;
            this.lblTenKH.Location = new System.Drawing.Point(9, 224);
            this.lblTenKH.Name = "lblTenKH";
            this.lblTenKH.Size = new System.Drawing.Size(81, 20);
            this.lblTenKH.TabIndex = 15;
            this.lblTenKH.Text = "Họ và Tên";
            this.lblTenKH.Click += new System.EventHandler(this.lblTenKH_Click);
            // 
            // txtTenKH
            // 
            this.txtTenKH.Location = new System.Drawing.Point(116, 222);
            this.txtTenKH.Name = "txtTenKH";
            this.txtTenKH.ReadOnly = true;
            this.txtTenKH.Size = new System.Drawing.Size(273, 26);
            this.txtTenKH.TabIndex = 14;
            this.txtTenKH.TextChanged += new System.EventHandler(this.txtTenKH_TextChanged);
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(116, 186);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.ReadOnly = true;
            this.txtSDT.Size = new System.Drawing.Size(273, 26);
            this.txtSDT.TabIndex = 13;
            this.txtSDT.TextChanged += new System.EventHandler(this.txtSDT_TextChanged);
            // 
            // lblSDT
            // 
            this.lblSDT.AutoSize = true;
            this.lblSDT.Location = new System.Drawing.Point(8, 189);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(102, 20);
            this.lblSDT.TabIndex = 12;
            this.lblSDT.Text = "Số điện thoại";
            this.lblSDT.Click += new System.EventHandler(this.lblSDT_Click);
            // 
            // btnChonXe
            // 
            this.btnChonXe.Location = new System.Drawing.Point(116, 139);
            this.btnChonXe.Name = "btnChonXe";
            this.btnChonXe.Size = new System.Drawing.Size(87, 32);
            this.btnChonXe.TabIndex = 6;
            this.btnChonXe.Text = "Tìm";
            this.btnChonXe.UseVisualStyleBackColor = true;
            this.btnChonXe.Click += new System.EventHandler(this.btnChonXe_Click);
            // 
            // txtBienSo
            // 
            this.txtBienSo.Location = new System.Drawing.Point(116, 107);
            this.txtBienSo.Name = "txtBienSo";
            this.txtBienSo.Size = new System.Drawing.Size(276, 26);
            this.txtBienSo.TabIndex = 5;
            this.txtBienSo.TextChanged += new System.EventHandler(this.txtBienSo_TextChanged);
            // 
            // lblBienSo
            // 
            this.lblBienSo.AutoSize = true;
            this.lblBienSo.Location = new System.Drawing.Point(8, 107);
            this.lblBienSo.Name = "lblBienSo";
            this.lblBienSo.Size = new System.Drawing.Size(82, 20);
            this.lblBienSo.TabIndex = 4;
            this.lblBienSo.Text = "Biển số xe";
            this.lblBienSo.Click += new System.EventHandler(this.lblBienSo_Click);
            // 
            // dtpNgayLap
            // 
            this.dtpNgayLap.Location = new System.Drawing.Point(116, 68);
            this.dtpNgayLap.Name = "dtpNgayLap";
            this.dtpNgayLap.Size = new System.Drawing.Size(276, 26);
            this.dtpNgayLap.TabIndex = 3;
            this.dtpNgayLap.ValueChanged += new System.EventHandler(this.dtpNgayLap_ValueChanged);
            // 
            // lblNgayLap
            // 
            this.lblNgayLap.AutoSize = true;
            this.lblNgayLap.Location = new System.Drawing.Point(8, 73);
            this.lblNgayLap.Name = "lblNgayLap";
            this.lblNgayLap.Size = new System.Drawing.Size(70, 20);
            this.lblNgayLap.TabIndex = 2;
            this.lblNgayLap.Text = "Ngày lập";
            this.lblNgayLap.Click += new System.EventHandler(this.lblNgayLap_Click);
            // 
            // txtMaPhieu
            // 
            this.txtMaPhieu.Location = new System.Drawing.Point(116, 24);
            this.txtMaPhieu.Name = "txtMaPhieu";
            this.txtMaPhieu.ReadOnly = true;
            this.txtMaPhieu.Size = new System.Drawing.Size(276, 26);
            this.txtMaPhieu.TabIndex = 1;
            this.txtMaPhieu.TextChanged += new System.EventHandler(this.txtMaPhieu_TextChanged);
            // 
            // lblMaPhieu
            // 
            this.lblMaPhieu.AutoSize = true;
            this.lblMaPhieu.Location = new System.Drawing.Point(8, 30);
            this.lblMaPhieu.Name = "lblMaPhieu";
            this.lblMaPhieu.Size = new System.Drawing.Size(75, 20);
            this.lblMaPhieu.TabIndex = 0;
            this.lblMaPhieu.Text = "Mã Phiếu";
            this.lblMaPhieu.Click += new System.EventHandler(this.lblMaPhieu_Click);
            // 
            // lblTongTien
            // 
            this.lblTongTien.AutoSize = true;
            this.lblTongTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTongTien.ForeColor = System.Drawing.Color.Red;
            this.lblTongTien.Location = new System.Drawing.Point(12, 18);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(433, 46);
            this.lblTongTien.TabIndex = 0;
            this.lblTongTien.Text = "TỔNG THANH TOÁN:";
            this.lblTongTien.Click += new System.EventHandler(this.lblTongTien_Click);
            // 
            // cbbTrangThai
            // 
            this.cbbTrangThai.FormattingEnabled = true;
            this.cbbTrangThai.Location = new System.Drawing.Point(573, 15);
            this.cbbTrangThai.Name = "cbbTrangThai";
            this.cbbTrangThai.Size = new System.Drawing.Size(271, 28);
            this.cbbTrangThai.TabIndex = 1;
            this.cbbTrangThai.SelectedIndexChanged += new System.EventHandler(this.cbbTrangThai_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(467, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Trạng thái";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnSaveTicket
            // 
            this.btnSaveTicket.BackColor = System.Drawing.Color.Magenta;
            this.btnSaveTicket.ForeColor = System.Drawing.Color.White;
            this.btnSaveTicket.Location = new System.Drawing.Point(665, 49);
            this.btnSaveTicket.Name = "btnSaveTicket";
            this.btnSaveTicket.Size = new System.Drawing.Size(103, 32);
            this.btnSaveTicket.TabIndex = 16;
            this.btnSaveTicket.Text = "Lưu Phiếu";
            this.btnSaveTicket.UseVisualStyleBackColor = false;
            this.btnSaveTicket.Click += new System.EventHandler(this.btnSaveTicket_Click);
            // 
            // btnCreateNew
            // 
            this.btnCreateNew.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateNew.BackColor = System.Drawing.Color.SeaGreen;
            this.btnCreateNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateNew.ForeColor = System.Drawing.Color.White;
            this.btnCreateNew.Location = new System.Drawing.Point(437, 50);
            this.btnCreateNew.Name = "btnCreateNew";
            this.btnCreateNew.Size = new System.Drawing.Size(127, 31);
            this.btnCreateNew.TabIndex = 13;
            this.btnCreateNew.Text = "Tạo phiếu mới";
            this.btnCreateNew.UseVisualStyleBackColor = false;
            this.btnCreateNew.Click += new System.EventHandler(this.btnCreateNew_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrint.BackColor = System.Drawing.Color.Orange;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(571, 50);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(88, 31);
            this.btnPrint.TabIndex = 14;
            this.btnPrint.Text = "In Phiếu";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BackColor = System.Drawing.Color.IndianRed;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(774, 49);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(70, 31);
            this.btnCancel.TabIndex = 15;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // UserControlService
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlDetail);
            this.Controls.Add(this.pnlList);
            this.Controls.Add(this.panelFooter);
            this.Name = "UserControlService";
            this.Size = new System.Drawing.Size(860, 842);
            this.Load += new System.EventHandler(this.UserControlService_Load_1);
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.pnlList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTicketList)).EndInit();
            this.panelTim.ResumeLayout(false);
            this.panelTim.PerformLayout();
            this.pnlDetail.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTicketDetail)).EndInit();
            this.panelActionBar.ResumeLayout(false);
            this.panelActionBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).EndInit();
            this.groupBoxHeader.ResumeLayout(false);
            this.groupBoxHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        

        #endregion
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.DataGridView dgvTicketList;
        private System.Windows.Forms.Panel panelTim;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.TextBox txtSearchTicket;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbbTrangThai;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Panel pnlDetail;
        private System.Windows.Forms.DataGridView dgvTicketDetail;
        private System.Windows.Forms.Panel panelActionBar;
        private System.Windows.Forms.Button btnAddPart;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.Label lblPhuTung;
        private System.Windows.Forms.ComboBox cbbPhuTung;
        private System.Windows.Forms.NumericUpDown numSoLuong;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.GroupBox groupBoxHeader;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.Label lblTenKH;
        private System.Windows.Forms.TextBox txtTenKH;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.Button btnChonXe;
        private System.Windows.Forms.TextBox txtBienSo;
        private System.Windows.Forms.Label lblBienSo;
        private System.Windows.Forms.DateTimePicker dtpNgayLap;
        private System.Windows.Forms.Label lblNgayLap;
        private System.Windows.Forms.TextBox txtMaPhieu;
        private System.Windows.Forms.Label lblMaPhieu;
        private System.Windows.Forms.Button btnSaveTicket;
        private System.Windows.Forms.Button btnCreateNew;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnCancel;
    }
}
