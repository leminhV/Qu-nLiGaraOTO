using System;
using System.Data;
using System.Linq; // Thư viện để tìm kiếm dữ liệu
using System.Windows.Forms;
using QuảnLiGaraOTO.BLL;
using QuảnLiGaraOTO.DTO;

namespace QuảnLiGaraOTO
{
    public partial class UserControlCustomer : UserControl
    {
        private readonly CustomerBLL _customerBLL = new CustomerBLL();
        private DataTable _customerTable;
        private bool _isEditMode = false; // false = Thêm mới, true = Đang sửa

        public UserControlCustomer()
        {
            InitializeComponent();
        }

        private void UserControlCustomer_Load(object sender, EventArgs e)
        {
            LoadComboBoxGioiTinh();
            LoadData();             // load from BLL/DAL
            ResetInputState();      // Khóa các ô nhập liệu ban đầu
        }

        private void LoadData()
        {
            try
            {
                _customerBLL.Load();
                _customerTable = _customerBLL.GetTable();
                BindGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _customerTable = new DataTable();
                BindGrid();
            }
        }

        private void BindGrid()
        {
            dgvCustomer.DataSource = _customerTable;

            // Map headers to Vietnamese labels (columns in DAL: Id, Name, Phone, Address)
            if (_customerTable.Columns.Contains("Id"))
                dgvCustomer.Columns["Id"].HeaderText = "Mã KH";
            if (_customerTable.Columns.Contains("Name"))
                dgvCustomer.Columns["Name"].HeaderText = "Họ tên";
            if (_customerTable.Columns.Contains("Phone"))
                dgvCustomer.Columns["Phone"].HeaderText = "SĐT";
            if (_customerTable.Columns.Contains("Address"))
                dgvCustomer.Columns["Address"].HeaderText = "Địa chỉ";

            // Optional: hide internal Id column if you prefer (comment/uncomment)
            // if (dgvCustomer.Columns["Id"] != null) dgvCustomer.Columns["Id"].Visible = false;

            dgvCustomer.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomer.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomer.AllowUserToAddRows = false;
            dgvCustomer.ReadOnly = true;
            dgvCustomer.RowHeadersVisible = false;
        }

        private void LoadComboBoxGioiTinh()
        {
            cbbGioiTinh.Items.Clear();
            cbbGioiTinh.Items.AddRange(new string[] { "Nam", "Nữ", "Khác" });
            cbbGioiTinh.SelectedIndex = 0;
        }

