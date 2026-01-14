using System;
using System.Drawing; // Thư viện để dùng Color
using System.Windows.Forms;

namespace QuảnLiGaraOTO
{
    public partial class frmMain : Form
    {
        // 1. Khai báo biến toàn cục để theo dõi trạng thái
        private Button currentButton; // Nút menu đang được chọn
        private UserControl currentView; // Màn hình đang hiển thị

        public frmMain()
        {
            InitializeComponent();

            // Cấu hình Timer ngay khi khởi động
            timerSystem.Interval = 1000; // 1 giây nhảy 1 lần
            timerSystem.Start();
        }

        // New constructor to receive authenticated username from login form
        public frmMain(string username) : this()
        {
            if (!string.IsNullOrWhiteSpace(username))
                labelUser.Text = $"Xin chào: {username}";
            else
                labelUser.Text = "Xin chào: Người dùng";
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // Do not overwrite labelUser here — it's set by constructor from Login.
            // If labelUser is empty, show a default
            if (string.IsNullOrWhiteSpace(labelUser.Text))
                labelUser.Text = "Xin chào: Admin";
        }

        // --- PHẦN 1: LOGIC GIAO DIỆN & MÀU SẮC (UX) ---

        // Hàm đổi màu nút khi được click (Active)
        private void ActivateButton(object btnSender)
        {
            if (btnSender != null)
            {
                if (currentButton != (Button)btnSender)
                {
                    DisableButton(); // Trả màu nút cũ về bình thường

                    currentButton = (Button)btnSender;

                    // Đổi màu nút đang chọn (Màu sáng hơn màu nền Menu)
                    currentButton.BackColor = Color.FromArgb(46, 51, 73);
                    currentButton.ForeColor = Color.White;
                    currentButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));

                    // Đổi tiêu đề ở Header tương ứng với nút
                    labelTRANGCHỦ.Text = currentButton.Text.ToUpper();
                }
            }
        }

        // Hàm trả lại màu cũ cho nút (Inactive)
        private void DisableButton()
        {
            foreach (Control previousBtn in pnlMenu.Controls)
            {
                if (previousBtn.GetType() == typeof(Button))
                {
                    previousBtn.BackColor = Color.FromArgb(24, 30, 54); // Màu gốc của Menu
                    previousBtn.ForeColor = Color.Gainsboro;
                    previousBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
                }
            }
        }

        // --- PHẦN 2: LOGIC CHUYỂN ĐỔI MÀN HÌNH (CORE) ---

        private void OpenChildView(UserControl childUC, object btnSender)
        {
            // 1. Xử lý giao diện nút bấm
            ActivateButton(btnSender);

            // 2. Xóa màn hình cũ để giải phóng RAM (Quan trọng)
            if (currentView != null)
            {
                currentView.Dispose(); // Xóa hoàn toàn khỏi bộ nhớ
            }

            // 3. Hiển thị màn hình mới
            currentView = childUC;
            childUC.Dock = DockStyle.Fill; // Tự động co giãn lấp đầy pnlDesktop

            pnlDesktop.Controls.Clear(); // Xóa các control cũ trên giao diện
            pnlDesktop.Controls.Add(childUC); // Thêm control mới vào
            childUC.BringToFront();
        }

        // --- PHẦN 3: SỰ KIỆN CÁC NÚT BẤM (ACTIONS) ---

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            // Tạm thời hiển thị thông báo nếu chưa có UserControlTrangChu
            ActivateButton(sender);
            // OpenChildView(new UserControlTrangChu(), sender);
        }

        private void btnCar_Click(object sender, EventArgs e)
        {
            // Mở màn hình Quản lý xe
            // Khởi tạo UserControlCar và đưa vào màn hình chính
            OpenChildView(new UserControlCar(), sender);
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            // OpenChildView(new UserControlKhachHang(), sender);
            OpenChildView(new UserControlCustomer(), sender);
        }

        private void btnService_Click(object sender, EventArgs e)
        {
            // OpenChildView(new UserControlPhieuSua(), sender);
            OpenChildView(new UserControlService(), sender);
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            // Đây là cái bạn sắp làm. Hãy bỏ comment dòng dưới khi tạo xong file UserControlVatTu.cs
            OpenChildView(new UserControlInventory(), sender);
            ActivateButton(sender);
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            OpenChildView(new UserControlReport(), sender);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát phần mềm?",
                                                  "Xác nhận",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // --- PHẦN 4: ĐỒNG HỒ HỆ THỐNG ---

        private void timerSystem_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
            lblDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        // --- CÁC SỰ KIỆN THỪA (DO CLICK NHẦM) ---
        // Có thể để trống hoặc xóa đi nếu bạn biết cách xóa trong Designer

        private void pnlMenu_Paint(object sender, PaintEventArgs e) { }
        private void pnlLogo_Paint(object sender, PaintEventArgs e) { }
        private void pnlDesktop_Paint(object sender, PaintEventArgs e) { }
        private void pnlTitleBar_Paint(object sender, PaintEventArgs e) { }
        private void pnlDesktop_Paint_1(object sender, PaintEventArgs e) { }
        private void labelTRANGCHỦ_Click(object sender, EventArgs e) { }
        private void labelUser_Click(object sender, EventArgs e) { }
        private void lblTime_Click(object sender, EventArgs e) { }
        private void lblDate_Click(object sender, EventArgs e) { }
    }
}