public class QTV : NguoiDung
{
    public override int MaQuyen { get { return 1; } } 
    //Chỉ có get vì mã quyền cố định, không cho sửa bừa.
    public override string TenQuyen { get { return "QTV"; } }   
    //Trả về tên quyền để hiển thị lên giao diện (ví dụ: Xin chào, addmin (QTV)).
    public override string TrangMacDinh() { return "~/Admin/QuanLyBaiViet.aspx"; }
    //Trả về đường dẫn trang sẽ tự động chuyển vào ngay sau khi đăng nhập thành công (~/ là thư mục gốc của web).
    public override bool CoQuyenQuanTri() { return true; }
    //Trả về true/false: có được vào trang quản lý Chuyên mục và Tài khoản / Phân quyền không.
    public override bool CoQuyenVietBai() { return true; }
    //Trả về true/false: có được vào trang Quản lý / Thêm / Sửa bài viết không.
}

// Lớp Admin cứng (MaQuyen = 0) - toàn quyền quản lý tất cả tài khoản
public class TongQTV : NguoiDung
{
    public override int MaQuyen { get { return 0; } }
    public override string TenQuyen { get { return "TongQTV"; } }
    public override string TrangMacDinh() { return "~/Admin/QuanLyBaiViet.aspx"; }
    public override bool CoQuyenQuanTri() { return true; }
    public override bool CoQuyenVietBai() { return true; }
    public override bool LaAdminCung() { return true; }
}
