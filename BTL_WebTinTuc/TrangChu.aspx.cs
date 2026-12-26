using System;
using System.Data;

namespace BTL_WebTinTuc
{
    public partial class TrangChu : System.Web.UI.Page
    {
        private DAO_BAIVIET daoBV = new DAO_BAIVIET();
        private DAO_CHUYENMUC daoCM = new DAO_CHUYENMUC();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HienThiDanhSach();
            }
        }

        // Tự lọc theo ?cm= (chuyên mục), ?tk= (tìm kiếm) hoặc hiện tất cả tin mới nhất
        private void HienThiDanhSach()
        {
            int maCM = 0;
            int.TryParse(Request.QueryString["cm"], out maCM);
            string tuKhoa = (Request.QueryString["tk"] ?? "").Trim();

            DataSet ds;

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                lb_TieuDeDanhSach.Text = "Kết quả tìm kiếm: \"" + Server.HtmlEncode(tuKhoa) + "\"";
                ds = daoBV.TimKiem_BaiViet(tuKhoa);
            }
            else if (maCM > 0)
            {
                lb_TieuDeDanhSach.Text = LayTenChuyenMuc(maCM);
                ds = daoBV.DS_BaiViet_TheoChuyenMuc(maCM);
            }
            else
            {
                lb_TieuDeDanhSach.Text = "Tin mới nhất";
                ds = daoBV.DS_BaiViet();
            }

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                rpt_BaiViet.DataSource = ds.Tables[0];
                rpt_BaiViet.DataBind();
                lb_ThongBao.Visible = false;
            }
            else
            {
                rpt_BaiViet.DataSource = null;
                rpt_BaiViet.DataBind();
                lb_ThongBao.Text = "Chưa có bài viết nào phù hợp.";
                lb_ThongBao.Visible = true;
            }
        }

        // Lấy tên chuyên mục từ mã để hiển thị tiêu đề
        private string LayTenChuyenMuc(int maCM)
        {
            DataSet ds = daoCM.DS_ChuyenMuc();
            if (ds != null && ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    if (Convert.ToInt32(row["MaChuyenMuc"]) == maCM)
                        return row["TenChuyenMuc"].ToString();
                }
            }
            return "Chuyên mục";
        }

        // Chuẩn hóa đường dẫn ảnh đại diện
        protected string LayDuongDanAnh(object anhObj)
        {
            if (anhObj == null) return "";
            string path = anhObj.ToString().Trim();
            if (string.IsNullOrEmpty(path)) return "";
            if (path.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return path;
            return ResolveUrl("~/" + path.TrimStart('~', '/'));
        }
    }
}
