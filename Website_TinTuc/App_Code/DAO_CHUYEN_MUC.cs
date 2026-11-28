using System;
using System.Data;

public class DAO_CHUYEN_MUC
{
    public DataTable LayDanhSach(bool chiHienThi)
    {
        return DataProvider.LayBang("sp_ChuyenMuc_LayTatCa", DataProvider.ThamSo("@chiHienThi", chiHienThi));
    }

    public ChuyenMuc LayTheoMa(int maCM)
    {
        DataTable dt = DataProvider.LayBang("sp_ChuyenMuc_LayTheoMa", DataProvider.ThamSo("@maCM", maCM));
        return dt.Rows.Count == 0 ? null : ChuyenMuc.TuDataRow(dt.Rows[0]);
    }

    /// <summary>Trả về mã mới (>0) hoặc -1 nếu trùng tên.</summary>
    public int Them(ChuyenMuc cm)
    {
        return DataProvider.LaySoNguyen(DataProvider.LayGiaTri("sp_ChuyenMuc_Them",
            DataProvider.ThamSo("@tenCM", cm.TenCM),
            DataProvider.ThamSo("@moTa", cm.MoTa),
            DataProvider.ThamSo("@thuTu", cm.ThuTu),
            DataProvider.ThamSo("@hienThi", cm.HienThi)));
    }

    /// <summary>1 thành công, 0 không tìm thấy, -1 trùng tên.</summary>
    public int Sua(ChuyenMuc cm)
    {
        return DataProvider.LaySoNguyen(DataProvider.LayGiaTri("sp_ChuyenMuc_Sua",
            DataProvider.ThamSo("@maCM", cm.MaCM),
            DataProvider.ThamSo("@tenCM", cm.TenCM),
            DataProvider.ThamSo("@moTa", cm.MoTa),
            DataProvider.ThamSo("@thuTu", cm.ThuTu),
            DataProvider.ThamSo("@hienThi", cm.HienThi)));
    }

    /// <summary>1 thành công, 0 không tìm thấy, -1 còn bài viết thuộc chuyên mục.</summary>
    public int Xoa(int maCM)
    {
        return DataProvider.LaySoNguyen(DataProvider.LayGiaTri("sp_ChuyenMuc_Xoa", DataProvider.ThamSo("@maCM", maCM)));
    }
}
