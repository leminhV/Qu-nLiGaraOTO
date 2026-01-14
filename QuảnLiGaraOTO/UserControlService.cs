using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using QuảnLiGaraOTO.BLL;
using QuảnLiGaraOTO.DTO;

namespace QuảnLiGaraOTO
{
    public partial class UserControlService : UserControl
    {
        // 1. Khai báo các BLL
        private readonly ServiceBLL _serviceBLL = new ServiceBLL();
        private readonly InventoryBLL _inventoryBLL = new InventoryBLL();
        private readonly CarBLL _carBLL = new CarBLL();
        private readonly CustomerBLL _custBLL = new CustomerBLL();

        // 2. Các bảng dữ liệu tạm
        private DataTable _dtChiTietHienTai; // Lưu chi tiết phụ tùng của phiếu đang soạn
        private DataTable _dtPartsCatalog;   // Danh sách phụ tùng trong kho

        public UserControlService()
        {
            InitializeComponent();
        }

        // --- SỰ KIỆN LOAD (Đã sửa tên thành _1 cho khớp Designer) ---
        private void UserControlService_Load_1(object sender, EventArgs e)
        {
            InitDetailTable();    // Tạo bảng chi tiết rỗng
            LoadCatalogs();       // Tải dữ liệu kho & xe
            LoadHistory();        // Tải lịch sử phiếu sửa
            btnCreateNew_Click(sender, e); // Reset form về trạng thái tạo mới
        }

        // Tạo cấu trúc bảng chi tiết phụ tùng (trên lưới nhỏ bên dưới)
        private void InitDetailTable()
        {
            _dtChiTietHienTai = new DataTable();
            _dtChiTietHienTai.Columns.Add("IdPT", typeof(int)); // ID phụ tùng ẩn
            _dtChiTietHienTai.Columns.Add("Tên phụ tùng");
            _dtChiTietHienTai.Columns.Add("Số lượng", typeof(int));
            _dtChiTietHienTai.Columns.Add("Đơn giá", typeof(decimal));
            _dtChiTietHienTai.Columns.Add("Thành tiền", typeof(decimal));

            dgvTicketDetail.DataSource = _dtChiTietHienTai;
            dgvTicketDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTicketDetail.RowHeadersVisible = false;
            dgvTicketDetail.AllowUserToAddRows = false;

            // Định dạng hiển thị tiền
            if (dgvTicketDetail.Columns["Đơn giá"] != null)
                dgvTicketDetail.Columns["Đơn giá"].DefaultCellStyle.Format = "N0";
            if (dgvTicketDetail.Columns["Thành tiền"] != null)
                dgvTicketDetail.Columns["Thành tiền"].DefaultCellStyle.Format = "N0";

            // Ẩn cột ID phụ tùng
            if (dgvTicketDetail.Columns["IdPT"] != null)
                dgvTicketDetail.Columns["IdPT"].Visible = false;
        }

