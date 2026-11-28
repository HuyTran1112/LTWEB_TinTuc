using System;
using System.Data;

public class DAO_BAI_VIET
{
    public int Them(BaiViet bv)
    {
        return DataProvider.LaySoNguyen(DataProvider.LayGiaTri("sp_BaiViet_Them",
            DataProvider.ThamSo("@tieuDe", bv.TieuDe),
            DataProvider.ThamSo("@tomTat", bv.TomTat),
            DataProvider.ThamSo("@noiDung", bv.NoiDung),
            DataProvider.ThamSo("@anhDaiDien", bv.AnhDaiDien),
            DataProvider.ThamSo("@maCM", bv.MaCM),
            DataProvider.ThamSo("@maTacGia", bv.MaTacGia),
            DataProvider.ThamSo("@trangThai", bv.TrangThai),
            DataProvider.ThamSo("@noiBat", bv.NoiBat)));
    }

    /// <summary>AnhDaiDien = null nghĩa là giữ nguyên ảnh cũ.</summary>
    public bool Sua(BaiViet bv)
    {
        return DataProvider.LaySoNguyen(DataProvider.LayGiaTri("sp_BaiViet_Sua",
            DataProvider.ThamSo("@maBV", bv.MaBV),
            DataProvider.ThamSo("@tieuDe", bv.TieuDe),
            DataProvider.ThamSo("@tomTat", bv.TomTat),
            DataProvider.ThamSo("@noiDung", bv.NoiDung),
            DataProvider.ThamSo("@anhDaiDien", bv.AnhDaiDien),
            DataProvider.ThamSo("@maCM", bv.MaCM),
            DataProvider.ThamSo("@trangThai", bv.TrangThai),
            DataProvider.ThamSo("@noiBat", bv.NoiBat))) > 0;
    }

    public bool Xoa(int maBV)
    {
        return DataProvider.LaySoNguyen(DataProvider.LayGiaTri("sp_BaiViet_Xoa", DataProvider.ThamSo("@maBV", maBV))) > 0;
    }

    public BaiViet LayTheoMa(int maBV)
    {
        DataTable dt = DataProvider.LayBang("sp_BaiViet_LayTheoMa", DataProvider.ThamSo("@maBV", maBV));
        return dt.Rows.Count == 0 ? null : BaiViet.TuDataRow(dt.Rows[0]);
    }

    public DataTable TimCongKhai(int? maCM, string tuKhoa, int batDau, int soDong)
    {
        return DataProvider.LayBang("sp_BaiViet_TimCongKhai",
            DataProvider.ThamSo("@maCM", maCM),
            DataProvider.ThamSo("@tuKhoa", tuKhoa),
            DataProvider.ThamSo("@batDau", batDau),
            DataProvider.ThamSo("@soDong", soDong));
    }

    public int DemCongKhai(int? maCM, string tuKhoa)
    {
        return DataProvider.LaySoNguyen(DataProvider.LayGiaTri("sp_BaiViet_DemCongKhai",
            DataProvider.ThamSo("@maCM", maCM),
            DataProvider.ThamSo("@tuKhoa", tuKhoa)));
    }

    public DataTable NoiBat(int top)
    {
        return DataProvider.LayBang("sp_BaiViet_NoiBat", DataProvider.ThamSo("@top", top));
    }

    public DataTable XemNhieu(int top)
    {
        return DataProvider.LayBang("sp_BaiViet_XemNhieu", DataProvider.ThamSo("@top", top));
    }

    public DataTable LienQuan(int maBV, int top)
    {
        return DataProvider.LayBang("sp_BaiViet_LienQuan",
            DataProvider.ThamSo("@maBV", maBV), DataProvider.ThamSo("@top", top));
    }

    public DataTable QuanLy(int? maTacGia, int? trangThai, string tuKhoa)
    {
        return DataProvider.LayBang("sp_BaiViet_QuanLy",
            DataProvider.ThamSo("@maTacGia", maTacGia),
            DataProvider.ThamSo("@trangThai", trangThai),
            DataProvider.ThamSo("@tuKhoa", tuKhoa));
    }

    public bool DoiTrangThai(int maBV, int trangThai, int maNguoiDuyet, string lyDo)
    {
        return DataProvider.LaySoNguyen(DataProvider.LayGiaTri("sp_BaiViet_DoiTrangThai",
            DataProvider.ThamSo("@maBV", maBV),
            DataProvider.ThamSo("@trangThai", trangThai),
            DataProvider.ThamSo("@maNguoiDuyet", maNguoiDuyet),
            DataProvider.ThamSo("@lyDo", lyDo))) > 0;
    }

    public void TangLuotXem(int maBV)
    {
        DataProvider.ThucThi("sp_BaiViet_TangLuotXem", DataProvider.ThamSo("@maBV", maBV));
    }
}
