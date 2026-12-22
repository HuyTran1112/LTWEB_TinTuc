using System;

namespace BTL_WebTinTuc
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                HienThiTrangThaiDangNhap();
        }

        // Đọc đối tượng NguoiDung từ Session để bật/tắt menu theo vai trò
        // Đọc đối tượng NguoiDung từ Session để hiển thị lời chào theo màu vai trò (không in chữ vai trò)
        private void HienThiTrangThaiDangNhap()
        {
            NguoiDung nd = Session["NguoiDung"] as NguoiDung;
            if (nd != null)
            {
                // Chọn màu tên theo vai trò: QTV -> đỏ, NhaBao -> xanh, NguoiXem -> chữ thường
                string mauTen = "";
                if (nd.CoQuyenQuanTri())
                    mauTen = "color: #d93025;"; // Đỏ cho QTV
                else if (nd.CoQuyenVietBai())
                    mauTen = "color: #0055a5;"; // Xanh cho NhaBao

                string tenHtml = "<b style='" + mauTen + "'>" + Server.HtmlEncode(nd.HoTen) + "</b>";
                lb_Chao.Text = "Xin chào, " + tenHtml;

                hl_DangNhap.Visible = false;
                hl_DangKy.Visible = false;
                lbn_DangXuat.Visible = true;
                hl_QuanTri.Visible = nd.CoQuyenVietBai(); // Chỉ QTV và NhaBao thấy link quản trị
            }
        }


        // Xử lý Đăng xuất ngay trên Master Page (không cần tạo DangXuat.aspx riêng)
        protected void lbn_DangXuat_Click(object sender, EventArgs e)
        {
            Session.Abandon(); // Hủy toàn bộ phiên đăng nhập
            Response.Redirect("~/TrangChu.aspx");
        }
    }
}
