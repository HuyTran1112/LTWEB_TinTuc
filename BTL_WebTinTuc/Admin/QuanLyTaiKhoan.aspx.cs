using System;
using System.Web.UI.WebControls;

namespace BTL_WebTinTuc.Admin
{
    public partial class QuanLyTaiKhoan : System.Web.UI.Page
    {
        private DAO_TAIKHOAN daoTK = new DAO_TAIKHOAN();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Chỉ TongQTV (0) và QTV (1) mới được vào trang quản lý tài khoản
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

        // Nạp nhóm quyền vào ddl_Quyen (Proc: sp_DS_NhomQuyen -> chỉ trả quyền 1, 2, 3)
        private void LoadNhomQuyen()
        {
            ddl_Quyen.DataSource = daoTK.DS_NhomQuyen();
            ddl_Quyen.DataTextField = "TenQuyen";
            ddl_Quyen.DataValueField = "MaQuyen";
            ddl_Quyen.DataBind();
        }

        // Nạp danh sách tài khoản kèm quyền hiện tại (Proc: sp_DS_TaiKhoan)
        private void LoadTaiKhoan()
        {
            dgv_TaiKhoan.DataSource = daoTK.DS_TaiKhoan();
            dgv_TaiKhoan.DataBind();
        }

        // Luật hiển thị nút đổi quyền:
        // - Không ai được đổi quyền chính mình và không ai đổi được quyền TongQTV (0)
        // - TongQTV (0) đổi được quyền của cả 1, 2, 3
        // - QTV (1) đổi được quyền của 2 (NhaBao) và 3 (NguoiXem)
        protected bool CoTheDoiQuyen(object maTKObj, object maQuyenObj)
        {
            NguoiDung nd = Session["NguoiDung"] as NguoiDung;
            if (nd == null || !nd.CoQuyenQuanTri()) return false;

            int maTK = Convert.ToInt32(maTKObj);
            int maQuyenDong = Convert.ToInt32(maQuyenObj);

            if (maQuyenDong == 0 || maTK == nd.MaTaiKhoan) return false;
            return nd.LaAdminCung() || maQuyenDong > 1;
        }

        // Luật hiển thị nút Xóa:
        // - Không được xóa TongQTV (0) và không được tự xóa chính mình
        // - TongQTV (0) xóa được cả 1, 2, 3
        // - QTV (1) xóa được 2, 3 (và không tự xóa chính mình)
        protected bool CoTheXoa(object maTKObj, object maQuyenObj)
        {
            NguoiDung nd = Session["NguoiDung"] as NguoiDung;
            if (nd == null || !nd.CoQuyenQuanTri()) return false;

            int maTK = Convert.ToInt32(maTKObj);
            int maQuyenDong = Convert.ToInt32(maQuyenObj);

            if (maQuyenDong == 0 || maTK == nd.MaTaiKhoan) return false;
            return nd.LaAdminCung() || maQuyenDong > 1;
        }

        // Tạo tài khoản mới kèm quyền được chọn (Proc: sp_DangKy_TaiKhoan)
        protected void btn_TaoTaiKhoan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_TenDangNhap.Text) || string.IsNullOrWhiteSpace(txt_MatKhau.Text))
            {
                lb_ThongBao.Text = "Vui lòng nhập đủ tên đăng nhập và mật khẩu!";
                return;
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

        // Xử lý Đổi quyền và Xóa tài khoản (kiểm tra lại luật ở server)
        protected void dgv_TaiKhoan_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            NguoiDung nd = Session["NguoiDung"] as NguoiDung;
            if (nd == null || !nd.CoQuyenQuanTri()) return;

            int maTK = Convert.ToInt32(e.CommandArgument);

            // Luật 1: Đổi quyền (Proc: sp_CapQuyen_TaiKhoan)
            if (e.CommandName == "CapQTV" || e.CommandName == "CapNhaBao" || e.CommandName == "CapNguoiXem")
            {
                if (maTK == nd.MaTaiKhoan)
                {
                    lb_ThongBao.Text = "Bạn không thể tự thay đổi quyền của chính mình!";
                    return;
                }

                int maQuyen = e.CommandName == "CapQTV" ? 1 : (e.CommandName == "CapNhaBao" ? 2 : 3);
                daoTK.CapQuyen_TaiKhoan(maTK, maQuyen);
                lb_ThongBao.Text = "Đã cập nhật quyền thành công!";
                LoadTaiKhoan();
                return;
            }

            // Luật 2: Xóa tài khoản (Proc: sp_Xoa_TaiKhoan)
            if (e.CommandName == "XoaTaiKhoan")
            {
                if (maTK == nd.MaTaiKhoan)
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
}
