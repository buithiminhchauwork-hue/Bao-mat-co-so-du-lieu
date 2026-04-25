using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;
using DEMO_QLBS_; 
namespace DEMO_QLBS_.Tuan_05
{

    public partial class Form_KhachHang : Form
    {
        private string _currentUsername;
        private string _currentRole;
        public Form_KhachHang()
        {
            InitializeComponent();
        }

        public Form_KhachHang(string username, string role) : this()
        {
            _currentUsername = username;
            _currentRole = role;
            if (_currentRole == "KETOAN")
            {
                btnLuuKH.Enabled = false;
            }
            // ---------------------------------------------

            try
            {
                LoadDataKhachHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load dữ liệu: " + ex.Message, "Lỗi");
            }
        }
        #region Button Lưu Khách Hàng - KẾT NỐI ĐÃ ĐÚNG
        private void btnLuuKH_Click(object sender, EventArgs e)
        {
            // 1. Lấy dữ liệu từ Form
            string maKH = txtMaKH.Text.Trim();
            string tenKH = txtTenKH.Text.Trim();
            string diaChi = txtDiaChiKH.Text.Trim();
            string sdtGoc = txtSDT.Text.Trim();
            DateTime ngaySinh = dtpNgaySinh.Value;
            string ghiChuGoc = txtGhiChuBaoMat.Text.Trim();  // Ghi chú bảo mật (RSA)

            if (string.IsNullOrEmpty(maKH) || string.IsNullOrEmpty(tenKH))
            {
                MessageBox.Show("Mã KH và Tên KH không được để trống.", "Cảnh báo");
                return;
            }

            try
            {
                // 2. Mã hóa SDT bằng AES (Cần lớp EncryptionUtil)
                string sdtDaMaHoa = EncryptionUtil.EncryptAES(sdtGoc);

                // 3. Mã hóa GHI CHÚ bằng RSA (Cần lớp RsaUtil)
                string ghiChuMaHoa = null;
                if (!string.IsNullOrEmpty(ghiChuGoc))
                    ghiChuMaHoa = RsaUtil.EncryptWithPublic(ghiChuGoc);

                // 4. Gọi Stored Procedure - SỬ DỤNG DBConnection.GetConnection()
                using (OracleConnection conn = DBConnection.GetConnection())
                {
                    if (conn == null) return; // Kết nối lỗi

                    using (OracleCommand cmd = new OracleCommand("SP_THEM_KHACHHANG_RSA", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("p_MaKH", OracleDbType.Varchar2).Value = maKH;
                        cmd.Parameters.Add("p_TenKH", OracleDbType.NVarchar2).Value = tenKH;
                        cmd.Parameters.Add("p_SDT_Encrypted", OracleDbType.Varchar2).Value = sdtDaMaHoa;
                        cmd.Parameters.Add("p_DiaChi", OracleDbType.NVarchar2).Value = diaChi;
                        cmd.Parameters.Add("p_NgaySinh", OracleDbType.Date).Value = ngaySinh;
                        cmd.Parameters.Add("p_GhiChuBaoMat_Encrypted", OracleDbType.Varchar2).Value = ghiChuMaHoa;

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Lưu KH + Ghi chú bảo mật RSA thành công.", "Thành công");
                LoadDataKhachHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi trong quá trình lưu dữ liệu: " + ex.Message, "Lỗi Ứng dụng");
            }
        }
        #endregion

        #region Load dữ liệu Khách Hàng - SỬ DỤNG TableAdapter
        private void LoadDataKhachHang()
        {
            try
            {
                using (OracleConnection conn = DBConnection.GetConnection())
                {
                    if (conn == null) return; // Kết nối lỗi

                    // 1. THIẾT LẬP CONTEXT TRƯỚC KHI TẢI DỮ LIỆU (QUAN TRỌNG CHO VPD)
                    string maND = DEMO_QLBS_.Tuan_04.UserSession.MaND; // Giả định MaND được lưu ở đây
                    DBConnection.SetUserContext(maND, _currentRole, conn);

                    // 2. Sử dụng OracleDataAdapter
                    OracleDataAdapter da = new OracleDataAdapter(
                        "SELECT MaKH, TenKH, SDT, DiaChi, NgaySinh, GhiChuBaoMat FROM KHACHHANG",
                        conn
                    );

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvKhachHang.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi");
            }
        }
        #endregion

        #region Click DataView
        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];

                // Hiển thị nguyên si dữ liệu đang có
                txtMaKH.Text = row.Cells["mAKHDataGridViewTextBoxColumn"].Value?.ToString() ?? "";
                txtTenKH.Text = row.Cells["tENKHDataGridViewTextBoxColumn"].Value?.ToString() ?? "";
                txtDiaChiKH.Text = row.Cells["dIACHIDataGridViewTextBoxColumn"].Value?.ToString() ?? "";

                var ngaySinhValue = row.Cells["nGAYSINHDataGridViewTextBoxColumn"].Value;
                if (ngaySinhValue != null && ngaySinhValue != DBNull.Value)
                    dtpNgaySinh.Value = Convert.ToDateTime(ngaySinhValue);

                // ❌ KHÔNG GIẢI MÃ — HIỂN THỊ NGUYÊN BẢN (SDT đã mã hóa)
                txtSDT.Text = row.Cells["SDT"].Value?.ToString() ?? "";

                // Hiển thị ghi chú dạng mã hóa
                txtGhiChuBaoMat.Text = row.Cells["GHICHUBAOMAT"].Value?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hiển thị dữ liệu: " + ex.Message, "Lỗi");
            }
        }
        #endregion

        private void Form_KhachHang_Load(object sender, EventArgs e)
        {
            // Load Data khi form mở
            LoadDataKhachHang();
        }

        #region “Giải mã (SDT)” - Cần lớp EncryptionUtil
        private void btnGiaiMaSDT_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvKhachHang.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một dòng trong bảng.", "Thông báo");
                    return;
                }

