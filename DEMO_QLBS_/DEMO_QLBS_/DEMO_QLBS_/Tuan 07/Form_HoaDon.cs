using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;
using Oracle.ManagedDataAccess.Client;
using DEMO_QLBS_;                
using DEMO_QLBS_.Tuan_07;      

namespace DEMO_QLBS_.Tuan_07
{
    public partial class Form_HoaDon : Form
    {
        // Khai báo các biến tạm thời để lưu Key & IV sau khi giải mã
        private byte[] AESKey;
        private byte[] AES_IV;

        // Biến toàn cục để lưu Vai trò người dùng (Admin, NhanVien, KeToan)
        private string _currentRole;
        private string _currentUser;

        // Constructor nhận tham số role
        public Form_HoaDon(string username, string role)
        {
            InitializeComponent();

            _currentUser = username;
            _currentRole = role;

            // GÁN SỰ KIỆN (Giữ nguyên)
            btnThemHoaDon.Click += new EventHandler(btnThemHoaDon_Click);
            btnMaHoa.Click += new EventHandler(btnMaHoa_Click);
            btnGiaiMa.Click += new EventHandler(btnGiaiMa_Click);
            btnLuuLoiNhuan.Click += new EventHandler(btnLuuLoiNhuan_Click);
            dgvHoaDon.CellClick += dgvHoaDon_CellClick;

            // ===========================
            // TUẦN 12: KHÓA CHỨC NĂNG CHO KẾ TOÁN 
            // ===========================
            if (_currentRole == "KETOAN")
            {
                btnThemHoaDon.Enabled = false;
                btnLuuLoiNhuan.Enabled = false;
                btnMaHoa.Enabled = false;
                // btnGiaiMa vẫn mở để Kế toán được xem
                // **THÊM MỚI:** Vô hiệu hóa các trường nhập liệu trên Tab 1
                txtMaHDNew.ReadOnly = true;
                txtMaKH.ReadOnly = true;
                txtMaND.ReadOnly = true;
                dtpNgayLap.Enabled = false; // DatePicker dùng Enabled
                txtTongTien.ReadOnly = true;

                // Lưu ý: Nếu có các Tab khác liên quan đến Chi Tiết Hóa Đơn (CTHD), 
                // bạn cũng cần ẩn/vô hiệu hóa các nút Sửa/Xóa/Thêm CTHD ở đó.
            }
        }


        // ============================================================
        // 1. NÚT MÃ HÓA (AES → RSA) 
        // ============================================================
        private void btnMaHoa_Click(object sender, EventArgs e)
        {
            string loiNhuan = txtLoiNhuan.Text.Trim();

            if (string.IsNullOrEmpty(loiNhuan))
            {
                MessageBox.Show("Vui lòng nhập lợi nhuận gốc vào Tab 'Quản lý Lợi nhuận'!");
                return;
            }

            try
            {
                // 1) Mã hóa AES → trả về (cipher, key, iv)
                var aesResult = EncryptionManager.AesEncrypt(loiNhuan);
                string encryptedLN = aesResult.Item1;
                AESKey = aesResult.Item2;
                AES_IV = aesResult.Item3;

                // 2) Ghép Key (16 bytes) + IV (16 bytes) thành 32 bytes
                byte[] keyIvCombined = new byte[AESKey.Length + AES_IV.Length];
                Buffer.BlockCopy(AESKey, 0, keyIvCombined, 0, AESKey.Length);
                Buffer.BlockCopy(AES_IV, 0, keyIvCombined, AESKey.Length, AES_IV.Length);

                // 3) Mã hóa RSA bằng Public Key (Mã hóa Key Đối Xứng)
                string encryptedAES = EncryptionManager.RsaEncrypt(keyIvCombined);

                if (encryptedAES == null)
                {
                    MessageBox.Show("RSA Encrypt lỗi! Kiểm tra PublicKey.");
                    return;
                }

                // 4) Hiển thị kết quả vào Tab Lưu và chuyển Tab
                rtbOutput.Text = encryptedLN;
                txtAESKeyHD.Text = encryptedAES;

                MessageBox.Show("Đã mã hóa thành công! Chuyển sang Tab 'Kết quả & Lưu' để lưu vào CSDL.");

                // Tự động chuyển sang Tab Lưu (TabIndex 2)
                tabControlChucNang.SelectedIndex = 2;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi Mã hóa: " + ex.Message);
            }
        }

