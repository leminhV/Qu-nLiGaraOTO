using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using QuảnLiGaraOTO.BLL;
using QuảnLiGaraOTO.DTO;

namespace QuảnLiGaraOTO
{
    public partial class UserControlInventory : UserControl
    {
        private readonly InventoryBLL _inventoryBLL = new InventoryBLL();
        private DataTable _inventoryTable;
        private bool _isEditMode = false;

        public UserControlInventory()
        {
            InitializeComponent();
        }

        private void UserControlInventory_Load(object sender, EventArgs e)
        {
            LoadComboBoxDonVi();
            LoadData();
            ResetInputState();
        }

        private void LoadData()
        {
            try
            {
                _inventoryBLL.Load();
                _inventoryTable = _inventoryBLL.GetTable();
                BindGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _inventoryTable = new DataTable();
                BindGrid();
            }
        }

        private void BindGrid()
        {
            dgvPhutung.DataSource = _inventoryTable;

            // Map columns: Id -> Mã PT, PartName -> Tên phụ tùng, UnitPrice -> Đơn giá, Quantity -> Số lượng
            if (_inventoryTable.Columns.Contains("Id")) dgvPhutung.Columns["Id"].HeaderText = "Mã PT";
            if (_inventoryTable.Columns.Contains("PartName")) dgvPhutung.Columns["PartName"].HeaderText = "Tên phụ tùng";
            if (_inventoryTable.Columns.Contains("UnitPrice")) dgvPhutung.Columns["UnitPrice"].HeaderText = "Đơn giá";
            if (_inventoryTable.Columns.Contains("Quantity")) dgvPhutung.Columns["Quantity"].HeaderText = "Số lượng";

            dgvPhutung.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhutung.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhutung.AllowUserToAddRows = false;
            dgvPhutung.ReadOnly = true;
            dgvPhutung.RowHeadersVisible = false;

            if (dgvPhutung.Columns["UnitPrice"] != null)
                dgvPhutung.Columns["UnitPrice"].DefaultCellStyle.Format = "N0";
            if (dgvPhutung.Columns["Quantity"] != null)
                dgvPhutung.Columns["Quantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void LoadComboBoxDonVi()
        {
            cbbDonVi.Items.Clear();
            cbbDonVi.Items.AddRange(new string[] { "Cái", "Chiếc", "Bộ", "Lít", "Can", "Hộp", "Thùng" });
            cbbDonVi.SelectedIndex = 0;
        }

        private void dgvPhutung_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPhutung.Rows.Count > e.RowIndex)
            {
                var row = dgvPhutung.Rows[e.RowIndex];
                txtMaPT.Text = row.Cells["Id"].Value?.ToString() ?? string.Empty;
                txtTenPT.Text = row.Cells["PartName"].Value?.ToString() ?? string.Empty;

                if (decimal.TryParse(row.Cells["UnitPrice"].Value?.ToString(), out decimal price))
                    numDonGia.Value = price;
                if (int.TryParse(row.Cells["Quantity"].Value?.ToString(), out int qty))
                    numSoLuong.Value = qty;

                // For compatibility keep Đơn vị selection but not persisted unless you add a column
                cbbDonVi.SelectedIndex = 0;

                _isEditMode = true;
                SetInputEnable(true);
                txtMaPT.Enabled = false;
                btnSave.Text = "Cập nhật";
                btnSave.Enabled = true;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ResetInputState();
            _isEditMode = false;
            SetInputEnable(true);
            txtMaPT.Text = "0"; // placeholder; real Id assigned by DB if identity
            txtMaPT.Enabled = false;
            btnSave.Text = "Lưu mới";
            btnSave.Enabled = true;
            txtTenPT.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenPT.Text))
            {
                MessageBox.Show("Vui lòng nhập tên phụ tùng!", "Thiếu thông tin");
                return;
            }

