# Website Tin Tức – CNTT2B

Bài thực hành môn **Lập trình Web (ASP.NET Web Forms)**.
Website đăng và đọc tin tức, có phân quyền ba loại người dùng: **QTV**, **Nhà báo**, **Người xem**.

## 1. Công nghệ

| Thành phần | Sử dụng |
| :--- | :--- |
| Giao diện | ASP.NET Web Forms (`.aspx`, `.master`) |
| Xử lý | C# code-behind, viết theo hướng đối tượng |
| Cơ sở dữ liệu | SQL Server (SSMS), database `WEBTINTUC` |
| Truy cập dữ liệu | ADO.NET, chỉ gọi **Stored Procedure** |
| Soạn thảo nội dung | FreeTextBox (`bin/FreeTextBox.dll`) |
| Framework | .NET Framework 4.7.2 |

## 2. Cấu trúc thư mục

```
CNTT2B
├── Admin
│   ├── ftb.imagegallery.aspx      (file có sẵn của FreeTextBox, giữ nguyên)
│   ├── Quanli_BaiViet.aspx        Quản lý / duyệt / xóa bài viết
│   ├── Themmoi_BaiViet.aspx       Viết bài mới
│   ├── Sua_BaiViet.aspx           Sửa bài viết
│   ├── QuanLi_ChuyenMuc.aspx      Quản lý chuyên mục (QTV)
│   └── QuanLi_TaiKhoan.aspx       Quản lý tài khoản (QTV)
├── AnhCC                          Ảnh đại diện bài viết do người dùng tải lên
├── App_Code
│   ├── BasePage.cs                Lớp cha của mọi trang: phân quyền, thông báo
│   ├── DataProvider.cs            Gọi Stored Procedure dùng chung
│   ├── PhienLamViec.cs            Quản lý đăng nhập bằng Session
│   ├── TienIch.cs                 Mã hóa mật khẩu, xử lý ảnh tải lên
│   ├── TaiKhoan.cs                Lớp cha trừu tượng của người dùng
│   ├── QTV.cs / NhaBao.cs / NguoiXem.cs   Ba lớp người dùng
│   ├── BaiViet.cs / ChuyenMuc.cs / BinhLuan.cs   Các lớp đối tượng (model)
│   └── DAO_BAI_VIET.cs / DAO_CHUYEN_MUC.cs / DAO_TAI_KHOAN.cs / DAO_BINH_LUAN.cs
├── Database
│   ├── WEBTINTUC.sql              Script tạo CSDL, bảng, proc, dữ liệu mẫu
│   └── csproj_snippet.txt         Đoạn dán vào .csproj để thêm file vào project
├── aspnet_client/FreeTextBox      Tài nguyên của FreeTextBox (có sẵn)
├── images/no-image.svg            Ảnh mặc định khi bài không có ảnh
├── Site.master                    Giao diện chung (menu, tìm kiếm, đăng nhập)
├── Trangchu.aspx                  Trang chủ, lọc theo chuyên mục, tìm kiếm, phân trang
├── ChiTiet.aspx                   Đọc bài + bình luận + bài liên quan
├── Dang_nhap.aspx / Dang_ky.aspx
└── Web.config                     Giữ nguyên, không chỉnh sửa
```

Mỗi trang có đủ bộ ba file: `.aspx`, `.aspx.cs`, `.aspx.designer.cs`.

## 3. Cài đặt

1. **Tạo CSDL:** mở `Database/WEBTINTUC.sql` trong SSMS (kết nối `HUYTRAN`, user `sa`) rồi nhấn **Execute**.
   Cần SQL Server 2016 SP1 trở lên (script dùng `CREATE OR ALTER`). Có thể chạy lại nhiều lần, dữ liệu không bị mất.
2. **Thêm file vào project:** chép toàn bộ file vào project `CNTT2B`, sau đó chọn *Show All Files → Include In Project*
   (hoặc dán nội dung `Database/csproj_snippet.txt` vào file `.csproj`).
3. **Dọn file cũ:** xóa các file của bài mẫu không còn dùng (`*_HoSD*`, `QuanLiLoaiSD`, `DAO_DIEN_SD.cs`,
   `DAO_THANH_VIEN.cs`, `Tiendien.aspx`, `Trangchu1.aspx`).
4. **Thư viện:** `bin/` phải có `FreeTextBox.dll`; thư mục `aspnet_client/FreeTextBox` phải có sẵn.
5. **Build Action:** các file trong `App_Code` đặt giống `BasePage.cs` ban đầu của project.
6. Tạo thư mục `AnhCC` nếu chưa có, rồi nhấn **F5** để chạy.

Chuỗi kết nối nằm trong `Web.config` (tên `ConnectionString`), trỏ tới `server=HUYTRAN; database=WEBTINTUC`.

## 4. Tài khoản mẫu

Mật khẩu của cả ba tài khoản là `123456`.

