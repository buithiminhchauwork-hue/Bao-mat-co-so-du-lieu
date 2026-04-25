using Oracle.ManagedDataAccess.Client; // Thư viện kết nối Oracle
using System;
using System.Windows.Forms;
using DEMO_QLBS_.Tuan_04; // Đảm bảo dòng này để gọi được Form_Login

namespace DEMO_QLBS_.Tuan_04
{
    public partial class Form_Main_Oracle : Form
    {
        public Form_Main_Oracle()
        {
            InitializeComponent();
        }

        // Sự kiện khi nhấn nút Đăng nhập
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 1. Lấy thông tin từ các Textbox
            string host = txtHost.Text.Trim();
            string port = txtPort.Text.Trim();
            string sid = txtSID.Text.Trim();
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text.Trim();

            // 2. Kiểm tra dữ liệu đầu vào
            if (!Check_Textbox(host, port, sid, user, pass)) return;

            // 3. Tạo chuỗi kết nối động
            string connectionString =
                $"Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={host})(PORT={port}))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME={sid})));" +
                $"User Id={user};Password={pass};";

            // 4. Thử kết nối
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    // === ĐIỂM QUAN TRỌNG NHẤT ===
                    // Khi lệnh Open() chạy:
                    // - Nếu sai pass: Oracle ném lỗi ORA-01017
                    // - Nếu đã bị khóa (do sai 3 lần): Oracle ném lỗi ORA-28000
                    conn.Open();

                    // Nếu chạy xuống đây được tức là Đăng nhập thành công (Chưa bị khóa, pass đúng)
                    MessageBox.Show("Kết nối Oracle thành công! Chuyển đến màn hình Đăng nhập hệ thống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // --- SỬA ĐỔI: MỞ FORM LOGIN THAY VÌ FORM MAIN ---
                    Form_Login f = new Form_Login();
                    f.Show();

                    // Ẩn form cấu hình kết nối hiện tại
                    this.Hide();
                }
            }
            catch (OracleException ex)
            {
                // === XỬ LÝ CÁC MÃ LỖI BẢO MẬT CỦA ORACLE ===
                switch (ex.Number)
                {
                    case 28000:
                        // ORA-28000: the account is locked
                        MessageBox.Show($"⛔ TÀI KHOẢN '{user}' ĐÃ BỊ KHÓA!\n\nLý do: Nhập sai mật khẩu quá 3 lần (Vi phạm Profile PF_NHANVIEN).\nVui lòng liên hệ Admin để mở khóa.",
                                        "LỖI BẢO MẬT (PROFILE LOCKED)", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        break;

                    case 1017:
                        // ORA-01017: invalid username/password
                        MessageBox.Show("❌ Sai mật khẩu hoặc tên đăng nhập.\n\nCảnh báo: Nếu nhập sai quá 3 lần, tài khoản sẽ bị KHÓA.",
                                        "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;

                    case 28001:
                        // ORA-28001: password expired
                        MessageBox.Show("⚠️ Mật khẩu đã hết hạn sử dụng. Vui lòng đổi mật khẩu.",
                                        "Cảnh báo Hết hạn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;

                    case 28002:
                        // ORA-28002: grace time
                        MessageBox.Show("⚠️ Mật khẩu sắp hết hạn. Hãy đổi sớm.",
                                        "Nhắc nhở", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;

                    default:
                        // Các lỗi khác
                        MessageBox.Show("Lỗi kết nối Oracle: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Hàm kiểm tra tính hợp lệ của Textbox
        private bool Check_Textbox(string host, string port, string sid, string user, string pass)
        {
            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(port) ||
                string.IsNullOrWhiteSpace(sid) || string.IsNullOrWhiteSpace(user) ||
                string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin kết nối!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // Load sẵn thông tin để test cho nhanh
        private void Form_Main_Oracle_Load(object sender, EventArgs e)
        {
            txtHost.Text = "localhost";
            txtPort.Text = "1521";
            txtSID.Text = "ORCL1"; // Chỉnh lại theo máy bạn (xe/orcl)
            txtUser.Text = "NHANVIEN_TEST"; // Điền sẵn user test để demo
            txtPass.Text = "";
        }
    }
}