            try
            {
                if (!_isEditMode)
                {
                    var item = new InventoryItem
                    {
                        PartName = txtTenPT.Text.Trim(),
                        Quantity = (int)numSoLuong.Value,
                        UnitPrice = numDonGia.Value
                    };
                    _inventoryBLL.Add(item);
                    _inventoryBLL.SaveChanges();
                    AppState.Current.RefreshInventory(); // <- notify other controls
                    MessageBox.Show("Nhập kho thành công!");
                }
                else
                {
                    if (!int.TryParse(txtMaPT.Text, out int id))
                    {
                        MessageBox.Show("Id không hợp lệ để cập nhật.", "Lỗi");
                        return;
                    }

                    var item = new InventoryItem
                    {
                        Id = id,
                        PartName = txtTenPT.Text.Trim(),
                        Quantity = (int)numSoLuong.Value,
                        UnitPrice = numDonGia.Value
                    };
                    _inventoryBLL.Update(item);
                    _inventoryBLL.SaveChanges();
                    AppState.Current.RefreshInventory();
                    MessageBox.Show("Cập nhật kho thành công!");
                }

                LoadData();
                ResetInputState();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPhutung.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn phụ tùng cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa mục đã chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                foreach (DataGridViewRow r in dgvPhutung.SelectedRows)
                {
                    if (r.Cells["Id"].Value == null) continue;
                    int id = Convert.ToInt32(r.Cells["Id"].Value);
                    _inventoryBLL.Delete(id);
                }

                _inventoryBLL.SaveChanges();
                AppState.Current.RefreshInventory();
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
            if (dgvPhutung.SelectedRows.Count > 0)
            {
                dgvPhutung_CellClick(sender, new DataGridViewCellEventArgs(0, dgvPhutung.SelectedRows[0].Index));
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa!");
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_inventoryTable == null) return;
            string keyword = txtSearch.Text.Trim().Replace("'", "''");
            string filter = "";
            if (!string.IsNullOrEmpty(keyword))
                filter = $"([PartName] LIKE '%{keyword}%')";
            _inventoryTable.DefaultView.RowFilter = filter;
        }

        private void ResetInputState()
        {
            txtMaPT.Clear();
            txtTenPT.Clear();
            numDonGia.Value = 0;
            numSoLuong.Value = 0;
            cbbDonVi.SelectedIndex = 0;
            SetInputEnable(false);
            btnSave.Text = "Lưu";
            btnSave.Enabled = false;
            dgvPhutung.ClearSelection();
            _isEditMode = false;
        }

        private void SetInputEnable(bool enable)
        {
            txtTenPT.Enabled = enable;
            cbbDonVi.Enabled = enable;
            numDonGia.Enabled = enable;
            numSoLuong.Enabled = enable;
        }

        // Designer stubs
        private void dgvPhutung_CellContentClick(object sender, DataGridViewCellEventArgs e) { dgvPhutung_CellClick(sender, e); }
        private void pnlTop_Paint(object sender, PaintEventArgs e) { }
        private void lblSearch_Click(object sender, EventArgs e) { }
        private void grpThongTin_Enter(object sender, EventArgs e) { }

        // Added missing event handlers referenced by the Designer file
        private void btnSearch_Click(object sender, EventArgs e)
        {
            // Reuse existing search logic
            txtSearch_TextChanged(sender, e);
        }

        private void lblDonVi_Click(object sender, EventArgs e) { /* no-op label click */ }

        private void lblSoLuong_Click(object sender, EventArgs e) { /* no-op label click */ }

        private void lblDonGia_Click(object sender, EventArgs e) { /* no-op label click */ }

        private void cbbDonVi_SelectedIndexChanged(object sender, EventArgs e)
        {
            // If you want to react to unit change, implement here.
        }

        private void lblTenPT_Click(object sender, EventArgs e) { /* no-op label click */ }

        private void txtTenPT_TextChanged(object sender, EventArgs e)
        {
            // Enable save when text modified
            btnSave.Enabled = !string.IsNullOrWhiteSpace(txtTenPT.Text);
        }

        private void txtMaPT_TextChanged(object sender, EventArgs e) { /* no-op */ }

        private void lblMaPT_Click(object sender, EventArgs e) { /* no-op label click */ }

        private void numSoLuong_ValueChanged(object sender, EventArgs e) { /* no-op */ }

        private void numDonGia_ValueChanged(object sender, EventArgs e) { /* no-op */ }
    }
}