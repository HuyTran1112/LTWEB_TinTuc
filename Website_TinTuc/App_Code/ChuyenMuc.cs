using System.Data;

public class ChuyenMuc
{
    public int MaCM { get; set; }
    public string TenCM { get; set; }
    public string MoTa { get; set; }
    public int ThuTu { get; set; }
    public bool HienThi { get; set; }

    public ChuyenMuc()
    {
        HienThi = true;
    }

    public static ChuyenMuc TuDataRow(DataRow r)
    {
        ChuyenMuc cm = new ChuyenMuc();
        cm.MaCM = DataProvider.Lay<int>(r, "MaCM", 0);
        cm.TenCM = DataProvider.Lay<string>(r, "TenCM", "");
        cm.MoTa = DataProvider.Lay<string>(r, "MoTa", "");
        cm.ThuTu = DataProvider.Lay<int>(r, "ThuTu", 0);
        cm.HienThi = DataProvider.Lay<bool>(r, "HienThi", true);
        return cm;
    }
}
