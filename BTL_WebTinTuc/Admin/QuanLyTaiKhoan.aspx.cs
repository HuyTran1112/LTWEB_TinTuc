using System;
using System.Web.UI.WebControls;

namespace BTL_WebTinTuc.Admin
{
    public partial class QuanLyTaiKhoan : System.Web.UI.Page
    {
        private DAO_TAIKHOAN daoTK = new DAO_TAIKHOAN();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Chỉ QTV mới được vào trang phân quyền tài khoản
            NguoiDung nd = Session["NguoiDung"] as NguoiDung;
            if (nd == null || !nd.CoQuyenQuanTri())
            {
                Response.Redirect("~/DangNhap.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadNhomQuyen();
                LoadTaiKhoan();
            }
        }

        // Nạp 3 quyền (QTV, NhaBao, NguoiXem) vào ddl_Quyen (Proc: sp_DS_NhomQuyen)
        private void LoadNhomQuyen()
        {
            ddl_Quyen.DataSource = daoTK.DS_NhomQuyen();
            ddl_Quyen.DataTextField = "TenQuyen";
            ddl_Quyen.DataValueField = "MaQuyen";
            ddl_Quyen.DataBind();
        }

        // Nạp danh sách tài khoản (Proc: sp_DS_TaiKhoan)
        private void LoadTaiKhoan()
        {
            dgv_TaiKhoan.DataSource = daoTK.DS_TaiKhoan();
            dgv_TaiKhoan.DataBind();
        }

        // Tạo tài khoản mới kèm quyền được chọn (Proc: sp_DangKy_TaiKhoan)
        protected void btn_TaoTaiKhoan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_TenDangNhap.Text) || string.IsNullOrWhiteSpace(txt_MatKhau.Text))
            {
                lb_ThongBao.Text = "Vui lòng nhập đủ tên đăng nhập và mật khẩu!";
                return; //
            }

            int maQuyen = Convert.ToInt32(ddl_Quyen.SelectedValue);
            int kq = daoTK.DangKy_TaiKhoan(
                txt_TenDangNhap.Text.Trim(),
                txt_MatKhau.Text.Trim(),
                txt_HoTen.Text.Trim(),
                txt_Email.Text.Trim(),
                maQuyen
            );

            if (kq == -1)  
                lb_ThongBao.Text = "Tên đăng nhập đã tồn tại!";
            else
            {
                lb_ThongBao.Text = "Tạo tài khoản thành công!";
                txt_TenDangNhap.Text = "";
                txt_HoTen.Text = "";
                txt_Email.Text = "";
                LoadTaiKhoan();
            }
        }

        // Cấp nhanh quyền QTV / NhaBao / NguoiXem (Proc: sp_CapQuyen_TaiKhoan)
        protected void dgv_TaiKhoan_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "CapQTV" || e.CommandName == "CapNhaBao" || e.CommandName == "CapNguoiXem")
            {
                int maTK = Convert.ToInt32(e.CommandArgument);
                int maQuyen = e.CommandName == "CapQTV" ? 1 : (e.CommandName == "CapNhaBao" ? 2 : 3);
                daoTK.CapQuyen_TaiKhoan(maTK, maQuyen);
                lb_ThongBao.Text = "Đã cập nhật quyền thành công!";
                LoadTaiKhoan();
            }
        }

        // Xóa tài khoản theo mã (chặn QTV tự xóa chính mình) (Proc: sp_Xoa_TaiKhoan)
        protected void dgv_TaiKhoan_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            NguoiDung nd = Session["NguoiDung"] as NguoiDung;
            int maTK = Convert.ToInt32(dgv_TaiKhoan.DataKeys[e.RowIndex].Value);
            if (nd != null && nd.MaTaiKhoan == maTK)
            {
                lb_ThongBao.Text = "Không thể tự xóa tài khoản đang đăng nhập!";
                return;
            }

            try
            {
                daoTK.Xoa_TaiKhoan(maTK);
                lb_ThongBao.Text = "Đã xóa tài khoản!";
                LoadTaiKhoan();
            }
            catch
            {
                lb_ThongBao.Text = "Không thể xóa vì tài khoản này đang có bài viết!";
            }
        }
    }
}
