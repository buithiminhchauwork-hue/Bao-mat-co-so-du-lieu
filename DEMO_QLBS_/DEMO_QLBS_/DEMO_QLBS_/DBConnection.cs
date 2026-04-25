using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

// Đảm bảo namespace này khớp với project chính của bạn
namespace DEMO_QLBS_
{
    // Cần đảm bảo rằng class DBConnection nằm trong Namespace gốc của project (ví dụ: DEMO_QLBS_)
    public class DBConnection
    {
        #region Tuan 04 Connection
        private const string ConnectionString =
            "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=ORCL1)));" +
            "User Id=QL_BanSach_N08;" +
            "Password=123;";

        public static OracleConnection GetConnection()
        {
            try
            {
                OracleConnection conn = new OracleConnection(ConnectionString);
                // KHÔNG NÊN mở kết nối ở đây. Hàm GetConnection() chỉ nên tạo đối tượng connection.
                // Việc gọi conn.Open() nên được thực hiện ở nơi gọi (như trong Form_Login)
                // Tuy nhiên, nếu bạn muốn giữ nguyên logic cũ:
                conn.Open();
                return conn;
            }
            catch (Exception ex)
            {
                // Thông báo lỗi chi tiết sẽ giúp bạn chẩn đoán
                MessageBox.Show("Lỗi kết nối CSDL Oracle: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
        #endregion

        #region Tuan 10 - VPD Context

        // --- CÁCH 1: Dùng cho Form Login (Tự tạo kết nối mới rồi đóng ngay) ---
        public static void SetUserContext(string username, string role)
        {
            // Trong code Form_Login.cs, bạn đã comment dòng gọi hàm này. 
            // Nếu bạn muốn dùng VPD, hãy bỏ comment trong Form_Login.cs.
            // Hàm này cần một DBConnection có thể GetConnection() thành công.
            using (OracleConnection conn = GetConnection())
            {
                if (conn == null) return;
                try
                {
                    // Đảm bảo thủ tục P_SET_CONTEXT tồn tại trong schema QL_BanSach_N08
                    OracleCommand cmd = new OracleCommand("P_SET_CONTEXT", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("p_user", OracleDbType.Varchar2).Value = username;
                    cmd.Parameters.Add("p_role", OracleDbType.Varchar2).Value = role;
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi thiết lập VPD: " + ex.Message);
                }
            }
        }

        // --- CÁCH 2: Dùng cho Form Hóa Đơn (Dùng chung kết nối đang mở để không mất Context) ---
        public static void SetUserContext(string username, string role, OracleConnection existingConn)
        {
            if (existingConn == null || existingConn.State != ConnectionState.Open) return;
            try
            {
                OracleCommand cmd = new OracleCommand("P_SET_CONTEXT", existingConn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("p_user", OracleDbType.Varchar2).Value = username;
                cmd.Parameters.Add("p_role", OracleDbType.Varchar2).Value = role;
                cmd.ExecuteNonQuery();
            }
            catch { /* Bỏ qua lỗi nếu chưa setup xong DB để không crash app */ }
        }

        #endregion
    }
}