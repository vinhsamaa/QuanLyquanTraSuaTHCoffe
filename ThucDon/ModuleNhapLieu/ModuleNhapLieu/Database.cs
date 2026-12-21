using System;
using System.Data;
using System.Data.SqlClient;

namespace ModuleNhapLieu
{
    public static class Db
    {
        // Thay RO\DELL bằng Server name thực tế
        // nếu tên máy chủ trong SSMS khác.
        private static string connectionString =
            @"Data Source=Ro;Initial Catalog=THCoffeeTea;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name=""SQL Server Management Studio""";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static DataTable GetData(string sql)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static object NullIfEmpty(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return DBNull.Value;

            return value.Trim();
        }
    }
}