| Tên đăng nhập | Vai trò |
| :--- | :--- |
| `qtv` | Quản trị viên |
| `nhabao` | Nhà báo |
| `nguoixem` | Người xem |

## 5. Phân quyền

| Chức năng | Khách | Người xem | Nhà báo | QTV |
| :--- | :---: | :---: | :---: | :---: |
| Đọc tin, tìm kiếm | ✔ | ✔ | ✔ | ✔ |
| Bình luận | | ✔ | ✔ | ✔ |
| Viết bài | | | ✔ (chờ duyệt) | ✔ (đăng ngay) |
| Sửa bài | | | bài của mình | mọi bài |
| Xóa bài | | | bài của mình, chưa đăng | mọi bài |
| Duyệt / từ chối bài | | | | ✔ |
| Đánh dấu tin nổi bật | | | | ✔ |
| Quản lý chuyên mục | | | | ✔ |
| Quản lý tài khoản, đổi vai trò, khóa/mở khóa | | | | ✔ |
| Xóa bình luận | | | | ✔ |

**Quy trình bài viết:** Nhà báo gửi bài → trạng thái *Chờ duyệt* → QTV *Duyệt* (thành *Đã đăng*) hoặc *Từ chối* (kèm lý do).
Nhà báo sửa lại bài thì bài quay về *Chờ duyệt*.

Tài khoản tự đăng ký luôn là **Người xem**. Nhà báo và QTV do QTV tạo hoặc nâng quyền trong trang *Quản lý tài khoản*.

## 6. Cơ sở dữ liệu

**Bảng:** `TaiKhoan`, `ChuyenMuc`, `BaiViet`, `BinhLuan`.

**Stored Procedure** (đặt tên `sp_<Đối tượng>_<Hành động>`):

- Chuyên mục: `LayTatCa`, `LayTheoMa`, `Them`, `Sua`, `Xoa`
- Tài khoản: `Them`, `LayTheoTenDangNhap`, `LayTheoMa`, `LayDanhSach`, `DoiVaiTro`, `DoiTrangThai`
- Bài viết: `Them`, `Sua`, `Xoa`, `LayTheoMa`, `TimCongKhai`, `DemCongKhai`, `NoiBat`, `XemNhieu`, `LienQuan`, `QuanLy`, `DoiTrangThai`, `TangLuotXem`
- Bình luận: `Them`, `LayTheoBaiViet`, `Xoa`

## 7. Thiết kế hướng đối tượng

- `TaiKhoan` là lớp trừu tượng; `QTV`, `NhaBao`, `NguoiXem` kế thừa và ghi đè các quyền
  (`CoTheVietBai`, `CoTheDuyetBai`, `CoTheSuaBai(bv)`, `CoTheXoaBai(bv)`, ...). Giao diện chỉ hỏi quyền, không so sánh tên vai trò.
- Mọi trang kế thừa `BasePage` (phân quyền bằng `YeuCauVaiTro`, hiển thị thông báo, định dạng dữ liệu).
- Mỗi đối tượng có một lớp DAO riêng; code-behind chỉ gọi DAO và làm việc với đối tượng, không viết SQL.
- Đăng nhập lưu trong `Session` thông qua lớp `PhienLamViec`.

## 8. Bảo mật đã áp dụng

- Mật khẩu băm SHA-256 kèm muối riêng cho từng tài khoản.
- Toàn bộ truy vấn dùng tham số (Stored Procedure), tránh SQL Injection.
- Dữ liệu hiển thị được mã hóa HTML (`<%#: ... %>`, `HtmlEncode`). Riêng nội dung bài viết là HTML do QTV/Nhà báo soạn nên giữ nguyên.
- Kiểm tra quyền ở phía server cho mọi thao tác sửa, xóa, duyệt.
- Ảnh tải lên chỉ nhận `jpg, jpeg, png, gif, webp`, tối đa 2 MB, lưu với tên ngẫu nhiên.
- Địa chỉ `returnUrl` sau đăng nhập chỉ chấp nhận đường dẫn nội bộ.

## 9. Xử lý sự cố

| Triệu chứng | Cách xử lý |
| :--- | :--- |
| Không kết nối được CSDL | Kiểm tra SQL Server đang chạy, đã bật đăng nhập SQL Authentication cho `sa` và đã chạy script SQL |
| Lỗi *type exists in both ...* khi chạy | Đặt lại Build Action của file trong `App_Code` giống `BasePage.cs` |
| Báo thiếu control trong code-behind | Chuột phải project → *Convert to Web Application* để VS sinh lại `.designer.cs` |
| Báo *potentially dangerous Request.Form value* khi lưu bài | Lỗi request validation với nội dung HTML của FreeTextBox (hai trang soạn bài đã đặt `ValidateRequest="false"`) |
| Không chèn được ảnh trong trình soạn thảo | Kiểm tra có `Admin/ftb.imagegallery.aspx` và thư mục `AnhCC` |
| Không có ảnh đại diện | Bình thường: bài không có ảnh sẽ dùng `images/no-image.svg` |
