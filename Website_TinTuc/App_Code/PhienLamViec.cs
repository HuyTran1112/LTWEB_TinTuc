using System.Web;

/// <summary>Quản lý trạng thái đăng nhập bằng Session (chương 4).</summary>
public static class PhienLamViec
{
    private const string KHOA = "TaiKhoan";

    public static TaiKhoan HienTai
    {
        get
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx == null || ctx.Session == null) return null;
            return ctx.Session[KHOA] as TaiKhoan;
        }
    }

    public static bool DaDangNhap
    {
        get { return HienTai != null; }
    }

    public static void DangNhap(TaiKhoan tk)
    {
        HttpContext.Current.Session[KHOA] = tk;
    }

    public static void DangXuat()
    {
        HttpContext.Current.Session.Remove(KHOA);
        HttpContext.Current.Session.Abandon();
    }
}
