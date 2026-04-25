using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;


namespace DEMO_QLBS_.Tuan_08
{
    public partial class Form_SessionInfo : Form
    {
        public Form_SessionInfo()
        {
            InitializeComponent();
        }
        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            LoadSessionData();
        }

        private void LoadSessionData()
        {
            // Gọi hàm lấy kết nối từ Class DBConnection (đã tạo trước đó)
            using (OracleConnection conn = DBConnection.GetConnection())
            {
                // Nếu kết nối null (bị lỗi kết nối) thì dừng
                if (conn == null) return;

                try
                {
                    // Câu lệnh SQL lấy thông tin session và format thời gian rảnh thành 'x phút y giây'
                    string sql = @"SELECT SID, SERIAL#, USERNAME, STATUS, 
                                          FLOOR(LAST_CALL_ET / 60) || ' phút ' || MOD(LAST_CALL_ET, 60) || ' giây' AS THOI_GIAN_CHO,
                                          TO_CHAR(LOGON_TIME, 'HH24:MI:SS DD/MM/YYYY') AS GIO_DANG_NHAP
                                   FROM V$SESSION 
                                   WHERE USERNAME = 'NHANVIEN_TEST'";
                    // Lưu ý: Chỉ soi user NHANVIEN_TEST để demo cho dễ

                    using (OracleDataAdapter da = new OracleDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // Đổ dữ liệu vào DataGridView
                        dgvSession.DataSource = dt;

                        // Chỉnh giao diện bảng cho đẹp (Tự động giãn cột)
                        if (dgvSession.Columns.Count > 0)
                        {
                            dgvSession.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        }
                    }
                }
                catch (OracleException ex)
                {
                    // Bắt lỗi ORA-00942: Nếu chưa cấp quyền xem bảng V$SESSION
                    if (ex.Number == 942)
                    {
                        MessageBox.Show("Lỗi quyền hạn: User hiện tại chưa được cấp quyền xem bảng V$SESSION.\n\n" +
                                        "Cách sửa: Vào SQL Plus (quyền SYS) chạy lệnh:\n" +
                                        "GRANT SELECT ON V_$SESSION TO QL_BanSach_N08;",
                                        "Thiếu quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Lỗi Oracle: " + ex.Message);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi hệ thống: " + ex.Message);
                }
            }
        }

    }
}
