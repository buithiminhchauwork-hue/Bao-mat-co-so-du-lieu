using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DEMO_QLBS_.Tuan_04
{
    public partial class Form_Login : Form
    {
        public Form_Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string tenDN = txtTenDangNhap.Text;
            string matKhau = txtMatKhau.Text;

            if (string.IsNullOrWhiteSpace(tenDN) || string.IsNullOrWhiteSpace(matKhau))
            {
                MessageBox.Show("Vui lòng nhập Tên đăng nhập và Mật khẩu.", "Lỗi");
                return;
            }

            // SQL gọi hàm HASH_PASSWORD() để băm mật khẩu nhập vào
            string sql =
                "SELECT MaND, VaiTro, HoTen FROM NGUOIDUNG " +
                "WHERE TenDangNhap = :p_TenDN AND MatKhau = HASH_PASSWORD(:p_MatKhau)";

            // Giả định DBConnection.GetConnection() và DBConnection.SetUserContext() tồn tại
            // DBConnection.GetConnection() ĐÃ MỞ KẾT NỐI SẴN.
            using (OracleConnection conn = DBConnection.GetConnection())
            {
                if (conn != null)
                {
                    try
                    {
                        // XÓA BỎ DÒNG conn.Open() GÂY LỖI ORA-50005
                        // conn.Open(); 
                        using (OracleCommand cmd = new OracleCommand(sql, conn))
                        {
                            cmd.Parameters.Add("p_TenDN", OracleDbType.Varchar2).Value = tenDN;
                            cmd.Parameters.Add("p_MatKhau", OracleDbType.Varchar2).Value = matKhau;

                            using (OracleDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    // 1. Lấy dữ liệu từ Database
                                    string maND = reader["MaND"].ToString();
                                    string vaiTro = reader["VaiTro"].ToString();
                                    string hoTen = reader["HoTen"].ToString();

                                    // 2. Lưu vào biến toàn cục UserSession
                                    UserSession.MaND = maND;
                                    UserSession.UserName = tenDN;
                                    UserSession.Role = vaiTro;

                                    // Thiết lập Context (Nếu cần cho bảo mật CSDL Oracle)
                                    // DBConnection.SetUserContext(maND, vaiTro); 

                                    MessageBox.Show($"Đăng nhập thành công! Chào mừng {hoTen} ({vaiTro}).", "Thành công");

                                    // Mở Main Form (Giả định Form_Main có constructor phù hợp)
                                    Form_Main mainForm = new Form_Main(maND, tenDN, vaiTro, hoTen);
                                    mainForm.Show();
                                    this.Hide();
                                }
                                else
                                {
                                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.", "Lỗi Đăng nhập");
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Bổ sung thông báo chi tiết hơn để dễ debug
                        MessageBox.Show("Lỗi truy vấn: " + ex.Message, "Lỗi Database");
                    }
                }
                else
                {
                    MessageBox.Show("Không thể kết nối đến Database.", "Lỗi Kết nối");
                }
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Chuyển sang Form Đăng ký (Giả định Form_Register tồn tại)
            Form_Register regForm = new Form_Register();
            regForm.ShowDialog();
        }

        private void Form_Login_Load(object sender, EventArgs e)
        {
            // CÁC DÒNG NÀY ĐÃ ĐƯỢC COMMENT ĐỂ BẠN CÓ THỂ MỞ DESIGN VIEW
            // Bỏ comment khi bạn muốn chạy chương trình và thấy hiệu ứng trong suốt.

            label1.Parent = pictureBox1;
            label1.BackColor = Color.Transparent;

            label2.Parent = pictureBox1;
            label2.BackColor = Color.Transparent;

            label3.Parent = pictureBox1;
            label3.BackColor = Color.Transparent;

            // Đặt các control khác lên trên ảnh
            txtTenDangNhap.Parent = pictureBox1;
            txtTenDangNhap.BackColor = Color.White;

            txtMatKhau.Parent = pictureBox1;
            txtMatKhau.BackColor = Color.White;

            btnLogin.Parent = pictureBox1;
            btnLogin.BackColor = Color.White;

            btnRegister.Parent = pictureBox1;
            btnRegister.BackColor = Color.White;

        }
    }
    // ====================================================================================

    // --- CLASS LƯU TRỮ THÔNG TIN ĐĂNG NHẬP DÙNG CHUNG  ---
    public static class UserSession
    {
        public static string MaND = "";
        public static string UserName = "";
        public static string Role = "";
    }
    // -----------------------------------------------------------------------------------
}