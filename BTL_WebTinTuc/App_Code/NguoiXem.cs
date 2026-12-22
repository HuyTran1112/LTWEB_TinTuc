public class NguoiXem : NguoiDung
{
    public override int MaQuyen { get { return 3; } }
    public override string TenQuyen { get { return "NguoiXem"; } }
    public override string TrangMacDinh() { return "~/TrangChu.aspx"; }
    public override bool CoQuyenQuanTri() { return false; }
    public override bool CoQuyenVietBai() { return false; }
}
