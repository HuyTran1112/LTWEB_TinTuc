/// <summary>Nhà báo: viết bài (chờ QTV duyệt), chỉ sửa/xóa bài của chính mình.</summary>
[System.Serializable]
public class NhaBao : TaiKhoan
{
    public override string VaiTro { get { return VT_NHABAO; } }
    public override string TenVaiTro { get { return "Nhà báo"; } }

    public override bool CoTheVietBai { get { return true; } }

    public override bool CoTheSuaBai(BaiViet bv)
    {
        return bv != null && bv.MaTacGia == MaTK;
    }

    /// <summary>Nhà báo chỉ được xóa bài của mình khi bài chưa được đăng.</summary>
    public override bool CoTheXoaBai(BaiViet bv)
    {
        return bv != null && bv.MaTacGia == MaTK && !bv.DaDang;
    }
}