                // Lấy giá trị SDT đã mã hóa từ dòng được chọn
                string sdtMaHoa = dgvKhachHang.CurrentRow.Cells["SDT"].Value?.ToString();

                if (string.IsNullOrEmpty(sdtMaHoa))
                {
                    MessageBox.Show("Không có dữ liệu SDT để giải mã.", "Thông báo");
                    return;
                }

                // Giải mã AES (Cần EncryptionUtil.DecryptAES)
                string sdtGoc = EncryptionUtil.DecryptAES(sdtMaHoa);

                // Hiển thị ra textbox
                txtSDT.Text = sdtGoc;

                MessageBox.Show("Giải mã SDT thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi giải mã SDT: " + ex.Message, "Lỗi");
            }
        }
        #endregion
        private void dtpNgaySinh_ValueChanged(object sender, EventArgs e)
        {

        }

        #region Giải mã Ghi Chú Bảo Mật (RSA) - Chỉ ADMIN - Cần lớp RsaUtil
        private void btnGiaiMaGhiChu_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvKhachHang.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn 1 khách hàng.", "Thông báo");
                    return;
                }

                // Chỉ ADMIN mới xem được
                if (_currentRole != "ADMIN")
                {
                    MessageBox.Show("Chỉ ADMIN được xem ghi chú bảo mật.", "Cảnh báo");
                    return;
                }

                string ghiChuMaHoa = dgvKhachHang.CurrentRow.Cells["GHICHUBAOMAT"].Value?.ToString();
                if (string.IsNullOrEmpty(ghiChuMaHoa))
                {
                    MessageBox.Show("Không có dữ liệu GhiChuBaoMat.", "Thông báo");
                    return;
                }

                // Giải mã RSA (Cần RsaUtil.DecryptWithPrivate)
                string ghiChuGoc = RsaUtil.DecryptWithPrivate(ghiChuMaHoa);
                txtGhiChuBaoMat.Text = ghiChuGoc;

                MessageBox.Show("Giải mã ghi chú thành công.", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi giải mã ghi chú: " + ex.Message, "Lỗi");
            }
        }
        #endregion
    }
}