using System;
using System.Data;

public class DAO_BINH_LUAN
{
    public int Them(BinhLuan bl)
    {
        return DataProvider.LaySoNguyen(DataProvider.LayGiaTri("sp_BinhLuan_Them",
            DataProvider.ThamSo("@maBV", bl.MaBV),
            DataProvider.ThamSo("@maTK", bl.MaTK),
            DataProvider.ThamSo("@noiDung", bl.NoiDung)));
    }

    public DataTable LayTheoBaiViet(int maBV)
    {
        return DataProvider.LayBang("sp_BinhLuan_LayTheoBaiViet", DataProvider.ThamSo("@maBV", maBV));
    }

    public bool Xoa(int maBL)
    {
        return DataProvider.LaySoNguyen(DataProvider.LayGiaTri("sp_BinhLuan_Xoa", DataProvider.ThamSo("@maBL", maBL))) > 0;
    }
}
