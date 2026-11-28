using System;
using System.Web;
using System.Web.UI.WebControls;

/// <summary>QTV xem/duyệt/xóa mọi bài; Nhà báo chỉ quản lý bài của chính mình.</summary>
public partial class Quanli_BaiViet : BasePage
{
    private DAO_BAI_VIET dao = new DAO_BAI_VIET();

    protected bool CoTheDuyet
    {
        get { return NguoiDung != null && NguoiDung.CoTheDuyetBai; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        YeuCauVaiTro(TaiKhoan.VT_QTV, TaiKhoan.VT_NHABAO);
        if (IsPostBack) return;

        string ok = Request.QueryString["ok"];
        if (ok == "them")
            HienThongBao(lblThongBao, NguoiDung.CoTheDuyetBai ? "Đã đăng bài viết." : "Đã gửi bài viết, đang chờ quản trị viên duyệt.", true);
        else if (ok == "sua")
            HienThongBao(lblThongBao, NguoiDung.CoTheDuyetBai ? "Đã cập nhật bài viết." : "Đã cập nhật bài viết, bài được chuyển về trạng thái chờ duyệt.", true);

        BindGrid();
    }

    protected string TuChoiHtml(object lyDo)
    {
        string s = Convert.ToString(lyDo);
        return string.IsNullOrEmpty(s) ? "" : "<div class=\"lydo\">Lý do từ chối: " + HttpUtility.HtmlEncode(s) + "</div>";
    }

    private void BindGrid()
    {
        int? maTacGia = NguoiDung.LaQuanTri ? null : (int?)NguoiDung.MaTK;
        int? trangThai = null;
        if (ddlTrangThai.SelectedValue != "") trangThai = int.Parse(ddlTrangThai.SelectedValue);
        string tuKhoa = txtTuKhoa.Text.Trim();
        if (tuKhoa.Length == 0) tuKhoa = null;

        gvBaiViet.DataSource = dao.QuanLy(maTacGia, trangThai, tuKhoa);
        gvBaiViet.DataBind();
    }

    protected void btnLoc_Click(object sender, EventArgs e)
    {
        gvBaiViet.PageIndex = 0;
        BindGrid();
    }

    protected void gvBaiViet_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvBaiViet.PageIndex = e.NewPageIndex;
        BindGrid();
    }

    protected void gvBaiViet_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName != "Duyet" && e.CommandName != "TuChoi" && e.CommandName != "Xoa") return;

        int maBV;
        if (!int.TryParse(Convert.ToString(e.CommandArgument), out maBV)) return;

        BaiViet bv = dao.LayTheoMa(maBV);
        if (bv == null)
        {
            HienThongBao(lblThongBao, "Bài viết không tồn tại.", false);
            BindGrid();
            return;
        }

        switch (e.CommandName)
        {
            case "Duyet":
                if (!NguoiDung.CoTheDuyetBai) { HienThongBao(lblThongBao, "Bạn không có quyền duyệt bài.", false); return; }
                dao.DoiTrangThai(maBV, BaiViet.DA_DANG, NguoiDung.MaTK, null);
                HienThongBao(lblThongBao, "Đã duyệt và đăng bài #" + maBV + ".", true);
                break;

            case "TuChoi":
                if (!NguoiDung.CoTheDuyetBai) { HienThongBao(lblThongBao, "Bạn không có quyền từ chối bài.", false); return; }
                ViewState["MaBVTuChoi"] = maBV;
                lblTuChoi.Text = "Từ chối bài #" + maBV + ": <b>" + HttpUtility.HtmlEncode(bv.TieuDe) + "</b>";
                txtLyDo.Text = "";
                pnlTuChoi.Visible = true;
                return;

            case "Xoa":
                if (!NguoiDung.CoTheXoaBai(bv))
                {
                    HienThongBao(lblThongBao, "Bạn không được xóa bài viết này (nhà báo không xóa được bài đã đăng).", false);
                    return;
                }
                dao.Xoa(maBV);
                HienThongBao(lblThongBao, "Đã xóa bài viết #" + maBV + ".", true);
                break;
        }
        BindGrid();
    }

    protected void btnXacNhanTuChoi_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        if (ViewState["MaBVTuChoi"] == null || !CoTheDuyet) return;

        int maBV = (int)ViewState["MaBVTuChoi"];
        dao.DoiTrangThai(maBV, BaiViet.TU_CHOI, NguoiDung.MaTK, txtLyDo.Text.Trim());
        ViewState.Remove("MaBVTuChoi");
        pnlTuChoi.Visible = false;
        HienThongBao(lblThongBao, "Đã từ chối bài #" + maBV + ".", true);
        BindGrid();
    }

    protected void btnHuyTuChoi_Click(object sender, EventArgs e)
    {
        ViewState.Remove("MaBVTuChoi");
        pnlTuChoi.Visible = false;
    }
}
