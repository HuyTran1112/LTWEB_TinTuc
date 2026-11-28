using System;

public partial class Dang_nhap : BasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;

        if (Request.QueryString["dk"] == "1")
            HienThongBao(lblThongBao, "Đăng ký thành công! Hãy đăng nhập để tiếp tục.", true);
        else if (Request.QueryString["loi"] == "quyen")
            HienThongBao(lblThongBao, "Bạn không có quyền truy cập trang đó.", false);
        else if (!string.IsNullOrEmpty(Request.QueryString["returnUrl"]))
            HienThongBao(lblThongBao, "Vui lòng đăng nhập để tiếp tục.", false);

        if (PhienLamViec.DaDangNhap)
            Response.Redirect("~/Trangchu.aspx");
    }

    protected void btnDangNhap_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;

        string loi;
        TaiKhoan tk = new DAO_TAI_KHOAN().DangNhap(txtTenDangNhap.Text.Trim(), txtMatKhau.Text, out loi);
        if (tk == null)
        {
            HienThongBao(lblThongBao, loi, false);
            return;
        }

        PhienLamViec.DangNhap(tk);
        string url = Request.QueryString["returnUrl"];
        Response.Redirect(LaUrlNoiBo(url) ? url : "~/Trangchu.aspx");
    }
}
