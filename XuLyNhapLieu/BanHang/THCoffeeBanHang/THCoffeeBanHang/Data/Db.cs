using System.Data;
using Microsoft.Data.SqlClient;

namespace THCoffee.BanHang.Data;

/// <summary>Kết nối và chạy lệnh SQL. Mọi truy cập CSDL đi qua lớp này.</summary>
public static class Db
{
    // Đổi chuỗi kết nối này nếu không dùng LocalDB.
    // SQL Server thường: Server=localhost;Database=THCoffeeTea;Trusted_Connection=True;TrustServerCertificate=True;
    public const string ConnStr =
        @"Server=(localdb)\MSSQLLocalDB;Database=THCoffeeTea;Trusted_Connection=True;TrustServerCertificate=True;";

    public static SqlParameter P(string ten, object giaTri)
    {
        return new SqlParameter(ten, giaTri ?? DBNull.Value);
    }

    public static SqlConnection Mo()
    {
        var cn = new SqlConnection(ConnStr);
        cn.Open();
        return cn;
    }

    /// <summary>Chạy SELECT, trả về DataTable.</summary>
    public static DataTable Query(string sql, params SqlParameter[] ps)
    {
        using var cn = Mo();
        using var cmd = new SqlCommand(sql, cn);
        cmd.Parameters.AddRange(ps);
        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    /// <summary>Chạy lệnh không trả dữ liệu (INSERT, UPDATE, EXEC...).</summary>
    public static void Exec(string sql, params SqlParameter[] ps)
    {
        using var cn = Mo();
        using var cmd = new SqlCommand(sql, cn);
        cmd.Parameters.AddRange(ps);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Gọi thủ tục lưu trữ (không có tham số OUTPUT).</summary>
    public static void Proc(string ten, params SqlParameter[] ps)
    {
        using var cn = Mo();
        using var cmd = new SqlCommand(ten, cn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddRange(ps);
        cmd.ExecuteNonQuery();
    }
}