        // ============================================================
        // 2. NÚT LƯU (gọi SP_CAPNHAT_LOINHUAN) 
        // ============================================================
        private void btnLuuLoiNhuan_Click(object sender, EventArgs e)
        {
            // --- [DAC CHECK] KIỂM TRA QUYỀN KẾ TOÁN --- (Giữ nguyên)
            if (_currentRole == "KETOAN")
            {
                MessageBox.Show("⛔ BẠN KHÔNG CÓ QUYỀN!\n\nVai trò KẾ TOÁN chỉ được xem, không được phép chỉnh sửa dữ liệu.",
                                "Từ chối truy cập (DAC)", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // --- NẾU KHÔNG PHẢI KẾ TOÁN THÌ CHẠY TIẾP ---
            string maHD = txtMaHDNew.Text.Trim();
            string encLN = rtbOutput.Text.Trim();
            string encAES = txtAESKeyHD.Text.Trim();

            if (maHD == "" || encLN == "" || encAES == "")
            {
                MessageBox.Show("Bạn cần chọn Mã HD/Mã hóa Lợi nhuận trước khi lưu!");
                return;
            }

            try
            {
                // SỬA: Sử dụng DBConnection.GetConnection()
                using (OracleConnection conn = DBConnection.GetConnection())
                {
                    if (conn == null) return; // Kiểm tra nếu kết nối thất bại

                    // KHÔNG cần conn.Open() vì GetConnection đã mở

                    OracleCommand cmd = new OracleCommand("SP_CAPNHAT_LOINHUAN", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("p_MaHD", maHD);
                    cmd.Parameters.Add("p_LoiNhuan_Enc", encLN);
                    cmd.Parameters.Add("p_AESKey_HD", encAES);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Lưu Lợi nhuận đã mã hóa thành công!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message);
            }
        }

        // ============================================================
        // 3. NÚT GIẢI MÃ (RSA → AES) 
        // ============================================================
        private void btnGiaiMa_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy dữ liệu mã hóa từ Tab Kết quả & Lưu
                string encryptedLN = rtbOutput.Text.Trim();
                string encryptedAES = txtAESKeyHD.Text.Trim();

                if (string.IsNullOrEmpty(encryptedLN) || string.IsNullOrEmpty(encryptedAES))
                {
                    MessageBox.Show("Thiếu dữ liệu để giải mã! Vui lòng chọn một dòng Hóa đơn đã mã hóa.");
                    return;
                }

                // A) Giải mã RSA (dùng Private Key) để lấy Key và IV của AES
                byte[] keyIvCombined = EncryptionManager.RsaDecrypt(encryptedAES);

                if (keyIvCombined == null || keyIvCombined.Length != 32)
                {
                    MessageBox.Show("Giải mã RSA lỗi! Key không hợp lệ hoặc PrivateKey không đúng.");
                    return;
                }

                // Tách Key (16 bytes) và IV (16 bytes)
                AESKey = keyIvCombined.Take(16).ToArray();
                AES_IV = keyIvCombined.Skip(16).Take(16).ToArray();

                // B) Giải mã AES (dùng Key và IV vừa tìm được)
                string decrypted = DecryptAES(encryptedLN, AESKey, AES_IV);

                // Hiển thị Lợi nhuận gốc vào TextBox trong Tab Quản lý Lợi nhuận
                txtLoiNhuan.Text = decrypted;

                MessageBox.Show("Giải mã thành công! Lợi nhuận gốc đã được hiển thị.");

                // Tự động chuyển sang Tab Mã hóa để xem kết quả giải mã (TabIndex 1)
                tabControlChucNang.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giải mã lỗi: " + ex.Message);
            }
        }

        // Hàm giải mã AES (Helper) - KHÔNG ĐỔI
        private string DecryptAES(string encryptedText, byte[] key, byte[] iv)
        {
            using (var aes = System.Security.Cryptography.Aes.Create())
            {
                aes.KeySize = 128;
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                var decryptor = aes.CreateDecryptor(key, iv);
                byte[] cipherBytes = Convert.FromBase64String(encryptedText);
                byte[] plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);

                return Encoding.UTF8.GetString(plainBytes);
            }
        }

