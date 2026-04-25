using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DEMO_QLBS_.Tuan_05;
using DEMO_QLBS_.Tuan_07;
using DEMO_QLBS_.Tuan_08;
using DEMO_QLBS_.Tuan_13___14; 

namespace DEMO_QLBS_.Tuan_04
{
    public partial class Form_Main : Form
    {
        public Form_Main()
        {
            InitializeComponent();
        }

        // Lưu thông tin người dùng đang hoạt động
        private string _currentMaND;
        private string _currentUsername;
        private string _currentRole;

        // Constructor nhận thông tin User sau khi Đăng nhập
        public Form_Main(string maND, string username, string role, string hoTen)
        {
            InitializeComponent();

            _currentMaND = maND;
            _currentUsername = username;
            _currentRole = role;
            this.stlUserRole.Text = $"Người dùng: {hoTen} ({role})";
        }

        // --- HÀM KIỂM TRA QUYỀN TRUY CẬP CHUNG ---
        private bool CheckAccess(string requiredRole, string featureName)
        {
            if (_currentRole != requiredRole)
            {
                MessageBox.Show($"Bạn không có quyền truy cập chức năng {featureName} (Yêu cầu vai trò: {requiredRole}).",
                                "Truy cập bị từ chối",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Stop);
                return false;
            }
            return true;
        }

        // --- Hàm mở form con trong pnlMainContent ---
        private Form activeForm = null;

        private void openChildForm(Form childForm)
        {
            activeForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlMainContent.Controls.Clear();
            pnlMainContent.Controls.Add(childForm);
            pnlMainContent.Tag = childForm;

            childForm.Show();
        }

        // ==========================================================
        // KHỐI XỬ LÝ SỰ KIỆN CÓ KIỂM TRA QUYỀN (CHẶN LOGIC)
        // ==========================================================

        // Xử lý Menu Đăng xuất
        private void mnuLogOut_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bạn đã đăng xuất.", "Thông báo");
            Form_Login loginForm = new Form_Login();
            loginForm.Show();
            this.Close();
        }

        // Xử lý Menu Thoát
        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // 1. QUẢN LÝ NGƯỜI DÙNG (Chỉ ADMIN)
        private void mnuQLNguoiDung_Click(object sender, EventArgs e)
        {
            if (_currentRole != "ADMIN")
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng Quản lý Người dùng.",
                                "Truy cập bị từ chối",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Stop);
                return;
            }
            // LƯU Ý: Nếu Form_NguoiDung cần biết vai trò, bạn cần sửa constructor của nó
            openChildForm(new Form_NguoiDung());
        }

        // 2. QUẢN LÝ NHÀ CUNG CẤP (Chỉ ADMIN)
        private void mnuQLNCC_Click(object sender, EventArgs e)
        {
            if (_currentRole != "ADMIN")
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng Quản lý Nhà Cung Cấp.",
                                "Truy cập bị từ chối",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Stop);
                return;
            }
            // Form_NCC đã nhận tham số username, role
            openChildForm(new Form_NCC(_currentUsername, _currentRole));
        }

        // 3. QUẢN LÝ KHÁCH HÀNG (KETOAN bị cấm -> Chỉ ADMIN và NHANVIEN)
        private void mnuQLKhachHang_Click(object sender, EventArgs e)
        {
            if (_currentRole == "KETOAN")
            {
                MessageBox.Show("Vai trò Kế Toán không có quyền truy cập Quản lý Khách Hàng.",
                                "Truy cập bị từ chối",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Stop);
                return;
            }
            openChildForm(new Form_KhachHang(_currentUsername, _currentRole));
        }
        // 4. AUDIT LOG (Cho phép ADMIN và KETOAN mở Form)
        private void mnuAuditLog_Click(object sender, EventArgs e)
        {
            // Kiểm tra: Nếu là NHANVIEN (hoặc vai trò khác không được phép) thì chặn.
            if (_currentRole == "NHANVIEN")
            {
                MessageBox.Show("Nhân viên không được phép truy cập Nhật ký kiểm toán.",
                                "Truy cập bị từ chối",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Stop);
                return;
            }

            // Nếu là ADMIN HOẶC KETOAN, cho phép mở Form. 
            // Việc kiểm soát nút xem Log Hệ thống đã được Form_AuditLog xử lý.
            openChildForm(new Form_AuditLog());
        }

        private void mnuSessionInfo_Click(object sender, EventArgs e)
        {
            // Session Info chỉ dành cho ADMIN
            if (_currentRole != "ADMIN")
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng xem thông tin Session.",
                                "Truy cập bị từ chối",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Stop);
                return;
            }

            // Nếu là ADMIN, mở Form
            openChildForm(new Form_SessionInfo());
        }

        // ==========================================================
        // KHỐI XỬ LÝ SỰ KIỆN KHÔNG CÓ KIỂM TRA QUYỀN (Truy cập chung)
        // ==========================================================

        // Trong Form_Main.cs
        private void mnuQLSach_Click(object sender, EventArgs e)
        {
            // SỬA DÒNG NÀY: Truyền _currentMaND thay vì _currentUsername
            openChildForm(new Form_Sach(_currentMaND, _currentRole));
        }

        private void mnuTrangChu_Click(object sender, EventArgs e)
        {
            openChildForm(new AnhChinh());
        }

        private void mnuQLHoaDon_Click(object sender, EventArgs e)
        {
            openChildForm(new Form_HoaDon(_currentUsername, _currentRole));
        }

        private void Form_Main_Load(object sender, EventArgs e)
        {

        }
    }
}