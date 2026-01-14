namespace QuảnLiGaraOTO
{
    partial class UserControlCar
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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.cbbBrandFilter = new System.Windows.Forms.ComboBox();
            this.lblBrandFilter = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.pnlInput = new System.Windows.Forms.Panel();
            this.grpThongTinXe = new System.Windows.Forms.GroupBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtTenChuXe = new System.Windows.Forms.TextBox();
            this.txtMauSon = new System.Windows.Forms.TextBox();
            this.lblTenChuXe = new System.Windows.Forms.Label();
            this.lblMauSon = new System.Windows.Forms.Label();
            this.cbbHangXe = new System.Windows.Forms.ComboBox();
            this.lblHangXe = new System.Windows.Forms.Label();
            this.txtMauXe = new System.Windows.Forms.TextBox();
            this.lblMauXe = new System.Windows.Forms.Label();
            this.txtBienSo = new System.Windows.Forms.TextBox();
            this.lblBienSo = new System.Windows.Forms.Label();
            this.dgvCar = new System.Windows.Forms.DataGridView();
            this.pnlTop.SuspendLayout();
            this.pnlInput.SuspendLayout();
            this.grpThongTinXe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCar)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.cbbBrandFilter);
            this.pnlTop.Controls.Add(this.lblBrandFilter);
            this.pnlTop.Controls.Add(this.btnSearch);
            this.pnlTop.Controls.Add(this.txtSearch);
            this.pnlTop.Controls.Add(this.lblSearch);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(966, 100);
            this.pnlTop.TabIndex = 0;
            this.pnlTop.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTop_Paint);
            // 
            // cbbBrandFilter
            // 
            this.cbbBrandFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbBrandFilter.FormattingEnabled = true;
            this.cbbBrandFilter.Location = new System.Drawing.Point(231, 53);
            this.cbbBrandFilter.Name = "cbbBrandFilter";
            this.cbbBrandFilter.Size = new System.Drawing.Size(410, 28);
            this.cbbBrandFilter.TabIndex = 14;
            this.cbbBrandFilter.SelectedIndexChanged += new System.EventHandler(this.cbbBrandFilter_SelectedIndexChanged_1);
            // 
            // lblBrandFilter
            // 
            this.lblBrandFilter.AutoSize = true;
            this.lblBrandFilter.Location = new System.Drawing.Point(16, 56);
            this.lblBrandFilter.Name = "lblBrandFilter";
            this.lblBrandFilter.Size = new System.Drawing.Size(68, 20);
            this.lblBrandFilter.TabIndex = 13;
            this.lblBrandFilter.Text = "Hãng xe";
            this.lblBrandFilter.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.Yellow;
            this.btnSearch.ForeColor = System.Drawing.Color.Black;
            this.btnSearch.Location = new System.Drawing.Point(663, 17);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(104, 27);
            this.btnSearch.TabIndex = 6;
            this.btnSearch.Text = "Tìm kiếm ";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(231, 18);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(410, 26);
            this.txtSearch.TabIndex = 5;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(16, 18);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(191, 20);
            this.lblSearch.TabIndex = 4;
            this.lblSearch.Text = "Tìm kiếm (Biển số/Chủ xe)";
            this.lblSearch.Click += new System.EventHandler(this.lblSearch_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.BackColor = System.Drawing.Color.SeaGreen;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(116, 318);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(127, 31);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "Thêm xe mới";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEdit.BackColor = System.Drawing.Color.Orange;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(116, 366);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(127, 31);
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Text = "Sửa thông tin";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDelete.BackColor = System.Drawing.Color.IndianRed;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(262, 318);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(127, 31);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "Xóa xe";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // pnlInput
            // 
            this.pnlInput.Controls.Add(this.grpThongTinXe);
            this.pnlInput.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlInput.Location = new System.Drawing.Point(0, 100);
            this.pnlInput.Name = "pnlInput";
            this.pnlInput.Size = new System.Drawing.Size(395, 411);
            this.pnlInput.TabIndex = 2;
            this.pnlInput.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlInput_Paint);
            // 
            // grpThongTinXe
            // 
            this.grpThongTinXe.Controls.Add(this.btnSave);
            this.grpThongTinXe.Controls.Add(this.txtSDT);
            this.grpThongTinXe.Controls.Add(this.lblSDT);
            this.grpThongTinXe.Controls.Add(this.txtTenChuXe);
            this.grpThongTinXe.Controls.Add(this.txtMauSon);
            this.grpThongTinXe.Controls.Add(this.btnDelete);
            this.grpThongTinXe.Controls.Add(this.lblTenChuXe);
            this.grpThongTinXe.Controls.Add(this.btnEdit);
            this.grpThongTinXe.Controls.Add(this.lblMauSon);
            this.grpThongTinXe.Controls.Add(this.btnAdd);
            this.grpThongTinXe.Controls.Add(this.cbbHangXe);
            this.grpThongTinXe.Controls.Add(this.lblHangXe);
            this.grpThongTinXe.Controls.Add(this.txtMauXe);
            this.grpThongTinXe.Controls.Add(this.lblMauXe);
            this.grpThongTinXe.Controls.Add(this.txtBienSo);
            this.grpThongTinXe.Controls.Add(this.lblBienSo);
            this.grpThongTinXe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpThongTinXe.Location = new System.Drawing.Point(0, 0);
            this.grpThongTinXe.Name = "grpThongTinXe";
            this.grpThongTinXe.Size = new System.Drawing.Size(395, 411);
            this.grpThongTinXe.TabIndex = 0;
            this.grpThongTinXe.TabStop = false;
            this.grpThongTinXe.Text = "Thông tin chi tiết";
            this.grpThongTinXe.Enter += new System.EventHandler(this.grpThongTinXe_Enter);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Magenta;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(262, 366);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(127, 32);
            this.btnSave.TabIndex = 12;
            this.btnSave.Text = "Lưu xe";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(116, 275);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(273, 26);
            this.txtSDT.TabIndex = 11;
            this.txtSDT.TextChanged += new System.EventHandler(this.txtSDT_TextChanged);
            // 
            // lblSDT
            // 
            this.lblSDT.AutoSize = true;
            this.lblSDT.Location = new System.Drawing.Point(6, 275);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(102, 20);
            this.lblSDT.TabIndex = 10;
            this.lblSDT.Text = "Số điện thoại";
            this.lblSDT.Click += new System.EventHandler(this.lblSDT_Click);
            // 
            // txtTenChuXe
            // 
            this.txtTenChuXe.Location = new System.Drawing.Point(116, 226);
            this.txtTenChuXe.Name = "txtTenChuXe";
            this.txtTenChuXe.Size = new System.Drawing.Size(273, 26);
            this.txtTenChuXe.TabIndex = 9;
            this.txtTenChuXe.TextChanged += new System.EventHandler(this.txtTenChuXe_TextChanged);
            // 
            // txtMauSon
            // 
            this.txtMauSon.Location = new System.Drawing.Point(116, 180);
            this.txtMauSon.Name = "txtMauSon";
            this.txtMauSon.Size = new System.Drawing.Size(273, 26);
            this.txtMauSon.TabIndex = 8;
            this.txtMauSon.TextChanged += new System.EventHandler(this.txtMauSon_TextChanged);
            // 
            // lblTenChuXe
            // 
            this.lblTenChuXe.AutoSize = true;
            this.lblTenChuXe.Location = new System.Drawing.Point(6, 226);
            this.lblTenChuXe.Name = "lblTenChuXe";
            this.lblTenChuXe.Size = new System.Drawing.Size(58, 20);
            this.lblTenChuXe.TabIndex = 7;
            this.lblTenChuXe.Text = "Chủ xe";
            this.lblTenChuXe.Click += new System.EventHandler(this.lblTenChuXe_Click);
            // 
            // lblMauSon
            // 
            this.lblMauSon.AutoSize = true;
            this.lblMauSon.Location = new System.Drawing.Point(6, 180);
            this.lblMauSon.Name = "lblMauSon";
            this.lblMauSon.Size = new System.Drawing.Size(70, 20);
            this.lblMauSon.TabIndex = 6;
            this.lblMauSon.Text = "Màu sơn";
            this.lblMauSon.Click += new System.EventHandler(this.label1_Click);
            // 
            // cbbHangXe
            // 
            this.cbbHangXe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbHangXe.FormattingEnabled = true;
            this.cbbHangXe.Location = new System.Drawing.Point(116, 86);
            this.cbbHangXe.Name = "cbbHangXe";
            this.cbbHangXe.Size = new System.Drawing.Size(273, 28);
            this.cbbHangXe.TabIndex = 5;
            this.cbbHangXe.SelectedIndexChanged += new System.EventHandler(this.cbbHangXe_SelectedIndexChanged);
            // 
            // lblHangXe
            // 
            this.lblHangXe.AutoSize = true;
            this.lblHangXe.Location = new System.Drawing.Point(6, 86);
            this.lblHangXe.Name = "lblHangXe";
            this.lblHangXe.Size = new System.Drawing.Size(68, 20);
            this.lblHangXe.TabIndex = 4;
            this.lblHangXe.Text = "Hãng xe";
            this.lblHangXe.Click += new System.EventHandler(this.lblHangXe_Click);
            // 
            // txtMauXe
            // 
            this.txtMauXe.Location = new System.Drawing.Point(116, 131);
            this.txtMauXe.Name = "txtMauXe";
            this.txtMauXe.Size = new System.Drawing.Size(273, 26);
            this.txtMauXe.TabIndex = 3;
            this.txtMauXe.TextChanged += new System.EventHandler(this.txtMauXe_TextChanged);
            // 
            // lblMauXe
            // 
            this.lblMauXe.AutoSize = true;
            this.lblMauXe.Location = new System.Drawing.Point(6, 131);
            this.lblMauXe.Name = "lblMauXe";
            this.lblMauXe.Size = new System.Drawing.Size(60, 20);
            this.lblMauXe.TabIndex = 2;
            this.lblMauXe.Text = "Mẫu xe";
            this.lblMauXe.Click += new System.EventHandler(this.lblMauXe_Click);
            // 
            // txtBienSo
            // 
            this.txtBienSo.Location = new System.Drawing.Point(116, 42);
            this.txtBienSo.Name = "txtBienSo";
            this.txtBienSo.Size = new System.Drawing.Size(273, 26);
            this.txtBienSo.TabIndex = 1;
            this.txtBienSo.TextChanged += new System.EventHandler(this.txtBienSo_TextChanged);
            // 
            // lblBienSo
            // 
            this.lblBienSo.AutoSize = true;
            this.lblBienSo.Location = new System.Drawing.Point(6, 42);
            this.lblBienSo.Name = "lblBienSo";
            this.lblBienSo.Size = new System.Drawing.Size(82, 20);
            this.lblBienSo.TabIndex = 0;
            this.lblBienSo.Text = "Biển số xe";
            this.lblBienSo.Click += new System.EventHandler(this.lblBienSo_Click);
            // 
            // dgvCar
            // 
            this.dgvCar.AllowUserToAddRows = false;
            this.dgvCar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCar.Location = new System.Drawing.Point(395, 100);
            this.dgvCar.MultiSelect = false;
            this.dgvCar.Name = "dgvCar";
            this.dgvCar.ReadOnly = true;
            this.dgvCar.RowHeadersVisible = false;
            this.dgvCar.RowHeadersWidth = 62;
            this.dgvCar.RowTemplate.Height = 28;
            this.dgvCar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCar.Size = new System.Drawing.Size(571, 411);
            this.dgvCar.TabIndex = 3;
            this.dgvCar.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCar_CellContentClick_1);
            // 
            // UserControlCar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgvCar);
            this.Controls.Add(this.pnlInput);
            this.Controls.Add(this.pnlTop);
            this.Name = "UserControlCar";
            this.Size = new System.Drawing.Size(966, 511);
            this.Load += new System.EventHandler(this.UserControlCar_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlInput.ResumeLayout(false);
            this.grpThongTinXe.ResumeLayout(false);
            this.grpThongTinXe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.GroupBox grpThongTinXe;
        private System.Windows.Forms.DataGridView dgvCar;
        private System.Windows.Forms.Label lblBienSo;
        private System.Windows.Forms.Label lblMauXe;
        private System.Windows.Forms.TextBox txtBienSo;
        private System.Windows.Forms.Label lblMauSon;
        private System.Windows.Forms.ComboBox cbbHangXe;
        private System.Windows.Forms.Label lblHangXe;
        private System.Windows.Forms.TextBox txtMauXe;
        private System.Windows.Forms.Label lblTenChuXe;
        private System.Windows.Forms.TextBox txtMauSon;
        private System.Windows.Forms.TextBox txtTenChuXe;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ComboBox cbbBrandFilter;
        private System.Windows.Forms.Label lblBrandFilter;
    }
}
