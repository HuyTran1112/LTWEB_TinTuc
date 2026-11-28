using System;
using System.Web;
using System.Web.UI;

public partial class SiteMaster : System.Web.UI.MasterPage
{
    private DAO_CHUYEN_MUC daoChuyenMuc = new DAO_CHUYEN_MUC();

    protected void Page_Load(object sender, EventArgs e)
    {
        rptChuyenMuc.DataSource = daoChuyenMuc.LayDanhSach(true);
        rptChuyenMuc.DataBind();
        HienThiTaiKhoan();
    }

    /// <summary>Hiển thị thanh người dùng, bật/tắt liên kết theo quyền của vai trò hiện tại.</summary>
    private void HienThiTaiKhoan()
    {
        TaiKhoan tk = PhienLamViec.HienTai;
        pnlKhach.Visible = (tk == null);
        pnlThanhVien.Visible = (tk != null);
        if (tk == null) return;

        lblXinChao.Text = HttpUtility.HtmlEncode(tk.HoTen) + " (" + tk.TenVaiTro + ")";
        hlVietBai.Visible = tk.CoTheVietBai;
        hlQuanLyBai.Visible = tk.CoTheVietBai;
        hlQuanLyCM.Visible = tk.LaQuanTri;
        hlQuanLyTK.Visible = tk.LaQuanTri;
    }

    protected void btnTimKiem_Click(object sender, EventArgs e)
    {
        string tuKhoa = txtTimKiem.Text.Trim();
        if (tuKhoa.Length == 0)
            Response.Redirect("~/Trangchu.aspx");
        else
            Response.Redirect("~/Trangchu.aspx?tukhoa=" + Server.UrlEncode(tuKhoa));
    }

    protected void lnkDangXuat_Click(object sender, EventArgs e)
    {
        PhienLamViec.DangXuat();
        Response.Redirect("~/Trangchu.aspx");
    }
}
