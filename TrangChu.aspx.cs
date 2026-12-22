using System;
using System.Data;
using System.Web.UI.WebControls;

namespace BTL_WebTinTuc
{
    public partial class TrangChu : System.Web.UI.Page
    {
        // Khởi tạo 2 lớp DAO viết IN HOA
        private DAO_CHUYENMUC daoCM = new DAO_CHUYENMUC();
        private DAO_BAIVIET daoBV = new DAO_BAIVIET();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadChuyenMuc();
                LoadBaiViet(0, "");
            }
        }

        // Nạp danh sách chuyên mục vào DropDownList
        // Proc: sp_DS_ChuyenMuc
        private void LoadChuyenMuc()
        {
            DataSet ds = daoCM.DS_ChuyenMuc();
            ddl_ChuyenMuc.DataSource = ds;
            ddl_ChuyenMuc.DataTextField = "TenChuyenMuc";
            ddl_ChuyenMuc.DataValueField = "MaChuyenMuc";
            ddl_ChuyenMuc.DataBind();
            // Thêm mục đầu tiên để xem toàn bộ bài viết
            ddl_ChuyenMuc.Items.Insert(0, new ListItem("-- Tất cả chuyên mục --", "0"));
        }

        // Nạp bài viết theo từ khóa, chuyên mục, hoặc toàn bộ
        // Proc: sp_TimKiem_BaiViet / sp_DS_BaiViet_TheoChuyenMuc / sp_DS_BaiViet
        private void LoadBaiViet(int maChuyenMuc, string tuKhoa)
        {
            DataSet ds;
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                ds = daoBV.TimKiem_BaiViet(tuKhoa.Trim());
            else if (maChuyenMuc > 0)
                ds = daoBV.DS_BaiViet_TheoChuyenMuc(maChuyenMuc);
            else
                ds = daoBV.DS_BaiViet();

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                rpt_BaiViet.DataSource = ds;
                rpt_BaiViet.DataBind();
                lb_ThongBao.Text = "";
            }
            else
            {
                rpt_BaiViet.DataSource = null;
                rpt_BaiViet.DataBind();
                lb_ThongBao.Text = "Không tìm thấy bài viết nào phù hợp.";
            }
        }

        // Sự kiện đổi chuyên mục trong ddl_ChuyenMuc
        protected void ddl_ChuyenMuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            int maCM = Convert.ToInt32(ddl_ChuyenMuc.SelectedValue);
            txt_TuKhoa.Text = "";
            LoadBaiViet(maCM, "");
        }

        // Sự kiện bấm nút Tìm
        protected void btn_TimKiem_Click(object sender, EventArgs e)
        {
            LoadBaiViet(0, txt_TuKhoa.Text);
        }
    }
}