        // ============================================================
        // 4. Load DataGridView - DÙNG VPD CONTEXT
        // ============================================================
        private void Form_HoaDon_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // SỬA: Sử dụng DBConnection.GetConnection()
                using (OracleConnection conn = DBConnection.GetConnection())
                {
                    if (conn == null) return; // Kiểm tra nếu kết nối thất bại

                    // 1. Gọi đúng namespace chứa UserSession (Tuan_04)
                    // (Giả định UserSession là lớp static nằm trong Tuan_04)
                    string maND_Dung = DEMO_QLBS_.Tuan_04.UserSession.MaND;

                    MessageBox.Show($"Đang lọc dữ liệu cho User: [{maND_Dung}] - Role: [{_currentRole}]");

                    // 2. Truyền mã nhân viên vào Context (SỬ DỤNG HÀM DÙNG KẾT NỐI ĐANG MỞ)
                    // Hàm SetUserContext(string, string, OracleConnection) được dùng để giữ Context trong cùng session.
                    DBConnection.SetUserContext(maND_Dung, _currentRole, conn);

                    // Lấy tất cả các cột cần thiết (Lưu ý: VPD sẽ lọc các dòng dựa trên Context)
                    OracleDataAdapter da = new OracleDataAdapter(
                        "SELECT MaHD, MaKH, MaND, NgayLap, TongTien, LoiNhuan_Enc, AESKey_HD FROM HOADON",
                        conn
                    );

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvHoaDon.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        // Hàm xử lý sự kiện CellClick cho DataGridView - KHÔNG ĐỔI
        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvHoaDon.Rows[e.RowIndex];

                    // 1. Tải thông tin cơ bản sang Tab 1
                    txtMaHDNew.Text = row.Cells["MaHD"].Value.ToString();
                    txtMaKH.Text = row.Cells["MaKH"].Value.ToString();
                    txtMaND.Text = row.Cells["MaND"].Value.ToString();
                    txtTongTien.Text = row.Cells["TongTien"].Value.ToString();

                    if (row.Cells["NgayLap"].Value != DBNull.Value)
                    {
                        dtpNgayLap.Value = Convert.ToDateTime(row.Cells["NgayLap"].Value);
                    }

                    // 2. Tải dữ liệu ĐÃ MÃ HÓA sang Tab 3
                    if (row.Cells["LoiNhuan_Enc"].Value != DBNull.Value)
                        rtbOutput.Text = row.Cells["LoiNhuan_Enc"].Value.ToString();
                    else rtbOutput.Clear();

                    if (row.Cells["AESKey_HD"].Value != DBNull.Value)
                        txtAESKeyHD.Text = row.Cells["AESKey_HD"].Value.ToString();
                    else txtAESKeyHD.Clear();

                    // Xóa trắng ô lợi nhuận gốc để đảm bảo an toàn
                    txtLoiNhuan.Clear();

                    tabControlChucNang.SelectedIndex = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải thông tin chi tiết: " + ex.Message);
                }
            }
        }

        // ============================================================
        // 5. NÚT THÊM HÓA ĐƠN MỚI 
        // ============================================================
        private void btnThemHoaDon_Click(object sender, EventArgs e)
        {
            // --- [DAC CHECK] KIỂM TRA QUYỀN KẾ TOÁN --- (Giữ nguyên)
            if (_currentRole == "KETOAN")
            {
                MessageBox.Show("⛔ BẠN KHÔNG CÓ QUYỀN!\n\nVai trò KẾ TOÁN không được phép tạo hóa đơn mới.",
                                "Từ chối truy cập (DAC)", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // --- NẾU KHÔNG PHẢI KẾ TOÁN THÌ CHẠY TIẾP ---
            string maHD = txtMaHDNew.Text.Trim();
            string maKH = txtMaKH.Text.Trim();
            string maND = txtMaND.Text.Trim();
            DateTime ngayLap = dtpNgayLap.Value;

            if (!decimal.TryParse(txtTongTien.Text.Trim(), out decimal tongTien))
            {
                MessageBox.Show("Tổng tiền không hợp lệ. Vui lòng nhập số.");
                return;
            }

            if (string.IsNullOrEmpty(maHD) || string.IsNullOrEmpty(maKH) || string.IsNullOrEmpty(maND))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã Hóa đơn, Mã Khách hàng và Mã Người dùng.");
                return;
            }

            try
            {
                
                using (OracleConnection conn = DBConnection.GetConnection())
                {
                    if (conn == null) return; 


                    OracleCommand cmd = new OracleCommand("SP_THEM_HOADON_MOI", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("p_MaHD", maHD);
                    cmd.Parameters.Add("p_MaKH", maKH);
                    cmd.Parameters.Add("p_MaND", maND);
                    cmd.Parameters.Add("p_TongTien", tongTien);
                    cmd.Parameters.Add("p_NgayLap", ngayLap);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Thêm hóa đơn mới thành công! Bạn có thể chuyển sang Tab 'Mã hóa Lợi nhuận'.");
                LoadData();
                tabControlChucNang.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm hóa đơn: " + ex.Message);
            }
        }
    }
}