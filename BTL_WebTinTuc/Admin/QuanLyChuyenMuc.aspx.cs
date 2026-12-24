using System;
using System.Web.UI.WebControls;

namespace BTL_WebTinTuc.Admin
{
    public partial class QuanLyChuyenMuc : System.Web.UI.Page
    {
        private DAO_CHUYENMUC daoCM = new DAO_CHUYENMUC();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Chỉ QTV mới được vào trang quản lý chuyên mục
            NguoiDung nd = Session["NguoiDung"] as NguoiDung;
            if (nd == null || !nd.CoQuyenQuanTri())
            {
                Response.Redirect("~/DangNhap.aspx");
                return;
            }

            if (!IsPostBack)
                LoadChuyenMuc();
        }

        // Nạp danh sách chuyên mục (Proc: sp_DS_ChuyenMuc)
        private void LoadChuyenMuc()
        {
            dgv_ChuyenMuc.DataSource = daoCM.DS_ChuyenMuc();
            dgv_ChuyenMuc.DataBind();
        }

        // Thêm chuyên mục mới (Proc: sp_Them_ChuyenMuc)
        protected void btn_ThemChuyenMuc_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_TenChuyenMuc.Text))
            {
                lb_ThongBao.Text = "Vui lòng nhập tên chuyên mục!";
                return;
            }

            ChuyenMuc cm = new ChuyenMuc();
            cm.TenChuyenMuc = txt_TenChuyenMuc.Text.Trim();
            cm.MoTa = txt_MoTa.Text.Trim();

            daoCM.Them_ChuyenMuc(cm);
            txt_TenChuyenMuc.Text = "";
            txt_MoTa.Text = "";
            lb_ThongBao.Text = "Đã thêm chuyên mục thành công!";
            LoadChuyenMuc();
        }

        // Xóa chuyên mục theo mã (Proc: sp_Xoa_ChuyenMuc)
        protected void dgv_ChuyenMuc_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int maCM = Convert.ToInt32(dgv_ChuyenMuc.DataKeys[e.RowIndex].Value);
            try
            {
                daoCM.Xoa_ChuyenMuc(maCM);
                lb_ThongBao.Text = "Đã xóa chuyên mục!";
                LoadChuyenMuc();
            }
            catch
            {
                // Chặn lỗi khóa ngoại nếu chuyên mục đang có bài viết
                lb_ThongBao.Text = "Không thể xóa vì chuyên mục này đang có bài viết!";
            }
        }
    }
}
