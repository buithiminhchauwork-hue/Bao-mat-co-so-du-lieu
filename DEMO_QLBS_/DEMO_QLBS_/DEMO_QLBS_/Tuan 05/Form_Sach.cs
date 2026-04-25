using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DEMO_QLBS_.Tuan_05
{
    public partial class Form_Sach : Form
    {
        private string _currentMaND;
        private string _currentRole;

        public Form_Sach(string maND, string role)
        {
            InitializeComponent();
            _currentMaND = maND;
            _currentRole = role;

            SetupPermissions();
            LoadDataSach();
        }

        // =================================================================================
        // 1. PHÂN QUYỀN GIAO DIỆN (Đã thêm khóa nút Giải Mã)
        // =================================================================================
        private void SetupPermissions()
        {
            // Kiểm tra nếu KHÔNG PHẢI ADMIN
            if (_currentRole.Trim().ToUpper() != "ADMIN")
            {
                // Khóa các nút chức năng thay đổi dữ liệu
                btnLuuSach.Enabled = false;
                btnXoaSach.Enabled = false;
                btnCapNhatGiaVon.Enabled = false;

                // --- MỚI: Khóa luôn nút Giải mã giá vốn ---
                btnGiaiMaGiaVon.Enabled = false;

                // Các Textbox chỉ đọc
                txtMaSach.ReadOnly = true;
                txtTenSach.ReadOnly = true;
                txtTacGia.ReadOnly = true;
                txtGiaBan.ReadOnly = true;
                txtSoLuongTon.ReadOnly = true;
                txtGiaVon.ReadOnly = true;
            }
        }

        private void SetOracleContext(OracleConnection conn)
        {
            try
            {
                using (OracleCommand cmd = new OracleCommand("QL_BANSACH_N08.P_SET_CONTEXT", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.BindByName = true;
                    string safeMaND = _currentMaND == null ? "" : _currentMaND.Trim().ToUpper();
                    string safeRole = _currentRole == null ? "" : _currentRole.Trim().ToUpper();

                    cmd.Parameters.Add("p_MaND_Input", OracleDbType.Varchar2).Value = safeMaND;
                    cmd.Parameters.Add("p_VaiTro_Input", OracleDbType.Varchar2).Value = safeRole;
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { Console.WriteLine("Lỗi Set Context: " + ex.Message); }
        }

        // =================================================================================
        // 2. LOAD DỮ LIỆU (Đã thêm ẩn cột GIAVON và MAXACNHAN cho Nhân viên)
        // =================================================================================
        private void LoadDataSach()
        {
            try
            {
                using (OracleConnection conn = DBConnection.GetConnection())
                {
                    if (conn == null) return;
                    if (conn.State != ConnectionState.Open) conn.Open();
                    SetOracleContext(conn);

                    // Lấy tất cả cột
                    string sql = @"SELECT MASACH, TENSACH, TACGIA, SOLUONGTON, GIABAN, GIAVON, MAXACNHAN 
                                   FROM SACH ORDER BY MASACH";

                    OracleDataAdapter da = new OracleDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvSach.Columns.Clear();
                    dgvSach.AutoGenerateColumns = true;
                    dgvSach.DataSource = dt;

                    // --- XỬ LÝ HIỂN THỊ CỘT THEO QUYỀN ---
                    bool isAdmin = _currentRole.Trim().ToUpper() == "ADMIN";

                    // 1. Cột GIÁ VỐN (GIAVON)
                    // - ADMIN: Thấy cột này
                    // - NHANVIEN: Ẩn cột này đi
                    if (dgvSach.Columns.Contains("GIAVON"))
                    {
                        dgvSach.Columns["GIAVON"].Visible = isAdmin;

                        // Nếu là Admin thì format số tiền cho đẹp
                        if (isAdmin) dgvSach.Columns["GIAVON"].DefaultCellStyle.Format = "N0";
                    }

                    // 2. Cột CHỮ KÝ SỐ (MAXACNHAN)
                    // - ADMIN: Thấy cột
                    // - NHANVIEN: Ẩn cột
                    if (dgvSach.Columns.Contains("MAXACNHAN"))
                    {
                        dgvSach.Columns["MAXACNHAN"].Visible = isAdmin;
                    }

                    // 3. Các cột khác (Format tiền tệ)
                    if (dgvSach.Columns.Contains("GIABAN")) dgvSach.Columns["GIABAN"].DefaultCellStyle.Format = "N0";

                    // 4. Đặt tên hiển thị tiếng Việt (Optional)
                    if (dgvSach.Columns.Contains("MASACH")) dgvSach.Columns["MASACH"].HeaderText = "Mã Sách";
                    if (dgvSach.Columns.Contains("TENSACH")) dgvSach.Columns["TENSACH"].HeaderText = "Tên Sách";
                    if (dgvSach.Columns.Contains("TACGIA")) dgvSach.Columns["TACGIA"].HeaderText = "Tác Giả";
                    if (dgvSach.Columns.Contains("SOLUONGTON")) dgvSach.Columns["SOLUONGTON"].HeaderText = "SL Tồn";
                    if (dgvSach.Columns.Contains("GIABAN")) dgvSach.Columns["GIABAN"].HeaderText = "Giá Bán";
                    if (dgvSach.Columns.Contains("GIAVON")) dgvSach.Columns["GIAVON"].HeaderText = "Giá Vốn";
                    if (dgvSach.Columns.Contains("MAXACNHAN")) dgvSach.Columns["MAXACNHAN"].HeaderText = "Chữ Ký Số";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        // ========================================================================
        // CÁC HÀM SỰ KIỆN KHÁC (GIỮ NGUYÊN)
        // ========================================================================
        private void btnLuuSach_Click(object sender, EventArgs e)
        {
            if (_currentRole.ToUpper() != "ADMIN")
            {
                MessageBox.Show("Chỉ ADMIN mới được thêm sách!");
                return;
            }

            string maSach = txtMaSach.Text.Trim();
            string tenSach = txtTenSach.Text.Trim();
            string tacGia = txtTacGia.Text.Trim();
            string giaVonGoc = txtGiaVon.Text.Trim();

            if (maSach == "" || txtGiaBan.Text == "" || txtSoLuongTon.Text == "" || giaVonGoc == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            try
            {
                int soLuong = int.Parse(txtSoLuongTon.Text);
                int giaBan = int.Parse(txtGiaBan.Text);
                string giaVonMaHoa = EncryptionUtil.EncryptAES(giaVonGoc);
                string dataToSign = $"{maSach}|{giaBan}|{giaVonMaHoa}";
                string chuKySo = RsaUtil.SignData(dataToSign);

                using (OracleConnection conn = DBConnection.GetConnection())
                {
                    if (conn.State != ConnectionState.Open) conn.Open();
                    SetOracleContext(conn);

                    using (OracleCommand cmd = new OracleCommand("SP_THEM_SACH_RSA", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.BindByName = true;

                        cmd.Parameters.Add("p_MaSach", OracleDbType.Varchar2).Value = maSach;
                        cmd.Parameters.Add("p_TenSach", OracleDbType.NVarchar2).Value = tenSach;
                        cmd.Parameters.Add("p_TacGia", OracleDbType.NVarchar2).Value = tacGia;
                        cmd.Parameters.Add("p_SoLuongTon", OracleDbType.Int32).Value = soLuong;
                        cmd.Parameters.Add("p_GiaBan", OracleDbType.Int32).Value = giaBan;
                        cmd.Parameters.Add("p_GiaVon_Encrypted", OracleDbType.Varchar2).Value = giaVonMaHoa;
                        cmd.Parameters.Add("p_MaXacNhan", OracleDbType.Varchar2).Value = chuKySo;

                        cmd.ExecuteNonQuery();
                    }
                }

                LoadDataSach();
                txtMaSach.Clear(); txtTenSach.Clear(); txtGiaVon.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm sách: " + ex.Message);
            }
        }

        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                DataGridViewRow row = dgvSach.Rows[e.RowIndex];

                txtMaSach.Text = row.Cells["MASACH"].Value?.ToString();
                txtTenSach.Text = row.Cells["TENSACH"].Value?.ToString();
                txtTacGia.Text = row.Cells["TACGIA"].Value?.ToString();
                txtSoLuongTon.Text = row.Cells["SOLUONGTON"].Value?.ToString();
                txtGiaBan.Text = row.Cells["GIABAN"].Value?.ToString();
                txtGiaVon.Text = "";

                string signature = "";
                if (dgvSach.Columns.Contains("MAXACNHAN") && row.Cells["MAXACNHAN"].Value != null)
                {
                    signature = row.Cells["MAXACNHAN"].Value.ToString();
                }

                if (!string.IsNullOrEmpty(signature))
                    txtChuKyDayDu.Text = signature;
                else
                    txtChuKyDayDu.Text = "(Trống hoặc ẩn)";
            }
            catch { }
        }

        private void btnXemChuKy_Click(object sender, EventArgs e)
        {
            if (dgvSach.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng sách!");
                return;
            }

            try
            {
                // Dù cột bị ẩn (Visible=false) thì vẫn lấy được giá trị bằng code
                var val = dgvSach.CurrentRow.Cells["MAXACNHAN"].Value;
                if (val != null && val != DBNull.Value && !string.IsNullOrWhiteSpace(val.ToString()))
                {
                    txtChuKyDayDu.Text = val.ToString();
                    MessageBox.Show("Đã lấy chữ ký thành công!\n(Kiểm tra Textbox bên dưới)");
                }
                else
                {
                    txtChuKyDayDu.Text = "";
                    MessageBox.Show("Sách này không có chữ ký số!");
                }
            }
            catch
            {
                MessageBox.Show("Không đọc được cột MAXACNHAN.");
            }
        }

        private void btnCapNhatGiaVon_Click(object sender, EventArgs e)
        {
            if (_currentRole.ToUpper() != "ADMIN") { MessageBox.Show("Chỉ ADMIN mới được cập nhật!"); return; }
            string maSach = txtMaSach.Text.Trim();
            string giaVonMoi = txtGiaVon.Text.Trim();

            if (string.IsNullOrEmpty(maSach) || string.IsNullOrEmpty(giaVonMoi)) { MessageBox.Show("Thiếu thông tin!"); return; }

            try
            {
                string giaVonMaHoa = EncryptionUtil.EncryptAES(giaVonMoi);
                using (OracleConnection conn = DBConnection.GetConnection())
                {
                    if (conn.State != ConnectionState.Open) conn.Open();
                    SetOracleContext(conn);
                    using (OracleCommand cmd = new OracleCommand("SP_CAPNHAT_GIAVON", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.BindByName = true;
                        cmd.Parameters.Add("p_MaSach", OracleDbType.Varchar2).Value = maSach;
                        cmd.Parameters.Add("p_GiaVon_Encrypted", OracleDbType.Varchar2).Value = giaVonMaHoa;
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Cập nhật thành công!");
                LoadDataSach();
                txtGiaVon.Text = "";
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnXoaSach_Click(object sender, EventArgs e)
        {
            if (_currentRole.ToUpper() != "ADMIN") return;
            if (MessageBox.Show("Xóa sách này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.No) return;
            try
            {
                using (OracleConnection conn = DBConnection.GetConnection())
                {
                    if (conn.State != ConnectionState.Open) conn.Open();
                    SetOracleContext(conn);
                    using (OracleCommand cmd = new OracleCommand("SP_XOA_SACH", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.BindByName = true;
                        cmd.Parameters.Add("p_MaSach", OracleDbType.Varchar2).Value = txtMaSach.Text;
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Đã xóa!");
                LoadDataSach();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnGiaiMaGiaVon_Click(object sender, EventArgs e)
        {
            // Kiểm tra thêm 1 lần nữa cho chắc
            if (_currentRole.ToUpper() != "ADMIN")
            {
                MessageBox.Show("Bạn không có quyền giải mã!");
                return;
            }

            string maSach = txtMaSach.Text.Trim();
            if (string.IsNullOrEmpty(maSach)) return;
            try
            {
                using (OracleConnection conn = DBConnection.GetConnection())
                {
                    if (conn.State != ConnectionState.Open) conn.Open();
                    SetOracleContext(conn);
                    string sql = "SELECT decrypt_aes_oracle(GIAVON) FROM SACH WHERE MASACH = :maSach";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(":maSach", OracleDbType.Varchar2).Value = maSach;
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            txtGiaVon.Text = result.ToString();
                            MessageBox.Show("Giá vốn: " + result.ToString());
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi giải mã: " + ex.Message); }
        }

        private void Form_Sach_Load(object sender, EventArgs e) { }
        private void txtMaSach_TextChanged(object sender, EventArgs e) { }
        private void dgvSach_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}