using System;
using System.Data;

public class DAO_TAI_KHOAN
{
    /// <summary>Thêm tài khoản. Trả về mã mới (>0), -1 trùng tên đăng nhập, -2 trùng email.</summary>
    public int Them(TaiKhoan tk, string matKhau)
    {
        string muoi = TienIch.TaoMuoi();
        string hash = TienIch.BamMatKhau(matKhau, muoi);
        return DataProvider.LaySoNguyen(DataProvider.LayGiaTri("sp_TaiKhoan_Them",
            DataProvider.ThamSo("@tenDangNhap", tk.TenDangNhap),
            DataProvider.ThamSo("@matKhauHash", hash),
            DataProvider.ThamSo("@muoi", muoi),
            DataProvider.ThamSo("@hoTen", tk.HoTen),
            DataProvider.ThamSo("@email", tk.Email),
            DataProvider.ThamSo("@vaiTro", tk.VaiTro)));
    }

    /// <summary>Kiểm tra đăng nhập. Thành công trả về đối tượng QTV/NhaBao/NguoiXem; thất bại trả về null kèm lý do.</summary>
    public TaiKhoan DangNhap(string tenDangNhap, string matKhau, out string loi)
    {
        loi = "Sai tên đăng nhập hoặc mật khẩu.";
        DataTable dt = DataProvider.LayBang("sp_TaiKhoan_LayTheoTenDangNhap", DataProvider.ThamSo("@tenDangNhap", tenDangNhap));
        if (dt.Rows.Count == 0) return null;

        DataRow r = dt.Rows[0];
        string hashDung = Convert.ToString(r["MatKhauHash"]);
        string hashNhap = TienIch.BamMatKhau(matKhau, Convert.ToString(r["Muoi"]));
        if (!string.Equals(hashDung, hashNhap, StringComparison.OrdinalIgnoreCase)) return null;

        TaiKhoan tk = TaiKhoan.TuDataRow(r);
        if (!tk.HoatDong)
        {
            loi = "Tài khoản đã bị khóa. Vui lòng liên hệ quản trị viên.";
            return null;
        }
        loi = "";
        return tk;
    }

    public TaiKhoan LayTheoMa(int maTK)
    {
        DataTable dt = DataProvider.LayBang("sp_TaiKhoan_LayTheoMa", DataProvider.ThamSo("@maTK", maTK));
        return dt.Rows.Count == 0 ? null : TaiKhoan.TuDataRow(dt.Rows[0]);
    }

    public DataTable LayDanhSach(string vaiTro, string tuKhoa)
    {
        return DataProvider.LayBang("sp_TaiKhoan_LayDanhSach",
            DataProvider.ThamSo("@vaiTro", vaiTro),
            DataProvider.ThamSo("@tuKhoa", tuKhoa));
    }

    public bool DoiVaiTro(int maTK, string vaiTro)
    {
        return DataProvider.LaySoNguyen(DataProvider.LayGiaTri("sp_TaiKhoan_DoiVaiTro",
            DataProvider.ThamSo("@maTK", maTK), DataProvider.ThamSo("@vaiTro", vaiTro))) > 0;
    }

    public bool DoiTrangThai(int maTK, bool hoatDong)
    {
        return DataProvider.LaySoNguyen(DataProvider.LayGiaTri("sp_TaiKhoan_DoiTrangThai",
            DataProvider.ThamSo("@maTK", maTK), DataProvider.ThamSo("@hoatDong", hoatDong))) > 0;
    }
}
