using System;
using System.Data;
using System.IO;

namespace BTL_WebTinTuc.Admin
{
    public partial class SuaBaiViet : System.Web.UI.Page
    {
        private DAO_CHUYENMUC daoCM = new DAO_CHUYENMUC();
        private DAO_BAIVIET daoBV = new DAO_BAIVIET();

        protected void Page_Load(object sender, EventArgs e)
        {
            NguoiDung nd = Session["NguoiDung"] as NguoiDung;
            if (nd == null || !nd.CoQuyenVietBai())
            {
                Response.Redirect("~/DangNhap.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadChuyenMuc();
                LoadChiTietBaiViet();
            }
        }

        // Nạp danh sách chuyên mục (Proc: sp_DS_ChuyenMuc)
        private void LoadChuyenMuc()
        {
            DataSet ds = daoCM.DS_ChuyenMuc();
            ddl_ChuyenMuc.DataSource = ds;
            ddl_ChuyenMuc.DataTextField = "TenChuyenMuc";
            ddl_ChuyenMuc.DataValueField = "MaChuyenMuc";
            ddl_ChuyenMuc.DataBind();
        }

        // Nạp dữ liệu cũ của bài viết theo ?id=... (Proc: sp_Chitiet_BaiViet)
        private void LoadChiTietBaiViet()
        {
            int maBaiViet;
            if (!int.TryParse(Request.QueryString["id"], out maBaiViet))
            {
                Response.Redirect("QuanLyBaiViet.aspx");
                return;
            }

            DataSet ds = daoBV.Chitiet_BaiViet(maBaiViet);
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow r = ds.Tables[0].Rows[0];
                txt_TieuDe.Text = r["TieuDe"].ToString();
                txt_TomTat.Text = r["TomTat"].ToString();
                ftb_NoiDung.Text = r["NoiDung"].ToString();
                ddl_ChuyenMuc.SelectedValue = r["MaChuyenMuc"].ToString();

                // Lưu đường dẫn ảnh cũ vào ViewState để dùng lại khi bấm Cập nhật
                string anhCu = r["AnhDaiDien"].ToString();
                ViewState["AnhCu"] = anhCu;
                if (!string.IsNullOrEmpty(anhCu))
                    img_AnhCu.ImageUrl = "~/" + anhCu;
                else
                    img_AnhCu.Visible = false;
            }
        }

        // Cập nhật bài viết (Proc: sp_Sua_BaiViet)
        protected void btn_CapNhat_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int maBaiViet = Convert.ToInt32(Request.QueryString["id"]);
            string anh = ViewState["AnhCu"] != null ? ViewState["AnhCu"].ToString() : "";

            // Nếu có chọn ảnh mới thì xóa ảnh cũ (nếu tồn tại) rồi lưu ảnh mới
            if (ful_AnhDaiDien.HasFile)
            {
                string thuMuc = Server.MapPath("~/AnhBaiViet/");
                if (!Directory.Exists(thuMuc)) Directory.CreateDirectory(thuMuc);

                if (!string.IsNullOrEmpty(anh) && File.Exists(Server.MapPath("~/" + anh)))
                    File.Delete(Server.MapPath("~/" + anh));

                string tenGoc = Path.GetFileNameWithoutExtension(ful_AnhDaiDien.FileName);
                string duoi = Path.GetExtension(ful_AnhDaiDien.FileName);
                NguoiDung nd = Session["NguoiDung"] as NguoiDung;
                string tenTacGia = nd != null ? ChuanHoaTenFile(nd.HoTen) : "TacGia";
                string tenMoi = DateTime.Now.ToString("ddMMyy_HHmmss") + "_" + tenTacGia + "_" + maBaiViet.ToString("D2") + Path.GetExtension(ful_AnhDaiDien.FileName);

                ful_AnhDaiDien.SaveAs(thuMuc + tenMoi);
                anh = "AnhBaiViet/" + tenMoi;
            }

            BaiViet bv = new BaiViet();
            bv.MaBaiViet = maBaiViet;
            bv.TieuDe = txt_TieuDe.Text.Trim();
            bv.TomTat = txt_TomTat.Text.Trim();
            bv.NoiDung = ftb_NoiDung.Text;
            bv.AnhDaiDien = anh;
            bv.MaChuyenMuc = Convert.ToInt32(ddl_ChuyenMuc.SelectedValue);

            daoBV.Sua_BaiViet(bv);
            Response.Redirect("QuanLyBaiViet.aspx");
        }

        private string ChuanHoaTenFile(string hoTen)
        {
            if (string.IsNullOrWhiteSpace(hoTen)) return "TacGia";
            string normalized = hoTen.Normalize(System.Text.NormalizationForm.FormD);
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            foreach (char c in normalized)
            {
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            string khongDau = sb.ToString().Replace('đ', 'd').Replace('Đ', 'D');
            return System.Text.RegularExpressions.Regex.Replace(khongDau, @"[^a-zA-Z0-9]", "");
        }
    }
}
