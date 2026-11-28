using System;
using System.Web.UI.WebControls;

public partial class QuanLi_TaiKhoan : BasePage
{
    private DAO_TAI_KHOAN dao = new DAO_TAI_KHOAN();

    protected void Page_Load(object sender, EventArgs e)
    {
        YeuCauVaiTro(TaiKhoan.VT_QTV);
        if (!IsPostBack) BindGrid();
    }

    private void BindGrid()
    {
        string vaiTro = ddlVaiTro.SelectedValue == "" ? null : ddlVaiTro.SelectedValue;
        string tuKhoa = txtTuKhoa.Text.Trim();
        if (tuKhoa.Length == 0) tuKhoa = null;
        gvTaiKhoan.DataSource = dao.LayDanhSach(vaiTro, tuKhoa);
        gvTaiKhoan.DataBind();
    }

    protected void btnTao_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;

        TaiKhoan tk = TaiKhoan.TaoTheoVaiTro(ddlVaiTroMoi.SelectedValue);
        tk.TenDangNhap = txtTenDangNhap.Text.Trim();
        tk.HoTen = txtHoTen.Text.Trim();
        tk.Email = txtEmail.Text.Trim();

        int kq = dao.Them(tk, txtMatKhau.Text);
        if (kq == -1) HienThongBao(lblThongBao, "Tên đăng nhập đã tồn tại.", false);
        else if (kq == -2) HienThongBao(lblThongBao, "Email này đã được sử dụng.", false);
        else if (kq > 0)
        {
            HienThongBao(lblThongBao, "Đã tạo tài khoản " + tk.TenDangNhap + " (" + tk.TenVaiTro + ").", true);
            txtTenDangNhap.Text = txtHoTen.Text = txtEmail.Text = "";
            BindGrid();
        }
        else HienThongBao(lblThongBao, "Không tạo được tài khoản.", false);
    }

    protected void btnLoc_Click(object sender, EventArgs e)
    {
        gvTaiKhoan.PageIndex = 0;
        BindGrid();
    }

    protected void gvTaiKhoan_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvTaiKhoan.PageIndex = e.NewPageIndex;
        BindGrid();
    }

    protected void gvTaiKhoan_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string lenh = e.CommandName;
        if (lenh != "Khoa" && lenh != "Mo" && !lenh.StartsWith("VT_")) return;

        int maTK;
        if (!int.TryParse(Convert.ToString(e.CommandArgument), out maTK)) return;

        // Không cho QTV tự khóa hoặc tự hạ quyền chính mình (tránh mất quyền quản trị)
        if (maTK == NguoiDung.MaTK && lenh != "Mo" && lenh != "VT_QTV")
        {
            HienThongBao(lblThongBao, "Bạn không thể khóa hoặc đổi vai trò của chính mình.", false);
            return;
        }

        if (lenh == "Khoa") dao.DoiTrangThai(maTK, false);
        else if (lenh == "Mo") dao.DoiTrangThai(maTK, true);
        else dao.DoiVaiTro(maTK, lenh.Substring(3)); // VT_QTV -> "QTV", VT_NhaBao -> "NhaBao"...

        HienThongBao(lblThongBao, "Đã cập nhật tài khoản #" + maTK + ".", true);
        BindGrid();
    }
}
