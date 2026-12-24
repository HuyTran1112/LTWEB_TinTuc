using System;
using System.Data;
using System.Web.UI.WebControls;

namespace BTL_WebTinTuc.Admin
{
    public partial class QuanLyBaiViet : System.Web.UI.Page
    {
        private DAO_BAIVIET daoBV = new DAO_BAIVIET();
        private DAO_CHUYENMUC daoCM = new DAO_CHUYENMUC();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Kiểm tra đăng nhập & quyền viết bài (chỉ QTV và NhaBao được vào)
            NguoiDung nd = Session["NguoiDung"] as NguoiDung;
            if (nd == null || !nd.CoQuyenVietBai())
            {
                Response.Redirect("~/DangNhap.aspx");
                return;
            }

            // Chỉ QTV mới thấy menu Quản lý chuyên mục và Tài khoản
            hl_ChuyenMuc.Visible = nd.CoQuyenQuanTri();
            hl_TaiKhoan.Visible = nd.CoQuyenQuanTri();

            string mauTen = nd.CoQuyenQuanTri() ? "color: #d93025;" : "color: #0055a5;";
            lb_NguoiDung.Text = "Đang đăng nhập: <b style='" + mauTen + "'>" + Server.HtmlEncode(nd.HoTen) + "</b>";

            if (!IsPostBack)
            {
                LoadChuyenMuc();
                LoadBaiViet(nd, 0);
            }
        }

        // Nạp chuyên mục vào DropDownList (Proc: sp_DS_ChuyenMuc)
        private void LoadChuyenMuc()
        {
            DataSet ds = daoCM.DS_ChuyenMuc();
            ddl_ChuyenMuc.DataSource = ds;
            ddl_ChuyenMuc.DataTextField = "TenChuyenMuc";
            ddl_ChuyenMuc.DataValueField = "MaChuyenMuc";
            ddl_ChuyenMuc.DataBind();
            ddl_ChuyenMuc.Items.Insert(0, new ListItem("-- Tất cả --", "0"));
        }

        // Nạp danh sách bài viết: QTV xem tất cả, NhaBao chỉ xem bài của mình
        // Proc: sp_DS_BaiViet / sp_DS_BaiViet_TheoChuyenMuc / sp_DS_BaiViet_TheoTacGia
        private void LoadBaiViet(NguoiDung nd, int maCM)
        {
            DataSet ds;
            if (maCM > 0)
                ds = daoBV.DS_BaiViet_TheoChuyenMuc(maCM);
            else if (nd.CoQuyenQuanTri())
                ds = daoBV.DS_BaiViet();
            else
                ds = daoBV.DS_BaiViet_TheoTacGia(nd.MaTaiKhoan);

            dgv_BaiViet.DataSource = ds;
            dgv_BaiViet.DataBind();
        }

        // Khi đổi chuyên mục trong ddl_ChuyenMuc
        protected void ddl_ChuyenMuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            NguoiDung nd = Session["NguoiDung"] as NguoiDung;
            int maCM = Convert.ToInt32(ddl_ChuyenMuc.SelectedValue);
            LoadBaiViet(nd, maCM);
        }

        // Bấm nút Sửa trên 1 dòng -> chuyển sang SuaBaiViet.aspx?id=...
        protected void dgv_BaiViet_RowEditing(object sender, GridViewEditEventArgs e)
        {
            int maBaiViet = Convert.ToInt32(dgv_BaiViet.DataKeys[e.NewEditIndex].Value);
            Response.Redirect("SuaBaiViet.aspx?id=" + maBaiViet);
        }

        // Bấm nút Xóa trên 1 dòng -> gọi proc sp_Xoa_BaiViet rồi nạp lại bảng
        protected void dgv_BaiViet_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            NguoiDung nd = Session["NguoiDung"] as NguoiDung;
            int maBaiViet = Convert.ToInt32(dgv_BaiViet.DataKeys[e.RowIndex].Value);
            daoBV.Xoa_BaiViet(maBaiViet);
            LoadBaiViet(nd, Convert.ToInt32(ddl_ChuyenMuc.SelectedValue));
        }
    }
}
