using DEMO_QLBS_.Tuan_07;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace DEMO_QLBS_.Tuan_05
{
    public partial class Form_NCC : Form
    {
        private string _currentUsername;
        private string _currentRole;

        // Biến private lưu dữ liệu mã hóa hiện tại
        private string _currentHopDongMaHoa = null;
        private string _currentThongTinLienHeMaHoa = null;
        // Bổ sung cho Hybrid Encryption:
        private string _currentDanhGiaMaHoa = null;
        private string _currentAESKeyNccMaHoaRSA = null;

        public Form_NCC(string username, string role)
        {
            InitializeComponent();
            _currentUsername = username;
            _currentRole = role;
            LoadDataNCC();
        }

        public Form_NCC()
        {
            InitializeComponent();
        }

        #region Nut LUU_Click
        // =========================
        // Lưu NCC
        // =========================
        private void btnLuuNCC_Click(object sender, EventArgs e)
        {
            string maNCC = txtMaNCC.Text.Trim();
            string tenNCC = txtTenKH.Text.Trim();
            string diaChi = txtDiaChiNCC.Text.Trim();
            string thongTinLienHeGoc = txtThongTinLienHe.Text.Trim();
            string hopDongGoc = txtThongTinHopDong.Text.Trim();
            string danhGiaGoc = textBox1.Text.Trim(); // <--- Dữ liệu cần Mã hóa Lai

            if (string.IsNullOrEmpty(maNCC) || string.IsNullOrEmpty(tenNCC))
            {
                MessageBox.Show("Mã NCC và Tên NCC không được để trống.", "Cảnh báo");
                return;
            }

            // Biến lưu trữ bản mã và khóa
            string thongTinLienHeMaHoa = null;
            string hopDongMaHoa = null;
            string danhGiaMaHoa = null;
            string aesKeyNccMaHoaRSA = null;

            try
            {
                // 1. Mã hóa Thông tin liên hệ bằng AES (Fixed Key/IV, Giả định dùng EncryptionUtil)
                // Nếu bạn không có EncryptionUtil, bạn phải tự định nghĩa hàm này.
                thongTinLienHeMaHoa = EncryptionUtil.EncryptAES(thongTinLienHeGoc);

                // 2. Mã hóa Hợp đồng bằng RSA (Fixed Public Key)
                hopDongMaHoa = RsaUtil.EncryptWithPublic(hopDongGoc);

                // --- LOGIC MÃ HÓA LAI CHO ĐÁNH GIÁ (GIỐNG HỆT LƯƠNG) ---
                if (!string.IsNullOrEmpty(danhGiaGoc))
                {
                    var aesResult = DEMO_QLBS_.Tuan_07.EncryptionManager.AesEncrypt(danhGiaGoc);
                    danhGiaMaHoa = aesResult.Item1;
                    byte[] aesKey = aesResult.Item2;
                    byte[] aesIV = aesResult.Item3;

                    // Ghép Key và IV (16 + 16 = 32 bytes)
                    byte[] keyIvCombined = new byte[aesKey.Length + aesIV.Length];
                    Buffer.BlockCopy(aesKey, 0, keyIvCombined, 0, aesKey.Length);
                    Buffer.BlockCopy(aesIV, 0, keyIvCombined, aesKey.Length, aesIV.Length);

                    // Mã hóa Key và IV bằng RSA Public Key
                    aesKeyNccMaHoaRSA = DEMO_QLBS_.Tuan_07.EncryptionManager.RsaEncrypt(keyIvCombined);
                }
                // -------------------------------------------------------------------

                // Lưu vào Oracle bằng Stored Procedure SP_THEM_HOAC_CAPNHAT_NCC
                using (OracleConnection conn = DBConnection.GetConnection()) // Giả định DBConnection tồn tại
                {
                    if (conn == null) return;
                    if (conn.State != ConnectionState.Open) conn.Open();

                    using (OracleCommand cmd = new OracleCommand("SP_THEM_HOAC_CAPNHAT_NCC", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("P_MANCC", OracleDbType.Varchar2).Value = maNCC;
                        cmd.Parameters.Add("P_TENNCC", OracleDbType.NVarchar2).Value = tenNCC;
                        cmd.Parameters.Add("P_DIACHINCC", OracleDbType.NVarchar2).Value = diaChi;
                        cmd.Parameters.Add("P_THONGTINLIENHE_ENCRYPTED", OracleDbType.Varchar2).Value = thongTinLienHeMaHoa;
                        cmd.Parameters.Add("P_THONGTINHOPDONG_ENCRYPTED", OracleDbType.Varchar2).Value = hopDongMaHoa;

                        // --- THAM SỐ MÃ HÓA LAI ---
                        cmd.Parameters.Add("P_DANHGIA_ENC", OracleDbType.Varchar2).Value = danhGiaMaHoa;
                        cmd.Parameters.Add("P_AESKEY_NCC", OracleDbType.Varchar2).Value = aesKeyNccMaHoaRSA;

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Lưu NCC thành công (Đánh giá đã dùng Mã hóa Lai).", "Thành công");
                LoadDataNCC(); // Giả định hàm LoadDataNCC() tồn tại
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi trong quá trình lưu dữ liệu: " + ex.Message, "Lỗi Ứng dụng");
            }
        }
        #endregion

        #region Load du lieu
        private void LoadDataNCC()
        {
            try
            {
                // 1. Kết nối qua hàm chung
                using (OracleConnection conn = DBConnection.GetConnection())
                {
                    if (conn == null) return; 
                    // 2. Thiết lập Context (VPD) cho phiên làm việc này
                    string maUser = DEMO_QLBS_.Tuan_04.UserSession.MaND ?? _currentUsername;

                    // Hàm SetUserContext(string, string, OracleConnection) cần được gọi
                    DBConnection.SetUserContext(maUser, _currentRole, conn);

                    // 3. Sử dụng OracleDataAdapter để tải dữ liệu
                    OracleDataAdapter da = new OracleDataAdapter(
                        "SELECT MaNCC, TenNCC, DiaChiNCC, ThongTinLienHe, ThongTinHopDong, DanhGia_Enc, AESKey_NCC FROM NHACUNGCAP",
                        conn
                    );

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvNCC.DataSource = dt;
                }

                // Tạm thời tắt kiểm tra ràng buộc (Không cần thiết khi dùng DataAdapter, giữ lại nếu muốn)
                this.dS_NCC.EnforceConstraints = false;
                this.dS_NCC.EnforceConstraints = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu NCC: " + ex.Message, "Lỗi");
            }
        }

        #endregion

        #region DataView_Click
        // =========================
        // Khi click 1 dòng trong DataGridView
        // =========================
        private void dgvNCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var r = dgvNCC.Rows[e.RowIndex];

            txtMaNCC.Text = r.Cells["mANCCDataGridViewTextBoxColumn"].Value?.ToString() ?? "";
            txtTenKH.Text = r.Cells["tENNCCDataGridViewTextBoxColumn"].Value?.ToString() ?? "";
            txtDiaChiNCC.Text = r.Cells["dIACHINCCDataGridViewTextBoxColumn"].Value?.ToString() ?? "";

            _currentHopDongMaHoa = r.Cells["THONGTINHOPDONG"].Value?.ToString();
            _currentThongTinLienHeMaHoa = r.Cells["tHONGTINLIENHEDataGridViewTextBoxColumn"].Value?.ToString();

            // *** [CẬP NHẬT] Lấy dữ liệu mã hóa cho Hybrid Encryption ***
            _currentDanhGiaMaHoa = r.Cells["DANHGIA_ENC"].Value?.ToString();
            _currentAESKeyNccMaHoaRSA = r.Cells["AESKEY_NCC"].Value?.ToString();

            // Hiển thị ẩn dữ liệu
            txtThongTinLienHe.Text = "••••••••";
            txtThongTinHopDong.Text = "••••••••";
            textBox1.Text = "••••••••"; // textBox1 là ô nhập Đánh giá NCC
            txtAESKeyNCC.Text = "••••••••"; // Hiển thị ẩn khóa RSA
        }
        #endregion

        #region Nut gia ma Thong tin lien he
        // =========================
        // Giải mã Thông tin liên hệ (AES)
        // =========================
        private void btnGiaiMaTT_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_currentThongTinLienHeMaHoa))
                {
                    MessageBox.Show("Không có dữ liệu liên hệ để giải mã.", "Thông báo");
                    return;
                }

                string ttGoc = EncryptionUtil.DecryptAES(_currentThongTinLienHeMaHoa);
                txtThongTinLienHe.Text = ttGoc;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi giải mã Thông tin liên hệ: " + ex.Message, "Lỗi");
            }
        }
        #endregion

        #region Nut giai ma HOP DONG
        // =========================
        // Giải mã Hợp đồng (RSA)
        // =========================
        private void btnGiaiMaHopDong_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_currentHopDongMaHoa))
                {
                    MessageBox.Show("Không có dữ liệu hợp đồng để giải mã.", "Thông báo");
                    return;
                }

                // Nếu muốn giới hạn chỉ Admin xem, uncomment:
                //if (_currentRole != "ADMIN")
                //{
                //    MessageBox.Show("Chỉ ADMIN được xem hợp đồng.", "Cảnh báo");
                //    return;
                //}

                string hopDongGoc = RsaUtil.DecryptWithPrivate(_currentHopDongMaHoa);
                txtThongTinHopDong.Text = hopDongGoc;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi giải mã Hợp đồng: " + ex.Message, "Lỗi");
            }
        }
        #endregion

        #region Nut giai ma DANH GIA
        private void btnDG_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Kiểm tra dữ liệu
                if (string.IsNullOrEmpty(_currentDanhGiaMaHoa) || string.IsNullOrEmpty(_currentAESKeyNccMaHoaRSA))
                {
                    MessageBox.Show("Không có dữ liệu đánh giá hoặc khóa AES để giải mã.", "Thông báo");
                    return;
                }

                // 2. GIẢI MÃ KHÓA AES (RSA Decryption - GIỐNG HỆT LƯƠNG)
                byte[] keyIvCombinedDecrypted = DEMO_QLBS_.Tuan_07.EncryptionManager.RsaDecrypt(_currentAESKeyNccMaHoaRSA);

                if (keyIvCombinedDecrypted == null || keyIvCombinedDecrypted.Length != 32)
                {
                    MessageBox.Show("Lỗi giải mã Khóa AES! Kiểm tra Private Key/kích thước khóa.", "Lỗi Giải mã Khóa");
                    return;
                }

                byte[] aesKeyGoc = keyIvCombinedDecrypted.Take(16).ToArray();
                byte[] aesIVGoc = keyIvCombinedDecrypted.Skip(16).Take(16).ToArray();

                // Hiển thị khóa đã giải mã (Optional)
                txtAESKeyNCC.Text = Convert.ToBase64String(aesKeyGoc) + " (Key) + " + Convert.ToBase64String(aesIVGoc) + " (IV)";

                // 3. GIẢI MÃ BẢN MÃ ĐÁNH GIÁ (AES Decryption - DÙNG HÀM MỚI BỔ SUNG)
                string danhGiaGoc = DEMO_QLBS_.Tuan_07.EncryptionManager.AesDecryptWithKeyAndIV(_currentDanhGiaMaHoa, aesKeyGoc, aesIVGoc);

                // 4. HIỂN THỊ KẾT QUẢ
                textBox1.Text = danhGiaGoc;
                MessageBox.Show("Giải mã Đánh giá NCC thành công!", "Thành công");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi giải mã Đánh giá: " + ex.Message, "Lỗi Hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

    }
}