        // Tải danh sách phụ tùng vào ComboBox
        private void LoadCatalogs()
        {
            try
            {
                _inventoryBLL.Load();
                _carBLL.Load();
                _custBLL.Load(); // load customers so owner lookup works

                _dtPartsCatalog = _inventoryBLL.GetTable();
                if (_dtPartsCatalog != null)
                {
                    cbbPhuTung.DataSource = _dtPartsCatalog;
                    cbbPhuTung.DisplayMember = "PartName";
                    cbbPhuTung.ValueMember = "Id";
                    cbbPhuTung.SelectedIndex = -1;
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải danh mục: " + ex.Message); }
        }

        // Tải danh sách phiếu sửa chữa (Lưới lớn bên trái)
        private void LoadHistory()
        {
            try
            {
                _serviceBLL.Load();
                dgvTicketList.DataSource = _serviceBLL.GetTable();

                // Đặt tên cột tiếng Việt cho đẹp
                if (dgvTicketList.Columns["Id"] != null) dgvTicketList.Columns["Id"].HeaderText = "Mã Phiếu";
                if (dgvTicketList.Columns["CarId"] != null) dgvTicketList.Columns["CarId"].HeaderText = "Mã Xe";
                if (dgvTicketList.Columns["Description"] != null) dgvTicketList.Columns["Description"].HeaderText = "Nội dung";
                if (dgvTicketList.Columns["ServiceDate"] != null) dgvTicketList.Columns["ServiceDate"].HeaderText = "Ngày lập";
                if (dgvTicketList.Columns["Cost"] != null)
                {
                    dgvTicketList.Columns["Cost"].HeaderText = "Tổng tiền";
                    dgvTicketList.Columns["Cost"].DefaultCellStyle.Format = "N0";
                }
                if (dgvTicketList.Columns["Status"] != null) dgvTicketList.Columns["Status"].HeaderText = "Trạng thái";
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải lịch sử: " + ex.Message); }
        }

        // --- NÚT TẠO MỚI ---
        private void btnCreateNew_Click(object sender, EventArgs e)
        {
            // Reset các ô nhập liệu
            txtMaPhieu.Text = "";
            dtpNgayLap.Value = DateTime.Now;
            txtBienSo.Clear();
            txtTenKH.Clear();
            txtSDT.Clear();
            txtGhiChu.Clear();

            cbbPhuTung.SelectedIndex = -1;
            numSoLuong.Value = 1;
            txtDonGia.Text = "0";

            _dtChiTietHienTai.Clear(); // Xóa lưới chi tiết phụ tùng
            UpdateTotalMoney();

            // Bật các nút
            txtBienSo.Enabled = true;
            btnChonXe.Enabled = true;
            panelActionBar.Enabled = true;
            btnSaveTicket.Enabled = true;

            // Load lại combobox trạng thái
            cbbTrangThai.Items.Clear();
            cbbTrangThai.Items.AddRange(new string[] { "Đang sửa", "Hoàn thành", "Hủy" });
            cbbTrangThai.SelectedIndex = 0; // Mặc định là Đang sửa
        }

        // --- NÚT TÌM XE ---
        private void btnChonXe_Click(object sender, EventArgs e)
        {
            string inputBienSo = txtBienSo.Text.Trim();
            if (string.IsNullOrEmpty(inputBienSo))
            {
                MessageBox.Show("Vui lòng nhập biển số!", "Thông báo");
                return;
            }

            var carTable = _carBLL.GetTable();
            var row = carTable?.AsEnumerable()
                .FirstOrDefault(r => !r.IsNull("LicensePlate") && r.Field<string>("LicensePlate").Equals(inputBienSo, StringComparison.OrdinalIgnoreCase));

            if (row != null)
            {
                // Show model to user as before
                MessageBox.Show("Đã tìm thấy xe: " + (row.Table.Columns.Contains("Model") && !row.IsNull("Model") ? row.Field<string>("Model") : string.Empty));
                txtBienSo.Enabled = false; // Khóa lại không cho sửa biển số

                // Resolve customer id -> name & phone
                if (row.Table.Columns.Contains("CustomerId") && !row.IsNull("CustomerId"))
                {
                    int custId;
                    try { custId = row.Field<int>("CustomerId"); }
                    catch { custId = 0; }

                    if (custId != 0)
                    {
                        var custTable = _custBLL.GetTable();
                        var custRow = custTable?.AsEnumerable()
                            .FirstOrDefault(r => !r.IsNull("Id") && r.Field<int>("Id") == custId);

                        if (custRow != null)
                        {
                            txtTenKH.Text = custRow.Table.Columns.Contains("Name") && !custRow.IsNull("Name") ? custRow.Field<string>("Name") : string.Empty;
                            txtSDT.Text = custRow.Table.Columns.Contains("Phone") && !custRow.IsNull("Phone") ? custRow.Field<string>("Phone") : string.Empty;
                            return;
                        }
                    }
                }

                // If no customer linked, clear owner fields (or keep user input)
                txtTenKH.Text = string.Empty;
                txtSDT.Text = string.Empty;
            }
            else
            {
                MessageBox.Show("Không tìm thấy xe! Vui lòng thêm xe mới trước.", "Thông báo");
            }
        }

        // --- CHỌN PHỤ TÙNG -> HIỆN GIÁ ---
        private void cbbPhuTung_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbPhuTung.SelectedIndex >= 0 && cbbPhuTung.SelectedValue is int)
            {
                int partId = (int)cbbPhuTung.SelectedValue;
                var partRow = _dtPartsCatalog.AsEnumerable().FirstOrDefault(r => r.Field<int>("Id") == partId);
                if (partRow != null)
                {
                    decimal price = partRow.Field<decimal>("UnitPrice");
                    txtDonGia.Text = price.ToString("N0");
                }
            }
        }

        // --- NÚT THÊM PHỤ TÙNG VÀO PHIẾU ---
        private void btnAddPart_Click(object sender, EventArgs e)
        {
            if (cbbPhuTung.SelectedIndex < 0) return;

            int partId = (int)cbbPhuTung.SelectedValue;
            string tenPT = cbbPhuTung.Text;
            int soLuong = (int)numSoLuong.Value;

            // Lấy giá trị tiền từ textbox (bỏ dấu phẩy nếu có)
            decimal donGia = 0;
            decimal.TryParse(txtDonGia.Text.Replace(",", "").Replace(".", ""), out donGia);

            decimal thanhTien = soLuong * donGia;

            // Kiểm tra xem phụ tùng đã có trong lưới chưa
            var existing = _dtChiTietHienTai.AsEnumerable()
                .FirstOrDefault(r => r.Field<int>("IdPT") == partId);

            if (existing != null)
            {
                // Nếu có rồi thì cộng dồn số lượng
                int slCu = existing.Field<int>("Số lượng");
                existing["Số lượng"] = slCu + soLuong;
                existing["Thành tiền"] = (slCu + soLuong) * donGia;
            }
            else
            {
                // Chưa có thì thêm dòng mới
                _dtChiTietHienTai.Rows.Add(partId, tenPT, soLuong, donGia, thanhTien);
            }

            UpdateTotalMoney();
        }

        private void UpdateTotalMoney()
        {
            decimal total = 0;
            foreach (DataRow row in _dtChiTietHienTai.Rows)
            {
                if (row.RowState != DataRowState.Deleted)
                    total += Convert.ToDecimal(row["Thành tiền"]);
            }
            lblTongTien.Text = total.ToString("N0") + " VNĐ";
            lblTongTien.Tag = total; // Lưu giá trị số vào Tag để dùng sau
        }

        // --- NÚT LƯU PHIẾU ---
        private void btnSaveTicket_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBienSo.Text))
            {
                MessageBox.Show("Chưa nhập biển số xe!", "Cảnh báo");
                return;
            }

