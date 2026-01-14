using System;
using System.Collections.Generic;
using System.Data;
using System.Linq; // Cần thiết để dùng hàm tìm kiếm dữ liệu (FirstOrDefault)
using System.Windows.Forms;
using QuảnLiGaraOTO.BLL;
using QuảnLiGaraOTO.DTO;

namespace QuảnLiGaraOTO
{
    public partial class UserControlCar : UserControl
    {
        // BLL instances
        private readonly CarBLL _carBLL = new CarBLL();
        private readonly CustomerBLL _custBLL = new CustomerBLL();

        // Underlying tables
        private DataTable _carTable;      // raw table from DAL/BLL (Id, LicensePlate, Model, Brand, Color, CustomerId)
        private DataTable _displayTable;  // table formatted for UI (Id hidden, Biển số, Chủ xe, Hãng xe, Mẫu xe, Màu sơn, Điện thoại)

        private bool _isEditMode = false; // false = Add, true = Edit

        public UserControlCar()
        {
            InitializeComponent();
        }

        private void UserControlCar_Load(object sender, EventArgs e)
        {
            LoadComboBoxData();
            LoadData();            // load from BLL (which loads from DAL once)
            ResetInputState();
        }

        private void LoadData()
        {
            try
            {
                // load customers first to make sure lookup table is ready
                _custBLL.Load();
                _carBLL.Load();

                _carTable = _carBLL.GetTable();
                BuildDisplayTable();
                BindGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // fallback to empty tables so UI doesn't crash
                _carTable = new DataTable();
                _displayTable = new DataTable();
                BindGrid();
            }
        }

        private void BuildDisplayTable()
        {
            // Create a fresh display table
            _displayTable = new DataTable();
            _displayTable.Columns.Add("Id", typeof(int)); // hidden PK mapping to underlying table
            _displayTable.Columns.Add("Biển số", typeof(string));
            _displayTable.Columns.Add("Chủ xe", typeof(string));
            _displayTable.Columns.Add("Hãng xe", typeof(string));
            _displayTable.Columns.Add("Mẫu xe", typeof(string));
            _displayTable.Columns.Add("Màu sơn", typeof(string));
            _displayTable.Columns.Add("Điện thoại", typeof(string));

            // Fill display table by joining car rows with customer table in-memory
            var custTable = _custBLL.GetTable();
            bool hasCustomers = custTable != null && custTable.Rows.Count > 0;

            foreach (DataRow carRow in _carTable.Rows)
            {
                if (carRow.RowState == DataRowState.Deleted) continue;

                int id = carRow.Table.Columns.Contains("Id") && !carRow.IsNull("Id") ? carRow.Field<int>("Id") : 0;
                string license = carRow.Table.Columns.Contains("LicensePlate") ? carRow.Field<string>("LicensePlate") ?? string.Empty : string.Empty;
                string model = carRow.Table.Columns.Contains("Model") && !carRow.IsNull("Model") ? carRow.Field<string>("Model") ?? string.Empty : string.Empty;
                string brand = carRow.Table.Columns.Contains("Brand") && !carRow.IsNull("Brand") ? carRow.Field<string>("Brand") ?? string.Empty : string.Empty;
                string color = carRow.Table.Columns.Contains("Color") && !carRow.IsNull("Color") ? carRow.Field<string>("Color") ?? string.Empty : string.Empty;

                int custId = 0;
                if (carRow.Table.Columns.Contains("CustomerId") && !carRow.IsNull("CustomerId"))
                {
                    // safe convert for int
                    try { custId = carRow.Field<int>("CustomerId"); }
                    catch { custId = 0; }
                }

                string custName = string.Empty;
                string custPhone = string.Empty;

                if (custId != 0 && hasCustomers)
                {
                    // find customer by Id safely
                    DataRow cust = custTable.AsEnumerable().FirstOrDefault(r =>
                        !r.IsNull("Id") && r.Field<int>("Id") == custId);

                    if (cust != null)
                    {
                        custName = cust.Table.Columns.Contains("Name") && !cust.IsNull("Name") ? cust.Field<string>("Name") ?? string.Empty : string.Empty;
                        custPhone = cust.Table.Columns.Contains("Phone") && !cust.IsNull("Phone") ? cust.Field<string>("Phone") ?? string.Empty : string.Empty;
                    }
                }

                _displayTable.Rows.Add(id, license, custName, brand, model, color, custPhone);
            }
        }

        private void BindGrid()
        {
            dgvCar.DataSource = _displayTable;
            // Hide internal Id column
            if (dgvCar.Columns["Id"] != null) dgvCar.Columns["Id"].Visible = false;

            // Configure grid
            dgvCar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCar.AllowUserToAddRows = false;
            dgvCar.ReadOnly = true;
            dgvCar.RowHeadersVisible = false;
        }

