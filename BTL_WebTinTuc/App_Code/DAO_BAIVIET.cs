using BTL_WebTinTuc;
using DataAccess;
using System;
using System.Data;

// Lớp xử lý dữ liệu bảng BaiViet (dùng NgayDang; đã bỏ TrangThai, LyDoTuChoi, NoiBat, LuotXem, NgayTao, MaNguoiDuyet)
public class DAO_BAIVIET : BasePage
{
    // Lấy tất cả bài viết, sắp xếp bài mới nhất lên đầu
    // Proc: sp_DS_BaiViet
    public DataSet DS_BaiViet()
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_DS_BaiViet", null);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // Lọc danh sách bài viết theo chuyên mục
    // Proc: sp_DS_BaiViet_TheoChuyenMuc @MaChuyenMuc
    public DataSet DS_BaiViet_TheoChuyenMuc(int maChuyenMuc)
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_DS_BaiViet_TheoChuyenMuc", maChuyenMuc);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // Lấy danh sách bài viết của riêng 1 tác giả (dùng cho NhaBao)
    // Proc: sp_DS_BaiViet_TheoTacGia @MaTacGia
    public DataSet DS_BaiViet_TheoTacGia(int maTacGia)
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_DS_BaiViet_TheoTacGia", maTacGia);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // Lấy chi tiết 1 bài viết theo mã (dùng cho ChiTietTin.aspx và SuaBaiViet.aspx)
    // Proc: sp_Chitiet_BaiViet @MaBaiViet
    public DataSet Chitiet_BaiViet(int maBaiViet)
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_Chitiet_BaiViet", maBaiViet);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // Tìm kiếm bài viết theo từ khóa trong Tiêu đề hoặc Tóm tắt
    // Proc: sp_TimKiem_BaiViet @TuKhoa
    public DataSet TimKiem_BaiViet(string tuKhoa)
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_TimKiem_BaiViet", tuKhoa);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // Thêm bài viết mới (NgayDang tự lấy GETDATE() trong SQL) và trả về MaBaiViet vừa tạo
    // Proc: sp_Them_BaiViet @TieuDe, @TomTat, @NoiDung, @AnhDaiDien, @MaChuyenMuc, @MaTacGia
    public int Them_BaiViet(BaiViet bv)
    {
        try
        {
            DataSet ds = SqlDataAccess.ExecuteDataset(Connection, "sp_Them_BaiViet",
                bv.TieuDe, bv.TomTat, bv.NoiDung, bv.AnhDaiDien, bv.MaChuyenMuc, bv.MaTacGia);
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                return Convert.ToInt32(ds.Tables[0].Rows[0]["MaBaiVietMoi"]);
            return 0;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // Cập nhật đường dẫn ảnh đại diện cho bài viết theo mã
    // Proc: sp_CapNhat_AnhBaiViet @MaBaiViet, @AnhDaiDien
    public void CapNhat_AnhBaiViet(int maBaiViet, string anhDaiDien)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_CapNhat_AnhBaiViet", maBaiViet, anhDaiDien);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }


    // Cập nhật bài viết đã có
    // Proc: sp_Sua_BaiViet @MaBaiViet, @TieuDe, @TomTat, @NoiDung, @AnhDaiDien, @MaChuyenMuc
    public void Sua_BaiViet(BaiViet bv)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_Sua_BaiViet",
                bv.MaBaiViet, bv.TieuDe, bv.TomTat, bv.NoiDung, bv.AnhDaiDien, bv.MaChuyenMuc);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // Xóa bài viết theo mã
    // Proc: sp_Xoa_BaiViet @MaBaiViet
    public void Xoa_BaiViet(int maBaiViet)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_Xoa_BaiViet", maBaiViet);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}
