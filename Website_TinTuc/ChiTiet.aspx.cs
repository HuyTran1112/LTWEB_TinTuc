using System;
using System.Web;
using System.Web.UI.WebControls;

public partial class ChiTiet : BasePage
{
    private DAO_BAI_VIET daoBaiViet = new DAO_BAI_VIET();
    private DAO_BINH_LUAN daoBinhLuan = new DAO_BINH_LUAN();

    private int MaBV
    {
        get
        {
            int v;
            int.TryParse(Request.QueryString["id"], out v);
            return v;
        }
    }

    protected bool CoTheXoaBinhLuan
    {
        get { return NguoiDung != null && NguoiDung.CoTheXoaBinhLuan; }
    }

    /// <summary>Bài đã đăng thì ai cũng xem được; bài chưa đăng chỉ QTV hoặc tác giả xem được.</summary>
    private bool CoTheXem(BaiViet bv)
    {
        if (bv.DaDang) return true;
        TaiKhoan tk = NguoiDung;
        return tk != null && (tk.LaQuanTri || tk.MaTK == bv.MaTacGia);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;

        BaiViet bv = daoBaiViet.LayTheoMa(MaBV);
        if (bv == null || !CoTheXem(bv))
        {
            pnlBai.Visible = false;
            pnlBinhLuan.Visible = false;
            pnlKhongThay.Visible = true;
            return;
        }

        // Mỗi phiên làm việc chỉ tính 1 lượt xem cho mỗi bài
        string khoa = "DaXem_" + bv.MaBV;
        if (bv.DaDang && Session[khoa] == null)
        {
            daoBaiViet.TangLuotXem(bv.MaBV);
            Session[khoa] = true;
            bv.LuotXem++;
        }

        HienThiBai(bv);
        rptLienQuan.DataSource = daoBaiViet.LienQuan(bv.MaBV, 5);
        rptLienQuan.DataBind();

        pnlBinhLuan.Visible = bv.DaDang;
        if (bv.DaDang)
        {
            TaiKhoan tk = NguoiDung;
            pnlViet.Visible = (tk != null && tk.CoTheBinhLuan);
            pnlCanDangNhap.Visible = (tk == null);
            hlDangNhapBL.NavigateUrl = "~/Dang_nhap.aspx?returnUrl=" + Server.UrlEncode(Request.RawUrl);
            BindBinhLuan();
        }
    }

    private void HienThiBai(BaiViet bv)
    {
        Page.Title = bv.TieuDe;
        hlChuyenMuc.Text = HttpUtility.HtmlEncode(bv.TenCM);
        hlChuyenMuc.NavigateUrl = "~/Trangchu.aspx?cm=" + bv.MaCM;
        ltTieuDe.Text = HttpUtility.HtmlEncode(bv.TieuDe);
        ltMeta.Text = HttpUtility.HtmlEncode(bv.TenTacGia) + " &middot; "
            + (bv.NgayDang.HasValue ? bv.NgayDang.Value.ToString("dd/MM/yyyy HH:mm") : bv.NgayTao.ToString("dd/MM/yyyy HH:mm"))
            + " &middot; " + bv.LuotXem + " lượt xem";
        ltTomTat.Text = HttpUtility.HtmlEncode(bv.TomTat);
        ltNoiDung.Text = bv.NoiDung; // HTML do nhà báo/QTV soạn bằng FreeTextBox

        if (!string.IsNullOrEmpty(bv.AnhDaiDien))
        {
            imgAnh.ImageUrl = bv.AnhDaiDien;
            imgAnh.Visible = true;
        }
        if (!bv.DaDang)
        {
            HienThongBao(lblTrangThai, "Bài viết chưa được công bố (trạng thái: " + BaiViet.TenTrangThai(bv.TrangThai) + ").", false);
        }
    }

    private void BindBinhLuan()
    {
        System.Data.DataTable dt = daoBinhLuan.LayTheoBaiViet(MaBV);
        rptBinhLuan.DataSource = dt;
        rptBinhLuan.DataBind();
        lblSoBL.Text = dt.Rows.Count.ToString();
    }

    protected void btnGui_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;

        BaiViet bv = daoBaiViet.LayTheoMa(MaBV);
        TaiKhoan tk = NguoiDung;
        if (bv == null || !bv.DaDang || tk == null || !tk.CoTheBinhLuan) return;

        BinhLuan bl = new BinhLuan();
        bl.MaBV = bv.MaBV;
        bl.MaTK = tk.MaTK;
        bl.NoiDung = txtBinhLuan.Text.Trim();
        daoBinhLuan.Them(bl);

        txtBinhLuan.Text = "";
        BindBinhLuan();
    }

    protected void rptBinhLuan_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName != "Xoa") return;
        if (!CoTheXoaBinhLuan) return;

        int maBL;
        if (int.TryParse(Convert.ToString(e.CommandArgument), out maBL))
        {
            daoBinhLuan.Xoa(maBL);
            BindBinhLuan();
        }
    }
}