        private void LoadComboBoxData()
        {
            // brands still for user convenience (not stored in current DAL schema)
            cbbBrandFilter.Items.Clear();
            cbbBrandFilter.Items.Add("Tất cả");
            cbbBrandFilter.Items.AddRange(new string[] { "Toyota", "Mazda", "Ford", "Honda", "Mercedes", "Kia" });
            cbbBrandFilter.SelectedIndex = 0;

            cbbHangXe.Items.Clear();
            cbbHangXe.Items.AddRange(new string[] { "Toyota", "Mazda", "Ford", "Honda", "Mercedes", "Kia", "Hyundai", "BMW" });
        }

        // When user clicks a row, populate input fields
        private void dgvCar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCar.Rows.Count > e.RowIndex)
            {
                DataGridViewRow row = dgvCar.Rows[e.RowIndex];
                txtBienSo.Text = row.Cells["Biển số"].Value?.ToString() ?? string.Empty;
                txtTenChuXe.Text = row.Cells["Chủ xe"].Value?.ToString() ?? string.Empty;
                // brand and model
                string brand = row.Cells["Hãng xe"].Value?.ToString() ?? string.Empty;
                string model = row.Cells["Mẫu xe"].Value?.ToString() ?? string.Empty;
                string color = row.Cells["Màu sơn"].Value?.ToString() ?? string.Empty;
                txtMauXe.Text = model;
                txtMauSon.Text = color;

                // select brand in combobox if exists, otherwise clear / show text
                if (!string.IsNullOrEmpty(brand))
                {
                    int idx = cbbHangXe.Items.IndexOf(brand);
                    if (idx >= 0) cbbHangXe.SelectedIndex = idx;
                    else { cbbHangXe.SelectedIndex = -1; cbbHangXe.Text = brand; }
                }
                else
                {
                    cbbHangXe.SelectedIndex = -1;
                    cbbHangXe.Text = string.Empty;
                }

                txtSDT.Text = row.Cells["Điện thoại"].Value?.ToString() ?? string.Empty;

                _isEditMode = true;
                SetInputEnable(true);
                txtBienSo.Enabled = false; // license is treated as key for edit
                btnSave.Text = "Cập nhật";
                btnSave.Enabled = true;
            }
        }

        // Add new
        private void btnAdd_Click(object sender, EventArgs e)
        {
            ResetInputState();
            _isEditMode = false;
            SetInputEnable(true);
            txtBienSo.Enabled = true;
            btnSave.Text = "Lưu mới";
            btnSave.Enabled = true;
            txtBienSo.Focus();
        }

        // Save (Add or Update) using BLL
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBienSo.Text) || string.IsNullOrWhiteSpace(txtTenChuXe.Text))
            {
                MessageBox.Show("Vui lòng nhập Biển số và Tên chủ xe!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Resolve CustomerId by name or phone; if not found, leave as 0
                int customerId = FindCustomerIdByNameOrPhone(txtTenChuXe.Text.Trim(), txtSDT.Text.Trim());

                // If owner entered but not found in Customers, create a new customer record
                if (customerId == 0 && (!string.IsNullOrWhiteSpace(txtTenChuXe.Text) || !string.IsNullOrWhiteSpace(txtSDT.Text)))
                {
                    var newCustomer = new Customer
                    {
                        Name = txtTenChuXe.Text.Trim(),
                        Phone = txtSDT.Text.Trim(),
                        Address = string.Empty
                    };

                    _custBLL.Add(newCustomer);
                    _custBLL.SaveChanges();

                    // Reload customer table so we can resolve the real Id assigned by DB
                    _custBLL.Load();
                    customerId = FindCustomerIdByNameOrPhone(txtTenChuXe.Text.Trim(), txtSDT.Text.Trim());
                }

                if (!_isEditMode)
                {
                    // Check duplicate license in underlying car table
                    bool exists = _carTable.AsEnumerable().Any(r => string.Equals(r.Field<string>("LicensePlate"), txtBienSo.Text.Trim(), StringComparison.OrdinalIgnoreCase));
                    if (exists)
                    {
                        MessageBox.Show("Biển số này đã tồn tại trong hệ thống!", "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var newCar = new Car
                    {
                        LicensePlate = txtBienSo.Text.Trim(),
                        Model = txtMauXe.Text.Trim(),
                        Brand = cbbHangXe.SelectedItem?.ToString() ?? "", // Lấy từ ComboBox Hãng xe
                        Color = txtMauSon.Text.Trim(),                   // Lấy từ TextBox Màu sơn
                        CustomerId = customerId
                    };

                    _carBLL.Add(newCar);
                    _carBLL.SaveChanges();
                    MessageBox.Show("Thêm xe thành công!");
                }
                else
                {
                    // Update existing: find Id from selected display row
                    if (dgvCar.SelectedRows.Count == 0)
                    {
                        MessageBox.Show("Vui lòng chọn xe để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    int selectedId = Convert.ToInt32(dgvCar.SelectedRows[0].Cells["Id"].Value);
                    var updCar = new Car
                    {
                        Id = selectedId,
                        LicensePlate = txtBienSo.Text.Trim(),
                        Model = txtMauXe.Text.Trim(),
                        Brand = cbbHangXe.SelectedItem?.ToString() ?? "",
                        Color = txtMauSon.Text.Trim(),
                        CustomerId = customerId
                    };

                    _carBLL.Update(updCar);
                    _carBLL.SaveChanges();
                    MessageBox.Show("Cập nhật thông tin thành công!");
                }

                // Refresh from BLL (rebuild display table)
                LoadData();
                ResetInputState();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Delete
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo");
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa các xe đã chọn?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                var ids = new List<int>();
                foreach (DataGridViewRow dgvRow in dgvCar.SelectedRows)
                {
                    ids.Add(Convert.ToInt32(dgvRow.Cells["Id"].Value));
                }

                foreach (int id in ids)
                {
                    _carBLL.Delete(id);
                }

                _carBLL.SaveChanges();
                LoadData();
                ResetInputState();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCar.SelectedRows.Count > 0)
            {
                dgvCar_CellClick(sender, new DataGridViewCellEventArgs(0, dgvCar.SelectedRows[0].Index));
                MessageBox.Show("Mời bạn sửa thông tin ở bảng bên phải, sau đó bấm Lưu.");
            }
            else
            {
                MessageBox.Show("Vui lòng chọn xe cần sửa!");
            }
        }

        // Filter / Search (operate on display table)
        private void FilterData()
        {
            string keyword = txtSearch.Text.Trim().Replace("'", "''");
            string brandFilter = cbbBrandFilter.SelectedItem?.ToString() ?? "Tất cả";

            var filters = new List<string>();
            if (!string.IsNullOrEmpty(keyword))
                filters.Add($"([Biển số] LIKE '%{keyword}%' OR [Chủ xe] LIKE '%{keyword}%')");
            if (brandFilter != "Tất cả")
                filters.Add($"[Hãng xe] LIKE '%{brandFilter}%'"); // filter against Brand column

            string finalFilter = string.Join(" AND ", filters);
            _displayTable.DefaultView.RowFilter = finalFilter;
            dgvCar.DataSource = _displayTable.DefaultView;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) { FilterData(); }
        private void cbbBrandFilter_SelectedIndexChanged(object sender, EventArgs e) { FilterData(); }

        // Helpers
        private void ResetInputState()
        {
            txtBienSo.Clear();
            txtTenChuXe.Clear();
            txtMauXe.Clear();
            txtMauSon.Clear();
            txtSDT.Clear();
            cbbHangXe.SelectedIndex = -1;

            SetInputEnable(false);
            btnSave.Text = "Lưu";
            btnSave.Enabled = false;
            dgvCar.ClearSelection();
            _isEditMode = false;
        }

        private void SetInputEnable(bool enable)
        {
            txtBienSo.Enabled = enable;
            txtTenChuXe.Enabled = enable;
            txtMauXe.Enabled = enable;
            txtMauSon.Enabled = enable;
            txtSDT.Enabled = enable;
            cbbHangXe.Enabled = enable;
        }

        // Try find existing customer by name or phone; return 0 when not found
        private int FindCustomerIdByNameOrPhone(string name, string phone)
        {
            var custTable = _custBLL.GetTable();
            if (custTable == null || custTable.Rows.Count == 0) return 0;

            var row = custTable.AsEnumerable()
                .FirstOrDefault(r => !string.IsNullOrEmpty(phone) && r.Field<string>("Phone") == phone
                                  || !string.IsNullOrEmpty(name) && r.Field<string>("Name") == name);

            if (row != null) return row.Field<int>("Id");
            return 0;
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            if (dgvCar.SelectedRows.Count > 0)
                MessageBox.Show($"Đang xem lịch sử xe: {dgvCar.SelectedRows[0].Cells["Biển số"].Value}");
        }

        // Designer event stubs
        private void pnlTop_Paint(object sender, PaintEventArgs e) { }
        private void lblSearch_Click(object sender, EventArgs e) { }
        private void lblBrandFilter_Click(object sender, EventArgs e) { }
        private void dgvCar_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void pnlInput_Paint(object sender, PaintEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void btnSearch_Click(object sender, EventArgs e) { }
        private void dgvCar_CellContentClick_1(object sender, DataGridViewCellEventArgs e) { }
        private void grpThongTinXe_Enter(object sender, EventArgs e) { }
        private void lblBienSo_Click(object sender, EventArgs e) { }
        private void txtBienSo_TextChanged(object sender, EventArgs e) { }
        private void lblHangXe_Click(object sender, EventArgs e) { }
        private void cbbHangXe_SelectedIndexChanged(object sender, EventArgs e) { }
        private void lblMauXe_Click(object sender, EventArgs e) { }
        private void txtMauXe_TextChanged(object sender, EventArgs e) { }
        private void txtMauSon_TextChanged(object sender, EventArgs e) { }
        private void lblTenChuXe_Click(object sender, EventArgs e) { }
        private void txtTenChuXe_TextChanged(object sender, EventArgs e) { }
        private void lblSDT_Click(object sender, EventArgs e) { }
        private void txtSDT_TextChanged(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
        private void cbbBrandFilter_SelectedIndexChanged_1(object sender, EventArgs e) { }
    }
}