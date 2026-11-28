/// <summary>Người xem: đọc tin và bình luận.</summary>
[System.Serializable]
public class NguoiXem : TaiKhoan
{
    public override string VaiTro { get { return VT_NGUOIXEM; } }
    public override string TenVaiTro { get { return "Người xem"; } }
}
