using System;
using System.Data;

public class BaiViet
{
    public const int CHO_DUYET = 0;
    public const int DA_DANG = 1;
    public const int TU_CHOI = 2;

    public int MaBV { get; set; }
    public string TieuDe { get; set; }
    public string TomTat { get; set; }
    public string NoiDung { get; set; }
    public string AnhDaiDien { get; set; }
    public int MaCM { get; set; }
    public string TenCM { get; set; }
    public int MaTacGia { get; set; }
    public string TenTacGia { get; set; }
    public int TrangThai { get; set; }
    public string LyDoTuChoi { get; set; }
    public bool NoiBat { get; set; }
    public int LuotXem { get; set; }
    public DateTime NgayTao { get; set; }
    public DateTime? NgayDang { get; set; }

    public bool DaDang { get { return TrangThai == DA_DANG; } }

    public static string TenTrangThai(int trangThai)
    {
        switch (trangThai)
        {
            case CHO_DUYET: return "Chờ duyệt";
            case DA_DANG: return "Đã đăng";
            case TU_CHOI: return "Bị từ chối";
            default: return "Không xác định";
        }
    }

    public static BaiViet TuDataRow(DataRow r)
    {
        BaiViet bv = new BaiViet();
        bv.MaBV = DataProvider.Lay<int>(r, "MaBV", 0);
        bv.TieuDe = DataProvider.Lay<string>(r, "TieuDe", "");
        bv.TomTat = DataProvider.Lay<string>(r, "TomTat", "");
        bv.NoiDung = DataProvider.Lay<string>(r, "NoiDung", "");
        bv.AnhDaiDien = DataProvider.Lay<string>(r, "AnhDaiDien", "");
        bv.MaCM = DataProvider.Lay<int>(r, "MaCM", 0);
        bv.TenCM = DataProvider.Lay<string>(r, "TenCM", "");
        bv.MaTacGia = DataProvider.Lay<int>(r, "MaTacGia", 0);
        bv.TenTacGia = DataProvider.Lay<string>(r, "TenTacGia", "");
        bv.TrangThai = DataProvider.Lay<int>(r, "TrangThai", 0);
        bv.LyDoTuChoi = DataProvider.Lay<string>(r, "LyDoTuChoi", "");
        bv.NoiBat = DataProvider.Lay<bool>(r, "NoiBat", false);
        bv.LuotXem = DataProvider.Lay<int>(r, "LuotXem", 0);
        bv.NgayTao = DataProvider.Lay<DateTime>(r, "NgayTao", DateTime.Now);
        bv.NgayDang = (r.Table.Columns.Contains("NgayDang") && !r.IsNull("NgayDang"))
            ? (DateTime?)Convert.ToDateTime(r["NgayDang"]) : null;
        return bv;
    }
}
