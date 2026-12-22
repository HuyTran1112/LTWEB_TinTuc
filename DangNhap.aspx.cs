using System;
using System.Web.UI;

namespace BTL_WebTinTuc
{
    public partial class DangNhap : System.Web.UI.Page
    {
        // Khởi tạo đối tượng DAO để gọi proc đăng nhập
        private DAO_TAIKHOAN daoTK = new DAO_TAIKHOAN();

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        // Xử lý khi người dùng bấm nút Đăng nhập
        // Gọi DAO_TAIKHOAN.DangNhap -> SQL proc: sp_DangNhap @TenDangNhap, @MatKhau
        protected void btn_DangNhap_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return; // Kiểm tra lại Validation phía server

            string tenDN = txt_TenDangNhap.Text.Trim();
            string matKhau = txt_MatKhau.Text.Trim();

            // Trả về đối tượng QTV / NhaBao / NguoiXem (hoặc null nếu sai)
            NguoiDung nd = daoTK.DangNhap(tenDN, matKhau);
            if (nd == null)
            {
                lb_ThongBao.Text = "Sai tên đăng nhập hoặc mật khẩu!";
                return;
            }

            // Lưu toàn bộ đối tượng người dùng vào Session để dùng xuyên suốt web
            Session["NguoiDung"] = nd;

            // Đa hình: mỗi lớp tự trả về trang mặc định riêng (QTV/NhaBao -> Admin, NguoiXem -> TrangChu)
            Response.Redirect(nd.TrangMacDinh());
        }
    }

}