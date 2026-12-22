using BTL_WebTinTuc;
using DataAccess; // Gọi thư viện SqlDataAccess.dll trong thư mục Bin
using System;
using System.Data;

// Lớp xử lý dữ liệu bảng ChuyenMuc (đã bỏ cột HienThi)
public class DAO_CHUYENMUC : BasePage
{
    // Lấy toàn bộ danh sách chuyên mục
    // Proc: sp_DS_ChuyenMuc (không tham số -> truyền null)
    public DataSet DS_ChuyenMuc()
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_DS_ChuyenMuc", null);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // Lấy thông tin chi tiết 1 chuyên mục theo mã
    // Proc: sp_Chitiet_ChuyenMuc @MaChuyenMuc
    public DataSet Chitiet_ChuyenMuc(int maChuyenMuc)
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_Chitiet_ChuyenMuc", maChuyenMuc);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // Thêm chuyên mục mới từ đối tượng ChuyenMuc
    // Proc: sp_Them_ChuyenMuc @TenChuyenMuc, @MoTa
    public void Them_ChuyenMuc(ChuyenMuc cm)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_Them_ChuyenMuc", cm.TenChuyenMuc, cm.MoTa);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // Sửa thông tin chuyên mục
    // Proc: sp_Sua_ChuyenMuc @MaChuyenMuc, @TenChuyenMuc, @MoTa
    public void Sua_ChuyenMuc(ChuyenMuc cm)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_Sua_ChuyenMuc", cm.MaChuyenMuc, cm.TenChuyenMuc, cm.MoTa);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // Xóa chuyên mục theo mã
    // Proc: sp_Xoa_ChuyenMuc @MaChuyenMuc
    public void Xoa_ChuyenMuc(int maChuyenMuc)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_Xoa_ChuyenMuc", maChuyenMuc);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}