        private void dgvCustomer_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCustomer.Rows.Count > e.RowIndex)
            {
                var row = dgvCustomer.Rows[e.RowIndex];
                // Id may be numeric; display as "KH{Id:000}" in txtMaKH for UX
                if (_customerTable.Columns.Contains("Id"))
                {
                    var idVal = row.Cells["Id"].Value;
                    txtMaKH.Text = idVal != null && idVal != DBNull.Value ? "KH" + idVal.ToString() : string.Empty;
                }
                txtTenKH.Text = row.Cells["Name"].Value?.ToString() ?? string.Empty;
                txtSDT.Text = row.Cells["Phone"].Value?.ToString() ?? string.Empty;
                txtDiaChi.Text = row.Cells["Address"].Value?.ToString() ?? string.Empty;

                // Giới tính is not persisted in current DTO/DAL; keep control for UI only
                _isEditMode = true;
                SetInputEnable(true);
                txtMaKH.Enabled = false;
                btnSave.Text = "Cập nhật";
                btnSave.Enabled = true;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ResetInputState();
            _isEditMode = false;
            SetInputEnable(true);

            // show placeholder ID text (actual Id assigned by DB on save)
            txtMaKH.Text = "Auto";
            txtMaKH.Enabled = false;

            btnSave.Text = "Lưu mới";
            btnSave.Enabled = true;
            txtTenKH.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtTenKH.Text) || string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên và Số điện thoại!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!_isEditMode)
                {
                    // Prevent duplicate phone (BLL uses in-memory table)
                    bool exists = _customerTable.AsEnumerable().Any(r => string.Equals(r.Field<string>("Phone"), txtSDT.Text.Trim(), StringComparison.OrdinalIgnoreCase));
                    if (exists)
                    {
                        MessageBox.Show("Số điện thoại này đã tồn tại!", "Trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var newCust = new Customer
                    {
                        // Không gán Id tại đây hoặc để mặc định là 0
                        Name = txtTenKH.Text.Trim(),
                        Phone = txtSDT.Text.Trim(),
                        Address = txtDiaChi.Text.Trim()
                    };

                    _customerBLL.Add(newCust);
                    _customerBLL.SaveChanges();
                    MessageBox.Show("Thêm khách hàng thành công!");
                }
                else
                {
                    // Update: read Id from selected grid row
                    if (dgvCustomer.SelectedRows.Count == 0)
                    {
                        MessageBox.Show("Vui lòng chọn khách hàng để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    var idObj = dgvCustomer.SelectedRows[0].Cells["Id"].Value;
                    if (idObj == null || idObj == DBNull.Value)
                    {
                        MessageBox.Show("Không xác định được Id khách hàng để cập nhật.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int id = Convert.ToInt32(idObj);
                    var upd = new Customer
                    {
                        Id = id,
                        Name = txtTenKH.Text.Trim(),
                        Phone = txtSDT.Text.Trim(),
                        Address = txtDiaChi.Text.Trim()
                    };

                    _customerBLL.Update(upd);
                    _customerBLL.SaveChanges();

                    MessageBox.Show("Cập nhật thành công!");
                }

                // refresh view
                LoadData();
                ResetInputState();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCustomer.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Thông báo");
                return;
            }

            string tenKH = dgvCustomer.SelectedRows[0].Cells["Name"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Bạn có chắc muốn xóa khách hàng {tenKH}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    foreach (DataGridViewRow dgvRow in dgvCustomer.SelectedRows)
                    {
                        var idObj = dgvRow.Cells["Id"].Value;
                        if (idObj == null || idObj == DBNull.Value) continue;
                        int id = Convert.ToInt32(idObj);
                        _customerBLL.Delete(id);
                    }

                    _customerBLL.SaveChanges();
                    LoadData();
                    ResetInputState();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCustomer.SelectedRows.Count > 0)
            {
                dgvCustomer_CellClick(sender, new DataGridViewCellEventArgs(0, dgvCustomer.SelectedRows[0].Index));
            }
            else
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!");
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().Replace("'", "''");
            string filter = "";
            if (!string.IsNullOrEmpty(keyword))
            {
                // Filter on Name or Phone columns in underlying table
                filter = $"([Name] LIKE '%{keyword}%' OR [Phone] LIKE '%{keyword}%')";
            }

            if (_customerTable != null)
            {
                _customerTable.DefaultView.RowFilter = filter;
                dgvCustomer.DataSource = _customerTable.DefaultView;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            txtSearch_TextChanged(sender, e);
        }

        private void ResetInputState()
        {
            txtMaKH.Clear();
            txtTenKH.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            cbbGioiTinh.SelectedIndex = 0;

            SetInputEnable(false);
            btnSave.Text = "Lưu";
            btnSave.Enabled = false;
            dgvCustomer.ClearSelection();
            _isEditMode = false;
        }

        private void SetInputEnable(bool enable)
        {
            txtTenKH.Enabled = enable;
            txtSDT.Enabled = enable;
            txtDiaChi.Enabled = enable;
            cbbGioiTinh.Enabled = enable;
        }

        // Designer stubs (keep to avoid designer errors)
        private void lblSearch_Click(object sender, EventArgs e) { }
        private void lblMauXe_Click(object sender, EventArgs e) { }
        private void pnlTop_Paint(object sender, PaintEventArgs e) { }
        private void grpThongTinKhachHang_Enter(object sender, EventArgs e) { }
        private void lblMaKH_Click(object sender, EventArgs e) { }
        private void txtMaKH_TextChanged(object sender, EventArgs e) { }
        private void lblTenKH_Click(object sender, EventArgs e) { }
        private void txtTenKH_TextChanged(object sender, EventArgs e) { }
        private void cbbGioiTinh_SelectedIndexChanged(object sender, EventArgs e) { }
        private void lblDiaChi_Click(object sender, EventArgs e) { }
        private void txtDiaChi_TextChanged(object sender, EventArgs e) { }
        private void lblSDT_Click(object sender, EventArgs e) { }
        private void txtSDT_TextChanged(object sender, EventArgs e) { }
        private void lblGioiTinh_Click(object sender, EventArgs e) { }
        private void dgvCustomer_CellContentClick(object sender, DataGridViewCellEventArgs e) { dgvCustomer_CellClick(sender, e); }
    }
}