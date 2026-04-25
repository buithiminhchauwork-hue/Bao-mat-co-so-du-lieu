using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Windows.Forms;
using System;
using System.Linq;
using System.Configuration;

namespace DEMO_QLBS_.Tuan_07
{
    public partial class Form_NguoiDung : Form
    {
        public Form_NguoiDung()
        {
            InitializeComponent();
        }

        private void Form_NguoiDung_Load(object sender, EventArgs e)
        {
            // Tải dữ liệu vào bảng NGUOIDUNG (Sử dụng hàm đã sửa)
            LoadDataNguoiDung(); // <-- Gọi hàm đã sửa

            // Khởi tạo ComboBox Vai trò
            cboVaiTro.Items.Add("ADMIN");
            cboVaiTro.Items.Add("NHANVIEN");
            cboVaiTro.Items.Add("KETOAN");
            cboVaiTro.SelectedIndex = 1; // Mặc định chọn NHANVIEN
        } 

        #region Load Nguoi Dung
        private void LoadDataNguoiDung()
        {
            try
            {
                // Sử dụng hàm kết nối chung
                using (OracleConnection conn = DBConnection.GetConnection())
                {
                    if (conn == null) return; // Kiểm tra kết nối lỗi

                    // LƯU Ý: Nếu cần áp dụng VPD (Virtual Private Database), 
                    // bạn phải gọi SetUserContext ở đây trước khi tải:
                    // string maUser = DEMO_QLBS_.Tuan_04.UserSession.MaND; 
                    // string role = DEMO_QLBS_.Tuan_04.UserSession.Role;
                    // DBConnection.SetUserContext(maUser, role, conn);

                    // Sử dụng OracleDataAdapter
                    OracleDataAdapter da = new OracleDataAdapter(
                        "SELECT MaND, TenDangNhap, MatKhau, HoTen, VaiTro, MucLuong_Enc, AESKey_Luong FROM NGUOIDUNG",
                        conn
                    );

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Gán DataGridView DataSource (Giả định DataGridView tên là dgvNguoiDung)
                    dgvNguoiDung.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu người dùng: " + ex.Message, "Lỗi");
            }
        }
        #endregion

        #region Luu thong tin
        // --------------------------------------------------------------------
        // CHỨC NĂNG 1: LƯU THÔNG TIN (Mã hóa Lương)
        // --------------------------------------------------------------------
        private void btnLuuThongTin_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra và Chuẩn bị dữ liệu đầu vào
            string maND = txtMaND.Text.Trim();
            string tenDN = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            string plainTextLuong = txtMucLuong.Text.Trim();
            string vaiTro = (cboVaiTro.SelectedItem != null) ? cboVaiTro.SelectedItem.ToString() : null;

            if (string.IsNullOrEmpty(maND) ||
                string.IsNullOrEmpty(tenDN) ||
                string.IsNullOrEmpty(matKhau) ||
                string.IsNullOrEmpty(hoTen) ||
                string.IsNullOrEmpty(plainTextLuong) ||
                string.IsNullOrEmpty(vaiTro))
            {
                MessageBox.Show("Bạn chưa nhập đầy đủ thông tin yêu cầu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string luongEncBase64 = null;
            string aesKeyIvEncBase64 = null;

            try
            {
                // 2 & 3. MÃ HÓA LƯƠNG & KHÓA AES (Logic chính)
                var aesResult = EncryptionManager.AesEncrypt(plainTextLuong);
                luongEncBase64 = aesResult.Item1;
                byte[] aesKey = aesResult.Item2;
                byte[] aesIV = aesResult.Item3;

                // Ghép Key và IV
                byte[] keyIvCombined = new byte[aesKey.Length + aesIV.Length];
                Buffer.BlockCopy(aesKey, 0, keyIvCombined, 0, aesKey.Length);
                Buffer.BlockCopy(aesIV, 0, keyIvCombined, aesKey.Length, aesIV.Length);

                aesKeyIvEncBase64 = EncryptionManager.RsaEncrypt(keyIvCombined);

                if (string.IsNullOrEmpty(aesKeyIvEncBase64))
                {
                    MessageBox.Show("Lỗi RSA: Kiểm tra Public Key trong EncryptionManager.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                txtAESKeyEncrypted.Text = aesKeyIvEncBase64;

                // 4. GỌI STORED PROCEDURE để lưu dữ liệu
                using (OracleConnection conn = DBConnection.GetConnection())
                {
                    if (conn == null) return;
                    // KHÔNG gọi conn.Open() vì GetConnection() đã mở

                    using (OracleCommand cmd = new OracleCommand("SP_THEM_HOAC_CAPNHAT_NGUOIDUNG", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Ánh xạ tham số (PHẢI KHỚP với PL/SQL)
                        cmd.Parameters.Add("P_MAND", OracleDbType.Varchar2).Value = maND;
                        cmd.Parameters.Add("P_TENDN", OracleDbType.Varchar2).Value = tenDN;
                        cmd.Parameters.Add("P_MATKHAU", OracleDbType.Varchar2).Value = matKhau;
                        cmd.Parameters.Add("P_HOTEN", OracleDbType.Varchar2).Value = hoTen;
                        cmd.Parameters.Add("P_VAITRO", OracleDbType.Varchar2).Value = vaiTro;
                        cmd.Parameters.Add("P_LUONG_ENC", OracleDbType.Varchar2).Value = luongEncBase64;
                        cmd.Parameters.Add("P_AESKEY_ENC", OracleDbType.Varchar2).Value = aesKeyIvEncBase64;

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Lưu thông tin và Mã hóa Lương thành công!", "Thành công");
                LoadDataNguoiDung(); // Load lại danh sách sau khi lưu
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu qua SP: " + ex.Message, "Lỗi Hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Giai ma LUONG - Admin
        // --------------------------------------------------------------------
        // CHỨC NĂNG 2: GIẢI MÃ LƯƠNG (Chỉ ADMIN)
        // --------------------------------------------------------------------
        private void btnGiaiMaLai_Click(object sender, EventArgs e)
        {
            string maND = txtMaND.Text.Trim();

            // BƯỚC 1: TẢI DỮ LIỆU MÃ HÓA TỪ CSDL (Cần thực hiện SELECT trước khi giải mã)
            string luongEncBase64 = null;
            string aesKeyIvEncBase64 = null;

            if (string.IsNullOrEmpty(maND))
            {
                MessageBox.Show("Vui lòng nhập Mã người dùng hoặc chọn người dùng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // TẢI BẢN MÃ VÀ KHÓA MÃ HÓA
                string selectSql = "SELECT MucLuong_Enc, AESKey_Luong FROM NGUOIDUNG WHERE MaND = :MaND";

                using (OracleConnection conn = DBConnection.GetConnection())
                using (OracleCommand cmd = new OracleCommand(selectSql, conn))
                {
                    if (conn == null) return;

                    cmd.Parameters.Add("MaND", OracleDbType.Varchar2).Value = maND;

                    // KHÔNG gọi conn.Open() vì GetConnection() đã mở
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            luongEncBase64 = reader["MucLuong_Enc"] == DBNull.Value ? null : reader["MucLuong_Enc"].ToString();
                            aesKeyIvEncBase64 = reader["AESKey_Luong"] == DBNull.Value ? null : reader["AESKey_Luong"].ToString();
                            txtAESKeyEncrypted.Text = aesKeyIvEncBase64;
                        }
                    }
                }

                if (string.IsNullOrEmpty(aesKeyIvEncBase64) || string.IsNullOrEmpty(luongEncBase64))
                {
                    MessageBox.Show("Dữ liệu lương chưa được mã hóa hoặc không tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // BƯỚC 2: GIẢI MÃ KHÓA AES (RSA Decryption - Lấy Private Key)
                byte[] keyIvCombinedDecrypted = EncryptionManager.RsaDecrypt(aesKeyIvEncBase64);

                if (keyIvCombinedDecrypted == null || keyIvCombinedDecrypted.Length != 32)
                {
                    MessageBox.Show("Lỗi giải mã Khóa AES! Kiểm tra Private Key.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                byte[] aesKeyGoc = keyIvCombinedDecrypted.Take(16).ToArray();
                byte[] aesIVGoc = keyIvCombinedDecrypted.Skip(16).Take(16).ToArray();

                // BƯỚC 3: GỌI HÀM ORACLE ĐỂ GIẢI MÃ LƯƠNG (AES Decryption)
                string luongGoc = "";

                using (OracleConnection conn = DBConnection.GetConnection())
                using (OracleCommand cmd = new OracleCommand("SELECT DECRYPT_LUONG_MALAI(:luongEnc, :keyGoc, :ivGoc) FROM DUAL", conn))
                {
                    if (conn == null) return;
                    // KHÔNG gọi conn.Open()

                    cmd.Parameters.Add("luongEnc", OracleDbType.Varchar2).Value = luongEncBase64;
                    cmd.Parameters.Add("keyGoc", OracleDbType.Raw).Value = aesKeyGoc;
                    cmd.Parameters.Add("ivGoc", OracleDbType.Raw).Value = aesIVGoc;

                    luongGoc = cmd.ExecuteScalar()?.ToString();
                }

                // 4. HIỂN THỊ KẾT QUẢ
                txtMucLuong.Text = luongGoc;
                MessageBox.Show("Giải mã lương thành công!", "Thành công");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi giải mã dữ liệu: " + ex.Message, "Lỗi Hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Click DataView
        private void dgvNguoiDung_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = dgvNguoiDung.Rows[e.RowIndex];

                // 1. SỬA LỖI TÊN CỘT DƯỚI ĐÂY:

                // Cột MaND: Sử dụng tên cột đầy đủ được TableAdapter tạo ra
                // Tên thường là: maNDDataGridViewTextBoxColumn hoặc MaNDDataGridViewTextBoxColumn
                string maNDDuocChon = row.Cells["MaNDDataGridViewTextBoxColumn"].Value?.ToString() ?? "";
                // Nếu tên trên không hoạt động, thử:
                // string maNDDuocChon = row.Cells[0].Value?.ToString() ?? ""; // Giả sử MaND là cột đầu tiên

                if (string.IsNullOrEmpty(maNDDuocChon))
                {
                    MessageBox.Show("Dữ liệu Mã ND không hợp lệ trong hàng này.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 2. CẬP NHẬT CÁC CỘT KHÁC (cũng cần kiểm tra lại tên cột)
                txtMaND.Text = maNDDuocChon;
                txtTenDangNhap.Text = row.Cells["TenDangNhapDataGridViewTextBoxColumn"].Value?.ToString() ?? "";
                txtMatKhau.Text = row.Cells["MatKhauDataGridViewTextBoxColumn"].Value?.ToString() ?? "";
                txtHoTen.Text = row.Cells["HoTenDataGridViewTextBoxColumn"].Value?.ToString() ?? "";

                // Cập nhật ComboBox Vai trò
                string vaiTro = row.Cells["VaiTroDataGridViewTextBoxColumn"].Value?.ToString();
                if (!string.IsNullOrEmpty(vaiTro))
                {
                    cboVaiTro.SelectedIndex = cboVaiTro.Items.IndexOf(vaiTro);
                }

                txtMucLuong.Text = "******";

                // 3. Tải Khóa AES đã mã hóa
                LoadEncryptedDataForDisplay(maNDDuocChon);
            }
            catch (Exception ex)
            {
                // Hiển thị thông báo lỗi chi tiết để kiểm tra lại tên cột nếu cần
                MessageBox.Show("Lỗi khi hiển thị dữ liệu: Kiểm tra tên cột DataGridView: " + ex.Message, "Lỗi");
            }
        }
        #endregion

        
        private void LoadEncryptedDataForDisplay(string maND)
        {
            string selectKeySql = "SELECT AESKey_Luong FROM NGUOIDUNG WHERE MaND = :MaND";

            try
            {
                using (OracleConnection conn = DBConnection.GetConnection())
                {
                    if (conn == null) return;
                    if (conn.State != ConnectionState.Open) conn.Open();

                    using (OracleCommand cmd = new OracleCommand(selectKeySql, conn))
                    {
                        cmd.Parameters.Add("MaND", OracleDbType.Varchar2).Value = maND;

                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            // Hiển thị Khóa AES đã mã hóa vào TextBox
                            txtAESKeyEncrypted.Text = result.ToString();
                        }
                        else
                        {
                            txtAESKeyEncrypted.Text = "Chưa có khóa mã hóa.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Ghi lại lỗi hoặc hiển thị thông báo
                System.Diagnostics.Debug.WriteLine("Lỗi tải khóa: " + ex.Message);
                txtAESKeyEncrypted.Text = "Lỗi tải khóa.";
            }
        }

       
    }
}