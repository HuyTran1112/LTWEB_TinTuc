using BTL_WebTinTuc;
using DataAccess;
using System;
using System.Data;

// Lớp xử lý TaiKhoan, NhomQuyen, PhanQuyen (bảng TaiKhoan đã bỏ MatKhauHash/Muoi/VaiTro/HoatDong)
public class DAO_TAIKHOAN : BasePage
{
    // Kiểm tra đăng nhập -> trả về đúng đối tượng QTV / NhaBao / NguoiXem (hoặc null nếu sai)
    // Proc: sp_DangNhap @TenDangNhap, @MatKhau
    public NguoiDung DangNhap(string tenDangNhap, string matKhau)
    {
        try
        {
            DataSet ds = SqlDataAccess.ExecuteDataset(Connection, "sp_DangNhap", tenDangNhap, matKhau);

            // Không có dòng nào trả về nghĩa là sai tài khoản hoặc mật khẩu
            if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                return null;

            DataRow row = ds.Tables[0].Rows[0];

            // Khởi tạo đúng lớp con theo quyền lấy được từ bảng PhanQuyen
            int maQuyen = Convert.ToInt32(row["MaQuyen"]);

            NguoiDung nd;
            if (maQuyen == 0)
                nd = new TongQTV();   // Tài khoản admin cứng
            else if (maQuyen == 1)
                nd = new QTV();
            else if (maQuyen == 2)
                nd = new NhaBao();
            else
                nd = new NguoiXem();


            // Gán thông tin tài khoản vào đối tượng
            nd.MaTaiKhoan = Convert.ToInt32(row["MaTaiKhoan"]);
            nd.TenDangNhap = row["TenDangNhap"].ToString();
            nd.HoTen = row["HoTen"].ToString();
            nd.Email = row["Email"] == DBNull.Value ? "" : row["Email"].ToString();
            nd.NgayTao = Convert.ToDateTime(row["NgayTao"]);
            return nd;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // Đăng ký / tạo tài khoản mới và gán quyền (tự đăng ký truyền maQuyen = 3: NguoiXem)
    // Trả về: -1 nếu trùng tên đăng nhập, >0 là mã tài khoản mới tạo
    // Proc: sp_DangKy_TaiKhoan @TenDangNhap, @MatKhau, @HoTen, @Email, @MaQuyen
    public int DangKy_TaiKhoan(string tenDangNhap, string matKhau, string hoTen, string email, int maQuyen)
    {
        try
        {
            DataSet ds = SqlDataAccess.ExecuteDataset(Connection, "sp_DangKy_TaiKhoan",
                tenDangNhap, matKhau, hoTen, email, maQuyen);
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                return Convert.ToInt32(ds.Tables[0].Rows[0]["KetQua"]);
            return -1;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // Lấy danh sách toàn bộ tài khoản kèm quyền hiện tại (dùng cho QTV)
    // Proc: sp_DS_TaiKhoan
    public DataSet DS_TaiKhoan()
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_DS_TaiKhoan", null);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // Lấy danh sách 3 nhóm quyền (QTV, NhaBao, NguoiXem) đổ vào DropDownList
    // Proc: sp_DS_NhomQuyen
    public DataSet DS_NhomQuyen()
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_DS_NhomQuyen", null);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // Cấp hoặc đổi quyền cho một tài khoản (chỉ QTV gọi)
    // Proc: sp_CapQuyen_TaiKhoan @MaTaiKhoan, @MaQuyen
    public void CapQuyen_TaiKhoan(int maTaiKhoan, int maQuyen)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_CapQuyen_TaiKhoan", maTaiKhoan, maQuyen);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // Xóa tài khoản theo mã
    // Proc: sp_Xoa_TaiKhoan @MaTaiKhoan
    public void Xoa_TaiKhoan(int maTaiKhoan)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_Xoa_TaiKhoan", maTaiKhoan);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}
