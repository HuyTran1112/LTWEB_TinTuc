using System;

public partial class Dang_ky : BasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack && PhienLamViec.DaDangNhap)
            Response.Redirect("~/Trangchu.aspx");
    }

    protected void btnDangKy_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;

        // Tài khoản tự đăng ký luôn là Người xem. Nhà báo / QTV do QTV tạo hoặc nâng quyền.
        NguoiXem nx = new NguoiXem();
        nx.TenDangNhap = txtTenDangNhap.Text.Trim();
        nx.HoTen = txtHoTen.Text.Trim();
        nx.Email = txtEmail.Text.Trim();

        int kq = new DAO_TAI_KHOAN().Them(nx, txtMatKhau.Text);
        if (kq == -1)
            HienThongBao(lblThongBao, "Tên đăng nhập đã tồn tại.", false);
        else if (kq == -2)
            HienThongBao(lblThongBao, "Email này đã được sử dụng.", false);
        else if (kq > 0)
            Response.Redirect("~/Dang_nhap.aspx?dk=1");
        else
            HienThongBao(lblThongBao, "Đăng ký thất bại, vui lòng thử lại.", false);
    }
}