            try
            {
                // 1. Tìm ID Xe từ biển số
                int carId = 0;
                var carTable = _carBLL.GetTable();
                var carRow = carTable?.AsEnumerable()
                    .FirstOrDefault(r => r.Field<string>("LicensePlate").ToLower() == txtBienSo.Text.Trim().ToLower());

                if (carRow != null)
                    carId = carRow.Field<int>("Id");
                else
                {
                    // Nếu chưa có xe, tự động thêm xe mới (tuỳ chọn, ở đây ta bắt lỗi)
                    MessageBox.Show("Biển số xe chưa tồn tại trong hệ thống!", "Lỗi");
                    return;
                }

                // 2. Tạo mô tả từ danh sách phụ tùng
                decimal total = Convert.ToDecimal(lblTongTien.Tag ?? 0);
                string desc = txtGhiChu.Text + " | PT: " + string.Join(", ",
                    _dtChiTietHienTai.AsEnumerable().Select(r => r.Field<string>("Tên phụ tùng") + " x" + r.Field<int>("Số lượng")));

                // 3. Tạo DTO
                var rec = new ServiceRecord
                {
                    CarId = carId,
                    Description = desc,
                    ServiceDate = dtpNgayLap.Value,
                    Cost = total,
                    Status = cbbTrangThai.Text // Lưu trạng thái
                };

                // 4. Gọi BLL Lưu
                if (string.IsNullOrEmpty(txtMaPhieu.Text))
                {
                    _serviceBLL.Add(rec); // Thêm mới
                }
                else
                {
                    rec.Id = int.Parse(txtMaPhieu.Text);
                    _serviceBLL.Update(rec); // Cập nhật
                }

                _serviceBLL.SaveChanges();
                MessageBox.Show("Lưu phiếu thành công!");

                LoadHistory(); // Tải lại danh sách
                btnCreateNew_Click(sender, e); // Reset form
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu phiếu: " + ex.Message);
            }
        }

        // --- CÁC SỰ KIỆN KHÁC (GIỮ NGUYÊN ĐỂ TRÁNH LỖI DESIGNER) ---
        private void dgvTicketList_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            // Khi click vào lưới lịch sử -> hiện lại thông tin
            if (e.RowIndex >= 0 && dgvTicketList.Rows.Count > e.RowIndex)
            {
                DataGridViewRow row = dgvTicketList.Rows[e.RowIndex];
                if (row.Cells["Id"].Value == null) return;

                txtMaPhieu.Text = row.Cells["Id"].Value.ToString();

                // Hiển thị lại biển số xe (cần tìm ngược từ CarId)
                int cId = Convert.ToInt32(row.Cells["CarId"].Value);
                DataRow[] cars = _carBLL.GetTable().Select("Id=" + cId);
                if (cars.Length > 0)
                {
                    txtBienSo.Text = cars[0]["LicensePlate"].ToString();

                    // Resolve customer from car row
                    if (cars[0].Table.Columns.Contains("CustomerId") && !cars[0].IsNull("CustomerId"))
                    {
                        int custId;
                        try { custId = cars[0].Field<int>("CustomerId"); }
                        catch { custId = 0; }

                        if (custId != 0)
                        {
                            var custTable = _custBLL.GetTable();
                            var custRow = custTable?.AsEnumerable()
                                .FirstOrDefault(r => !r.IsNull("Id") && r.Field<int>("Id") == custId);

                            if (custRow != null)
                            {
                                txtTenKH.Text = custRow.Table.Columns.Contains("Name") && !custRow.IsNull("Name") ? custRow.Field<string>("Name") : string.Empty;
                                txtSDT.Text = custRow.Table.Columns.Contains("Phone") && !custRow.IsNull("Phone") ? custRow.Field<string>("Phone") : string.Empty;
                            }
                            else
                            {
                                txtTenKH.Text = string.Empty;
                                txtSDT.Text = string.Empty;
                            }
                        }
                        else
                        {
                            txtTenKH.Text = string.Empty;
                            txtSDT.Text = string.Empty;
                        }
                    }
                    else
                    {
                        txtTenKH.Text = string.Empty;
                        txtSDT.Text = string.Empty;
                    }
                }

                dtpNgayLap.Value = Convert.ToDateTime(row.Cells["ServiceDate"].Value);

                // Description stored as: <notes> | PT: <parts list>
                var descVal = row.Cells["Description"].Value;
                string descText = descVal == null ? string.Empty : descVal.ToString();
                // extract notes part before " | PT:" if present
                var split = descText.Split(new string[] { " | PT:" }, StringSplitOptions.None);
                txtGhiChu.Text = split.Length > 0 ? split[0].Trim() : descText;

                lblTongTien.Text = Convert.ToDecimal(row.Cells["Cost"].Value).ToString("N0") + " VNĐ";
                if (row.Cells["Status"] != null && row.Cells["Status"].Value != null)
                    cbbTrangThai.Text = row.Cells["Status"].Value.ToString();

                // Khóa các nút để chỉ xem/sửa
                txtBienSo.Enabled = false;
                btnChonXe.Enabled = false;
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            // Tìm kiếm đơn giản
            string keyword = txtSearchTicket.Text;
            dgvTicketList.DataSource = _serviceBLL.Search(keyword);
        }

        private void txtSearchTicket_TextChanged(object sender, EventArgs e) { }
        private void lblSearch_Click_1(object sender, EventArgs e) { }
        private void panelFooter_Paint(object sender, PaintEventArgs e) { }
        private void pnlList_Paint_1(object sender, PaintEventArgs e) { }
        private void panelTim_Paint_1(object sender, PaintEventArgs e) { }
        private void dtpToDate_ValueChanged(object sender, EventArgs e) { }
        private void dtpFromDate_ValueChanged(object sender, EventArgs e) { }
        private void lblFromDate_Click(object sender, EventArgs e) { }
        private void lblToDate_Click(object sender, EventArgs e) { }
        private void btnSearch_Click(object sender, EventArgs e) { btnFilter_Click(sender, e); }
        private void txtDonGia_TextChanged(object sender, EventArgs e) { }
        private void lblDonGia_Click(object sender, EventArgs e) { }
        private void lblPhuTung_Click(object sender, EventArgs e) { }
        private void numSoLuong_ValueChanged(object sender, EventArgs e) { }
        private void lblSoLuong_Click(object sender, EventArgs e) { }
        private void groupBoxHeader_Enter_1(object sender, EventArgs e) { }
        private void GhiChu_TextChanged(object sender, EventArgs e) { }
        private void lblGhiChu_Click(object sender, EventArgs e) { }
        private void lblTenKH_Click(object sender, EventArgs e) { }
        private void txtTenKH_TextChanged(object sender, EventArgs e) { }
        private void txtSDT_TextChanged(object sender, EventArgs e) { }
        private void lblSDT_Click(object sender, EventArgs e) { }
        private void txtBienSo_TextChanged(object sender, EventArgs e) { }
        private void lblBienSo_Click(object sender, EventArgs e) { }
        private void dtpNgayLap_ValueChanged(object sender, EventArgs e) { }
        private void lblNgayLap_Click(object sender, EventArgs e) { }
        private void txtMaPhieu_TextChanged(object sender, EventArgs e) { }
        private void lblMaPhieu_Click(object sender, EventArgs e) { }
        private void lblTongTien_Click(object sender, EventArgs e) { }
        private void cbbTrangThai_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void btnCancel_Click(object sender, EventArgs e) { btnCreateNew_Click(sender, e); }
        private void dgvTicketDetail_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void panelActionBar_Paint_1(object sender, PaintEventArgs e) { }
        private void btnPrint_Click(object sender, EventArgs e) { MessageBox.Show("Tính năng in đang phát triển!"); }
    }
}