using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// Lớp cơ sở cho mọi trang: kiểm tra đăng nhập/phân quyền và các hàm hiển thị dùng chung.
/// </summary>
public class BasePage : Page
{
    protected override void OnInit(EventArgs e)
    {
        // Tắt unobtrusive validation ngay trong code (không cần sửa Web.config)
        UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
        base.OnInit(e);
    }

    protected TaiKhoan NguoiDung
    {
        get { return PhienLamViec.HienTai; }
    }

    /// <summary>Chưa đăng nhập -> chuyển tới trang đăng nhập; sai vai trò -> về trang chủ.</summary>
    protected void YeuCauVaiTro(params string[] vaiTroChoPhep)
    {
        TaiKhoan tk = NguoiDung;
        if (tk == null)
        {
            Response.Redirect("~/Dang_nhap.aspx?returnUrl=" + Server.UrlEncode(Request.RawUrl), true);
            return;
        }
        if (Array.IndexOf(vaiTroChoPhep, tk.VaiTro) < 0)
        {
            Response.Redirect("~/Trangchu.aspx?loi=quyen", true);
        }
    }

    protected void HienThongBao(Label lbl, string noiDung, bool thanhCong)
    {
        lbl.Text = HttpUtility.HtmlEncode(noiDung);
        lbl.CssClass = thanhCong ? "msg ok" : "msg err";
        lbl.Visible = true;
    }

    /// <summary>Chỉ cho phép chuyển hướng tới địa chỉ nội bộ (chống open redirect).</summary>
    protected bool LaUrlNoiBo(string url)
    {
        if (string.IsNullOrEmpty(url) || url[0] != '/') return false;
        return url.Length == 1 || (url[1] != '/' && url[1] != '\\');
    }

    // ----- Hàm dùng trong cú pháp data-binding của aspx -----
    protected string Anh(object duongDan)
    {
        string s = Convert.ToString(duongDan);
        return ResolveUrl(string.IsNullOrEmpty(s) ? "~/images/no-image.svg" : s);
    }

    protected string TenVaiTro(object vaiTro)
    {
        return TaiKhoan.TenVaiTroTu(Convert.ToString(vaiTro));
    }

    protected string TenTrangThai(object trangThai)
    {
        return BaiViet.TenTrangThai(Convert.ToInt32(trangThai));
    }

    protected string Ngay(object giaTri)
    {
        if (giaTri == null || giaTri == DBNull.Value) return "";
        return Convert.ToDateTime(giaTri).ToString("dd/MM/yyyy HH:mm");
    }
}
