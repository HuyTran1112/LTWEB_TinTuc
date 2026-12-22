public class NhaBao : NguoiDung
{
    public override int MaQuyen { get { return 2; } }
    public override string TenQuyen { get { return "NhaBao"; } }
    public override string TrangMacDinh() { return "~/Admin/QuanLyBaiViet.aspx"; }
    public override bool CoQuyenQuanTri() { return false; }
    public override bool CoQuyenVietBai() { return true; }
}
