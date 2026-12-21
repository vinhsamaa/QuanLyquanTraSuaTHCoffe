using System.Data;
using Microsoft.Data.SqlClient;

namespace THCoffeeApp;

static class Db
{
    // Sửa Server cho khớp máy của bạn, ví dụ: .\SQLEXPRESS hoặc (localdb)\MSSQLLocalDB
    public static readonly string ConnStr =
        Environment.GetEnvironmentVariable("THCOFFEE_CONN")
        ?? @"Server=(localdb)\MSSQLLocalDB;Database=THCoffeeTea;Integrated Security=true;TrustServerCertificate=true;";

    public static SqlParameter P(string name, object? value) =>
        new(name, value ?? DBNull.Value);

    public static DataTable Query(string sql, params SqlParameter[] ps)
    {
        using var cn = new SqlConnection(ConnStr);
        using var cmd = new SqlCommand(sql, cn);
        cmd.Parameters.AddRange(ps);
        var dt = new DataTable();
        new SqlDataAdapter(cmd).Fill(dt);
        return dt;
    }

    public static object? Scalar(string sql, params SqlParameter[] ps)
    {
        using var cn = new SqlConnection(ConnStr);
        using var cmd = new SqlCommand(sql, cn);
        cmd.Parameters.AddRange(ps);
        cn.Open();
        var v = cmd.ExecuteScalar();
        return v == DBNull.Value ? null : v;
    }

    public static void Exec(string proc, params SqlParameter[] ps)
    {
        using var cn = new SqlConnection(ConnStr);
        using var cmd = new SqlCommand(proc, cn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddRange(ps);
        cn.Open();
        cmd.ExecuteNonQuery();
    }

    public static DataSet ProcToDataSet(string proc, params SqlParameter[] ps)
    {
        using var cn = new SqlConnection(ConnStr);
        using var cmd = new SqlCommand(proc, cn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddRange(ps);
        var ds = new DataSet();
        new SqlDataAdapter(cmd).Fill(ds);
        return ds;
    }

    public static int NonQuery(string sql, params SqlParameter[] ps)
    {
        using var cn = new SqlConnection(ConnStr);
        using var cmd = new SqlCommand(sql, cn);
        cmd.Parameters.AddRange(ps);
        cn.Open();
        return cmd.ExecuteNonQuery();
    }
}
