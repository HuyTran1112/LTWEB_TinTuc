using System;

public abstract class NguoiDung
{
    public int MaTaiKhoan { get; set; }
    public string TenDangNhap { get; set; }
    public string HoTen { get; set; }
    public string Email { get; set; }
    public DateTime NgayTao { get; set; }

    public abstract int MaQuyen { get; }
    public abstract string TenQuyen { get; }
    public abstract string TrangMacDinh();
    public abstract bool CoQuyenQuanTri();
    public abstract bool CoQuyenVietBai();
    // Mặc định các vai trò thường không phải admin cứng
    public virtual bool LaAdminCung() { return false; }

}
