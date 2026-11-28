using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Lớp truy cập dữ liệu dùng chung: mọi DAO đều gọi Stored Procedure thông qua lớp này.
/// Chuỗi kết nối lấy từ Web.config (name="ConnectionString").
/// </summary>
public static class DataProvider
{
    private static string ChuoiKetNoi
    {
        get { return ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString; }
    }

    public static SqlParameter ThamSo(string ten, object giaTri)
    {
        return new SqlParameter(ten, giaTri ?? DBNull.Value);
    }

    private static SqlCommand TaoLenh(SqlConnection conn, string tenProc, SqlParameter[] thamSo)
    {
        SqlCommand cmd = new SqlCommand(tenProc, conn);
        cmd.CommandType = CommandType.StoredProcedure;
        if (thamSo != null && thamSo.Length > 0) cmd.Parameters.AddRange(thamSo);
        return cmd;
    }

    /// <summary>Gọi proc trả về bảng dữ liệu (SELECT).</summary>
    public static DataTable LayBang(string tenProc, params SqlParameter[] thamSo)
    {
        DataTable dt = new DataTable();
        using (SqlConnection conn = new SqlConnection(ChuoiKetNoi))
        using (SqlCommand cmd = TaoLenh(conn, tenProc, thamSo))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            da.Fill(dt);
        }
        return dt;
    }

    /// <summary>Gọi proc trả về một giá trị (ô đầu tiên của kết quả).</summary>
    public static object LayGiaTri(string tenProc, params SqlParameter[] thamSo)
    {
        using (SqlConnection conn = new SqlConnection(ChuoiKetNoi))
        using (SqlCommand cmd = TaoLenh(conn, tenProc, thamSo))
        {
            conn.Open();
            return cmd.ExecuteScalar();
        }
    }

    /// <summary>Gọi proc không cần kết quả (INSERT/UPDATE/DELETE).</summary>
    public static int ThucThi(string tenProc, params SqlParameter[] thamSo)
    {
        using (SqlConnection conn = new SqlConnection(ChuoiKetNoi))
        using (SqlCommand cmd = TaoLenh(conn, tenProc, thamSo))
        {
            conn.Open();
            return cmd.ExecuteNonQuery();
        }
    }

    /// <summary>Đọc một cột của DataRow, trả về giá trị mặc định nếu cột không có hoặc NULL.</summary>
    public static T Lay<T>(DataRow dong, string tenCot, T macDinh)
    {
        if (!dong.Table.Columns.Contains(tenCot) || dong.IsNull(tenCot)) return macDinh;
        return (T)Convert.ChangeType(dong[tenCot], typeof(T));
    }

    public static int LaySoNguyen(object giaTri)
    {
        return (giaTri == null || giaTri == DBNull.Value) ? 0 : Convert.ToInt32(giaTri);
    }
}
