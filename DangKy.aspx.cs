using System;

namespace BTL_WebTinTuc // <-- Thêm dòng này cho khớp với DangKy.aspx.designer.cs
{
    public partial class DangKy : System.Web.UI.Page
    {
        private DAO_TAIKHOAN daoTK = new DAO_TAIKHOAN();

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        // Xử lý đăng ký tài khoản mới
        protected void btn_DangKy_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int kq = daoTK.DangKy_TaiKhoan(
                txt_TenDangNhap.Text.Trim(),
                txt_MatKhau.Text.Trim(),
                txt_HoTen.Text.Trim(),
                txt_Email.Text.Trim(),
                3
            );

            if (kq == -1)
                lb_ThongBao.Text = "Tên đăng nhập đã tồn tại, vui lòng chọn tên khác!";
            else
            {
                lb_ThongBao.Text = "Đăng ký thành công! Bạn có thể đăng nhập ngay.";
                txt_TenDangNhap.Text = "";
                txt_HoTen.Text = "";
                txt_Email.Text = "";
            }
        }
    }
}
