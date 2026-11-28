/// <summary>Quản trị viên: toàn quyền.</summary>
[System.Serializable]
public class QTV : TaiKhoan
{
    public override string VaiTro { get { return VT_QTV; } }
    public override string TenVaiTro { get { return "Quản trị viên"; } }

    public override bool LaQuanTri { get { return true; } }
    public override bool CoTheVietBai { get { return true; } }
    public override bool CoTheDuyetBai { get { return true; } }
    public override bool CoTheXoaBinhLuan { get { return true; } }
    public override bool CoTheSuaBai(BaiViet bv) { return true; }
    public override bool CoTheXoaBai(BaiViet bv) { return true; }
}
