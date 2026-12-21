
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Quanlytrasua
{
    public class KetNoiSQL
    {
        private static string chuoiKetNoi =
            @"Data Source=P201-GV\MISASME2017;
              Initial Catalog=THCoffeeTea;
              Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(chuoiKetNoi);
        }

        public static bool KiemTraKetNoi()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối SQL: " + ex.Message);
                return false;
            }
        }
    }
}
