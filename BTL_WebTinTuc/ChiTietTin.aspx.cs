using System;
using System.Data;

namespace BTL_WebTinTuc
{
    public partial class ChiTietTin : System.Web.UI.Page
    {
        private DAO_BAIVIET daoBV = new DAO_BAIVIET();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                HienThiChiTiet();
        }

        // Đọc mã bài viết từ QueryString ?id=... và gọi proc sp_Chitiet_BaiViet
        private void HienThiChiTiet()
        {
            int maBaiViet;
            if (!int.TryParse(Request.QueryString["id"], out maBaiViet))
            {
                Response.Redirect("~/TrangChu.aspx");
                return;
            }

            DataSet ds = daoBV.Chitiet_BaiViet(maBaiViet);
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow r = ds.Tables[0].Rows[0];
                lb_TieuDe.Text = r["TieuDe"].ToString();
                lb_ChuyenMuc.Text = r["TenChuyenMuc"].ToString();
                lb_TacGia.Text = r["TenTacGia"].ToString();
                lb_NgayDang.Text = Convert.ToDateTime(r["NgayDang"]).ToString("dd/MM/yyyy HH:mm");
                lb_TomTat.Text = r["TomTat"].ToString();

                string anh = r["AnhDaiDien"].ToString();
                if (!string.IsNullOrEmpty(anh))
                    img_AnhDaiDien.ImageUrl = "~/" + anh;
                else
                    img_AnhDaiDien.Visible = false;

                // Dùng Literal để giữ nguyên định dạng HTML soạn từ FreeTextBox
                lit_NoiDung.Text = r["NoiDung"].ToString();
            }
            else
            {
                lb_TieuDe.Text = "Không tìm thấy bài viết.";
            }
        }
    }
}
