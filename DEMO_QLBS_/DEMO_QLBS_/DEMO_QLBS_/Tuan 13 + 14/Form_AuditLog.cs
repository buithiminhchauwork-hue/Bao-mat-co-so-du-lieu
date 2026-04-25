using System;
using System.Data;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;
using DEMO_QLBS_.Tuan_04;    // để dùng UserSession & DBConnection

namespace DEMO_QLBS_.Tuan_13___14
{
    public partial class Form_AuditLog : Form
    {
        private string _currentRole;

        public Form_AuditLog()
        {
            InitializeComponent();

            // Lấy Role từ UserSession (đã set ở Form_Login)
            _currentRole = UserSession.Role;

            // 1. Fill ComboBox
            cmbLogType.Items.Add("Log thay đổi mật khẩu (Trigger)");
            cmbLogType.Items.Add("Log hệ thống (Standard Audit)");
            cmbLogType.Items.Add("Log Kiểm toán Chi tiết (FGA)"); // TUẦN 14
            cmbLogType.SelectedIndex = 0;

            // 2. Gán sự kiện nút
            btnLoadPasswordLog.Click += btnLoadPasswordLog_Click;
            btnLoadStandardLog.Click += btnLoadStandardLog_Click;
            btnLoadFgaLog.Click += btnLoadFgaLog_Click; // THÊM DÒNG NÀY ĐỂ KÍCH HOẠT FGA

            // 3. LOGIC RBAC (Kiểm soát quyền truy cập Log)

            // Mặc định: ADMIN có Full quyền 
            if (_currentRole == "KETOAN")
            {
                // Kế toán được xem Log Giải trình (Log Mật khẩu)
                btnLoadPasswordLog.Enabled = true;

                // Kế toán KHÔNG được xem Log Hệ thống/FGA 
                btnLoadStandardLog.Enabled = false;
                btnLoadFgaLog.Enabled = false; // Vô hiệu hóa nút FGA cho Kế toán
            }
            else if (_currentRole == "NHANVIEN")
            {
                // Nhân viên không được xem bất kỳ loại Log bảo mật nào
                btnLoadPasswordLog.Enabled = false;
                btnLoadStandardLog.Enabled = false;
                btnLoadFgaLog.Enabled = false;
            }
        }

        // =====================================================
        // 1) XEM LOG MẬT KHẨU (TỪ TRIGGER NGUOIDUNG_LOG)
        // =====================================================
        private void btnLoadPasswordLog_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection conn = DBConnection.GetConnection())
                {
                    if (conn == null) return;

                    string sql = @"
                        SELECT LogID, MaND_TacDong, ThoiGian, HanhDong, MoTa
                        FROM NGUOIDUNG_LOG
                        ORDER BY ThoiGian DESC";

                    OracleDataAdapter da = new OracleDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvAuditLog.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải log mật khẩu: " + ex.Message);
            }
        }

        // =====================================================
        // 2) XEM STANDARD AUDIT (DBA_AUDIT_TRAIL) - SỬA LỖI ORA-00942
        // =====================================================
        private void btnLoadStandardLog_Click(object sender, EventArgs e)
        {

            if (_currentRole != "ADMIN")
            {
                MessageBox.Show("Bạn KHÔNG CÓ QUYỀN xem Standard Audit Log!");
                return;
            }

            try
            {
                // LƯU Ý: Vẫn dùng GetConnection() không tham số, nên kết nối bằng QL_BanSach_N08
                using (OracleConnection conn = DBConnection.GetConnection())
                {
                    if (conn == null) return;

                    // KÍCH HOẠT ROLE: BẮT BUỘC để user kết nối nhận quyền.
                    // QL_BanSach_N08 PHẢI CÓ quyền SELECT ANY DICTIONARY hoặc SELECT_CATALOG_ROLE
                    OracleCommand cmdRole = new OracleCommand("SET ROLE ALL", conn);
                    cmdRole.ExecuteNonQuery();

                    string sql = @"
                    SELECT username, action_name, obj_name, returncode, timestamp
                    FROM DBA_AUDIT_TRAIL
                    ORDER BY timestamp DESC";

                    OracleDataAdapter da = new OracleDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvAuditLog.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải Standard Audit Log: " + ex.Message);
            }
        }

        private void Form_AuditLog_Load(object sender, EventArgs e)
        {
            // Giữ nguyên
        }

        // =====================================================
        // TUẦN 14 – XEM LOG FINE-GRAINED AUDITING (FGA)
        // =====================================================
        private void btnLoadFgaLog_Click(object sender, EventArgs e)
        {
            // Chỉ ADMIN xem được FGA (theo logic vô hiệu hóa nút)
            if (_currentRole != "ADMIN")
            {
                MessageBox.Show("Chỉ Quản trị viên mới có quyền xem Log FGA.",
                                "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // LƯU Ý: Vẫn dùng GetConnection() không tham số, nên kết nối bằng QL_BanSach_N08
                using (OracleConnection conn = DBConnection.GetConnection())
                {
                    if (conn == null) return;

                    // KÍCH HOẠT ROLE: Cần thiết để user kết nối nhận quyền SELECT DBA_FGA_AUDIT_TRAIL
                    OracleCommand cmdRole = new OracleCommand("SET ROLE ALL", conn);
                    cmdRole.ExecuteNonQuery();

                    string sql = @"
                    SELECT 
                        timestamp,
                        db_user,
                        os_user,
                        policy_name,
                        object_schema,
                        object_name,
                        sql_text
                    FROM DBA_FGA_AUDIT_TRAIL
                    ORDER BY timestamp DESC";

                    OracleDataAdapter da = new OracleDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvAuditLog.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải Log FGA: " + ex.Message);
            }
        }
    }
}