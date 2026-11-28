using System;
using System.Web.UI.WebControls;

public partial class Sua_BaiViet : BasePage
{
    private DAO_BAI_VIET dao = new DAO_BAI_VIET();

    private int MaBV
    {
        get
        {
            int v;
            int.TryParse(Request.QueryString["id"], out v);
            return v;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        YeuCauVaiTro(TaiKhoan.VT_QTV, TaiKhoan.VT_NHABAO);
        if (IsPostBack) return;

        BaiViet bv = dao.LayTheoMa(MaBV);
        if (bv == null)
            Response.Redirect("~/Admin/Quanli_BaiViet.aspx");
        if (!NguoiDung.CoTheSuaBai(bv))
            Response.Redirect("~/Trangchu.aspx?loi=quyen");

        ddlChuyenMuc.DataSource = new DAO_CHUYEN_MUC().LayDanhSach(false);
        ddlChuyenMuc.DataTextField = "TenCM";
        ddlChuyenMuc.DataValueField = "MaCM";
        ddlChuyenMuc.DataBind();
        ddlChuyenMuc.Items.Insert(0, new ListItem("-- Chọn chuyên mục --", ""));

        txtTieuDe.Text = bv.TieuDe;
        txtTomTat.Text = bv.TomTat;
        ftbNoiDung.Text = bv.NoiDung;
        ddlChuyenMuc.SelectedValue = bv.MaCM.ToString();
        imgHienTai.ImageUrl = Anh(bv.AnhDaiDien);
        chkNoiBat.Checked = bv.NoiBat;
        pnlNoiBat.Visible = NguoiDung.LaQuanTri;
        lblLuuY.Visible = !NguoiDung.CoTheDuyetBai;
    }

    protected void cvAnh_ServerValidate(object source, ServerValidateEventArgs args)
    {
        args.IsValid = !fuAnh.HasFile || TienIch.LaAnhHopLe(fuAnh);
    }

    protected void cvNoiDung_ServerValidate(object source, ServerValidateEventArgs args)
    {
        args.IsValid = TienIch.CoNoiDung(ftbNoiDung.Text);
    }

    protected void btnLuu_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        TaiKhoan tk = NguoiDung;

        BaiViet cu = dao.LayTheoMa(MaBV);
        if (cu == null || !tk.CoTheSuaBai(cu))
        {
            HienThongBao(lblThongBao, "Bạn không có quyền sửa bài viết này.", false);
            return;
        }

        try
        {
            BaiViet bv = new BaiViet();
            bv.MaBV = cu.MaBV;
            bv.TieuDe = txtTieuDe.Text.Trim();
            bv.TomTat = txtTomTat.Text.Trim();
            bv.NoiDung = ftbNoiDung.Text;
            bv.MaCM = int.Parse(ddlChuyenMuc.SelectedValue);
            // QTV giữ nguyên trạng thái; Nhà báo sửa xong phải chờ duyệt lại
            bv.TrangThai = tk.CoTheDuyetBai ? cu.TrangThai : BaiViet.CHO_DUYET;
            bv.NoiBat = tk.LaQuanTri ? chkNoiBat.Checked : cu.NoiBat;
            bv.AnhDaiDien = fuAnh.HasFile ? TienIch.LuuAnh(fuAnh) : null; // null = giữ ảnh cũ

            dao.Sua(bv);
        }
        catch (Exception ex)
        {
            HienThongBao(lblThongBao, "Không cập nhật được bài viết: " + ex.Message, false);
            return;
        }
        Response.Redirect("~/Admin/Quanli_BaiViet.aspx?ok=sua");
    }
}
