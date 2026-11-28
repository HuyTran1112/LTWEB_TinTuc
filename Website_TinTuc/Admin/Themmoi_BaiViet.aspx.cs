using System;
using System.Web.UI.WebControls;

public partial class Themmoi_BaiViet : BasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        YeuCauVaiTro(TaiKhoan.VT_QTV, TaiKhoan.VT_NHABAO);
        if (IsPostBack) return;

        ddlChuyenMuc.DataSource = new DAO_CHUYEN_MUC().LayDanhSach(false);
        ddlChuyenMuc.DataTextField = "TenCM";
        ddlChuyenMuc.DataValueField = "MaCM";
        ddlChuyenMuc.DataBind();
        ddlChuyenMuc.Items.Insert(0, new ListItem("-- Chọn chuyên mục --", ""));

        pnlNoiBat.Visible = NguoiDung.LaQuanTri; // chỉ QTV được đánh dấu tin nổi bật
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
        if (!tk.CoTheVietBai) return;

        try
        {
            BaiViet bv = new BaiViet();
            bv.TieuDe = txtTieuDe.Text.Trim();
            bv.TomTat = txtTomTat.Text.Trim();
            bv.NoiDung = ftbNoiDung.Text;
            bv.MaCM = int.Parse(ddlChuyenMuc.SelectedValue);
            bv.MaTacGia = tk.MaTK;
            // QTV đăng ngay; Nhà báo gửi chờ duyệt
            bv.TrangThai = tk.CoTheDuyetBai ? BaiViet.DA_DANG : BaiViet.CHO_DUYET;
            bv.NoiBat = tk.LaQuanTri && chkNoiBat.Checked;
            bv.AnhDaiDien = fuAnh.HasFile ? TienIch.LuuAnh(fuAnh) : null;

            new DAO_BAI_VIET().Them(bv);
        }
        catch (Exception ex)
        {
            HienThongBao(lblThongBao, "Không lưu được bài viết: " + ex.Message, false);
            return;
        }
        Response.Redirect("~/Admin/Quanli_BaiViet.aspx?ok=them");
    }
}
