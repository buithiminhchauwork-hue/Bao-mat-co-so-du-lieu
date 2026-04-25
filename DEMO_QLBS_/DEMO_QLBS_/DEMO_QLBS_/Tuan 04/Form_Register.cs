using Oracle.ManagedDataAccess.Client;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DEMO_QLBS_.Tuan_04
{
    public partial class Form_Register : Form
    {
        public Form_Register()
        {
            InitializeComponent();
        }

        private void btnRegisterSubmit_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(txtRegTenDangNhap.Text) || txtRegMatKhau.Text != txtRegNhapLaiMatKhau.Text)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin và đảm bảo mật khẩu khớp.", "Lỗi dữ liệu");
                return;
            }

            // Lấy dữ liệu
            string tenDN = txtRegTenDangNhap.Text;
            string matKhau = txtRegMatKhau.Text;
            string hoTen = txtRegHoTen.Text;
            // Đảm bảo luôn có vai trò
            string vaiTro = cmbRegVaiTro.SelectedItem?.ToString() ?? "NHANVIEN";

            // SQL (Không còn truyền MaND, để Oracle Trigger tự lo)
            string insertSql =
                "INSERT INTO NGUOIDUNG (TenDangNhap, MatKhau, HoTen, VaiTro) " +
                "VALUES (:p_TenDN, HASH_PASSWORD(:p_MatKhau), :p_HoTen, :p_VaiTro)";

            // SQL kiểm tra trùng lặp
            string checkSql = "SELECT COUNT(*) FROM NGUOIDUNG WHERE TenDangNhap = :p_TenDN";


            using (OracleConnection conn = DBConnection.GetConnection())
            {
                if (conn == null) return; // Kiểm tra nếu kết nối thất bại

                // ⚠️ KẾT NỐI ĐÃ ĐƯỢC MỞ TẠI ĐÂY DO DBConnection.GetConnection() đã gọi Open()

                try
                {
                    // --- BƯỚC 1: KIỂM TRA TRÙNG LẶP TÊN ĐĂNG NHẬP (ORA-00001 FIX) ---
                    using (OracleCommand checkCmd = new OracleCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.Add("p_TenDN", OracleDbType.Varchar2).Value = tenDN;
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show("Tên đăng nhập này đã có người sử dụng. Vui lòng chọn tên khác.", "Lỗi Trùng Lặp");
                            return; // Ngăn chặn INSERT
                        }
                    }

                    // --- BƯỚC 2: THỰC HIỆN INSERT ---
                    using (OracleCommand cmd = new OracleCommand(insertSql, conn))
                    {
                        // Thêm tham số
                        cmd.Parameters.Add("p_TenDN", OracleDbType.Varchar2).Value = tenDN;
                        cmd.Parameters.Add("p_MatKhau", OracleDbType.Varchar2).Value = matKhau;
                        cmd.Parameters.Add("p_HoTen", OracleDbType.Varchar2).Value = hoTen;
                        cmd.Parameters.Add("p_VaiTro", OracleDbType.Varchar2).Value = vaiTro;

                        // ⚠️ ĐÃ LOẠI BỎ conn.Open() để khắc phục ORA-50005
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Đăng ký thành công! Mật khẩu đã được băm (Hash).", "Thành công");
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi đăng ký: " + ex.Message, "Lỗi CSDL");
                }
                // Kết nối sẽ tự động đóng/hủy khi thoát khỏi khối 'using'
            }
        }

        private void Form_Register_Load(object sender, EventArgs e)
        {
            // Thêm các vai trò vào ComboBox
            cmbRegVaiTro.Items.Clear();
            cmbRegVaiTro.Items.Add("NHANVIEN");
            cmbRegVaiTro.Items.Add("KETOAN");
            // Thêm các vai trò khác nếu cần (ví dụ: "ADMIN")
        }
    }
}