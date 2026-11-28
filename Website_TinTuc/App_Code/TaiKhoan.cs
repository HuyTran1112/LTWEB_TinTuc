using System;
using System.Data;

/// <summary>
/// Lớp cha trừu tượng của người dùng. Ba lớp con: QTV, NhaBao, NguoiXem.
/// Mỗi lớp con ghi đè các quyền (đa hình) nên code giao diện chỉ cần hỏi "CoTheXxx".
/// </summary>
[Serializable]
public abstract class TaiKhoan
{
    public const string VT_QTV = "QTV";
    public const string VT_NHABAO = "NhaBao";
    public const string VT_NGUOIXEM = "NguoiXem";

    public int MaTK { get; set; }
    public string TenDangNhap { get; set; }
    public string HoTen { get; set; }
    public string Email { get; set; }
    public bool HoatDong { get; set; }
    public DateTime NgayTao { get; set; }

    public abstract string VaiTro { get; }
    public abstract string TenVaiTro { get; }

    public virtual bool LaQuanTri { get { return false; } }
    public virtual bool CoTheVietBai { get { return false; } }
    public virtual bool CoTheDuyetBai { get { return false; } }
    public virtual bool CoTheBinhLuan { get { return true; } }
    public virtual bool CoTheXoaBinhLuan { get { return false; } }
    public virtual bool CoTheSuaBai(BaiViet bv) { return false; }
    public virtual bool CoTheXoaBai(BaiViet bv) { return false; }

    public static TaiKhoan TaoTheoVaiTro(string vaiTro)
    {
        switch ((vaiTro ?? "").Trim())
        {
            case VT_QTV: return new QTV();
            case VT_NHABAO: return new NhaBao();
            default: return new NguoiXem();
        }
    }

    public static string TenVaiTroTu(string vaiTro)
    {
        return TaoTheoVaiTro(vaiTro).TenVaiTro;
    }

    public static TaiKhoan TuDataRow(DataRow r)
    {
        TaiKhoan tk = TaoTheoVaiTro(DataProvider.Lay<string>(r, "VaiTro", ""));
        tk.MaTK = DataProvider.Lay<int>(r, "MaTK", 0);
        tk.TenDangNhap = DataProvider.Lay<string>(r, "TenDangNhap", "");
        tk.HoTen = DataProvider.Lay<string>(r, "HoTen", "");
        tk.Email = DataProvider.Lay<string>(r, "Email", "");
        tk.HoatDong = DataProvider.Lay<bool>(r, "HoatDong", true);
        tk.NgayTao = DataProvider.Lay<DateTime>(r, "NgayTao", DateTime.Now);
        return tk;
    }
}
