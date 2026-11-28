/* =====================================================================
   WEBTINTUC - Website tin tức (SQL Server 2016 SP1 trở lên: dùng CREATE OR ALTER)
   Chạy toàn bộ script trong SSMS (kết nối: HUYTRAN / sa). Chạy lại nhiều lần được, không mất dữ liệu.
   3 vai trò: QTV (quản trị viên), NhaBao (nhà báo), NguoiXem (người xem)
   Tài khoản mẫu (mật khẩu 123456): qtv / nhabao / nguoixem
   ===================================================================== */
USE master;
GO
IF DB_ID(N'WEBTINTUC') IS NULL CREATE DATABASE WEBTINTUC;
GO
USE WEBTINTUC;
GO

/* ---------------------------- BẢNG ---------------------------- */
IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NULL
CREATE TABLE dbo.TaiKhoan(
    MaTK        INT IDENTITY(1,1) CONSTRAINT PK_TaiKhoan PRIMARY KEY,
    TenDangNhap NVARCHAR(50)  NOT NULL CONSTRAINT UQ_TaiKhoan_TenDangNhap UNIQUE,
    MatKhauHash VARCHAR(64)   NOT NULL,
    Muoi        VARCHAR(32)   NOT NULL,
    HoTen       NVARCHAR(100) NOT NULL,
    Email       VARCHAR(100)  NOT NULL CONSTRAINT UQ_TaiKhoan_Email UNIQUE,
    VaiTro      VARCHAR(10)   NOT NULL CONSTRAINT CK_TaiKhoan_VaiTro CHECK (VaiTro IN ('QTV','NhaBao','NguoiXem')),
    HoatDong    BIT           NOT NULL CONSTRAINT DF_TaiKhoan_HoatDong DEFAULT 1,
    NgayTao     DATETIME      NOT NULL CONSTRAINT DF_TaiKhoan_NgayTao DEFAULT GETDATE()
);
GO
IF OBJECT_ID(N'dbo.ChuyenMuc', N'U') IS NULL
CREATE TABLE dbo.ChuyenMuc(
    MaCM    INT IDENTITY(1,1) CONSTRAINT PK_ChuyenMuc PRIMARY KEY,
    TenCM   NVARCHAR(100) NOT NULL CONSTRAINT UQ_ChuyenMuc_TenCM UNIQUE,
    MoTa    NVARCHAR(300) NULL,
    ThuTu   INT NOT NULL CONSTRAINT DF_ChuyenMuc_ThuTu DEFAULT 0,
    HienThi BIT NOT NULL CONSTRAINT DF_ChuyenMuc_HienThi DEFAULT 1
);
GO
/* TrangThai: 0 = Chờ duyệt, 1 = Đã đăng, 2 = Bị từ chối */
IF OBJECT_ID(N'dbo.BaiViet', N'U') IS NULL
CREATE TABLE dbo.BaiViet(
    MaBV          INT IDENTITY(1,1) CONSTRAINT PK_BaiViet PRIMARY KEY,
    TieuDe        NVARCHAR(250) NOT NULL,
    TomTat        NVARCHAR(500) NOT NULL,
    NoiDung       NVARCHAR(MAX) NOT NULL,
    AnhDaiDien    NVARCHAR(260) NULL,
    MaCM          INT NOT NULL CONSTRAINT FK_BaiViet_ChuyenMuc REFERENCES dbo.ChuyenMuc(MaCM),
    MaTacGia      INT NOT NULL CONSTRAINT FK_BaiViet_TacGia REFERENCES dbo.TaiKhoan(MaTK),
    TrangThai     INT NOT NULL CONSTRAINT DF_BaiViet_TrangThai DEFAULT 0 CONSTRAINT CK_BaiViet_TrangThai CHECK (TrangThai IN (0,1,2)),
    LyDoTuChoi    NVARCHAR(300) NULL,
    NoiBat        BIT NOT NULL CONSTRAINT DF_BaiViet_NoiBat DEFAULT 0,
    LuotXem       INT NOT NULL CONSTRAINT DF_BaiViet_LuotXem DEFAULT 0,
    NgayTao       DATETIME NOT NULL CONSTRAINT DF_BaiViet_NgayTao DEFAULT GETDATE(),
    NgayDang      DATETIME NULL,
    MaNguoiDuyet  INT NULL CONSTRAINT FK_BaiViet_NguoiDuyet REFERENCES dbo.TaiKhoan(MaTK)
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_BaiViet_TrangThai_NgayDang')
CREATE INDEX IX_BaiViet_TrangThai_NgayDang ON dbo.BaiViet(TrangThai, NgayDang DESC);
GO
IF OBJECT_ID(N'dbo.BinhLuan', N'U') IS NULL
CREATE TABLE dbo.BinhLuan(
    MaBL    INT IDENTITY(1,1) CONSTRAINT PK_BinhLuan PRIMARY KEY,
    MaBV    INT NOT NULL CONSTRAINT FK_BinhLuan_BaiViet REFERENCES dbo.BaiViet(MaBV) ON DELETE CASCADE,
    MaTK    INT NOT NULL CONSTRAINT FK_BinhLuan_TaiKhoan REFERENCES dbo.TaiKhoan(MaTK),
    NoiDung NVARCHAR(1000) NOT NULL,
    NgayBL  DATETIME NOT NULL CONSTRAINT DF_BinhLuan_NgayBL DEFAULT GETDATE()
);
GO

/* ------------------------ PROC: CHUYÊN MỤC ------------------------ */
CREATE OR ALTER PROCEDURE dbo.sp_ChuyenMuc_LayTatCa @chiHienThi BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT cm.MaCM, cm.TenCM, cm.MoTa, cm.ThuTu, cm.HienThi,
           (SELECT COUNT(*) FROM dbo.BaiViet b WHERE b.MaCM = cm.MaCM AND b.TrangThai = 1) AS SoBai
    FROM dbo.ChuyenMuc cm
    WHERE (@chiHienThi = 0 OR cm.HienThi = 1)
    ORDER BY cm.ThuTu, cm.TenCM;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_ChuyenMuc_LayTheoMa @maCM INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MaCM, TenCM, MoTa, ThuTu, HienThi FROM dbo.ChuyenMuc WHERE MaCM = @maCM;
END
GO
/* Trả về: mã mới (>0) hoặc -1 nếu trùng tên */
CREATE OR ALTER PROCEDURE dbo.sp_ChuyenMuc_Them @tenCM NVARCHAR(100), @moTa NVARCHAR(300), @thuTu INT, @hienThi BIT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.ChuyenMuc WHERE TenCM = @tenCM) BEGIN SELECT -1; RETURN; END
    INSERT dbo.ChuyenMuc(TenCM, MoTa, ThuTu, HienThi) VALUES (@tenCM, @moTa, @thuTu, @hienThi);
    SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO
/* Trả về: 1 thành công, 0 không tìm thấy, -1 trùng tên */
CREATE OR ALTER PROCEDURE dbo.sp_ChuyenMuc_Sua @maCM INT, @tenCM NVARCHAR(100), @moTa NVARCHAR(300), @thuTu INT, @hienThi BIT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.ChuyenMuc WHERE TenCM = @tenCM AND MaCM <> @maCM) BEGIN SELECT -1; RETURN; END
    UPDATE dbo.ChuyenMuc SET TenCM = @tenCM, MoTa = @moTa, ThuTu = @thuTu, HienThi = @hienThi WHERE MaCM = @maCM;
    SELECT @@ROWCOUNT;
END
GO
/* Trả về: 1 thành công, 0 không tìm thấy, -1 còn bài viết thuộc chuyên mục */
CREATE OR ALTER PROCEDURE dbo.sp_ChuyenMuc_Xoa @maCM INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.BaiViet WHERE MaCM = @maCM) BEGIN SELECT -1; RETURN; END
    DELETE dbo.ChuyenMuc WHERE MaCM = @maCM;
    SELECT @@ROWCOUNT;
END
GO

/* ------------------------ PROC: TÀI KHOẢN ------------------------- */
/* Trả về: mã mới (>0), -1 trùng tên đăng nhập, -2 trùng email */
CREATE OR ALTER PROCEDURE dbo.sp_TaiKhoan_Them
    @tenDangNhap NVARCHAR(50), @matKhauHash VARCHAR(64), @muoi VARCHAR(32),
    @hoTen NVARCHAR(100), @email VARCHAR(100), @vaiTro VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE TenDangNhap = @tenDangNhap) BEGIN SELECT -1; RETURN; END
    IF EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE Email = @email) BEGIN SELECT -2; RETURN; END
    INSERT dbo.TaiKhoan(TenDangNhap, MatKhauHash, Muoi, HoTen, Email, VaiTro)
    VALUES (@tenDangNhap, @matKhauHash, @muoi, @hoTen, @email, @vaiTro);
    SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_TaiKhoan_LayTheoTenDangNhap @tenDangNhap NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MaTK, TenDangNhap, MatKhauHash, Muoi, HoTen, Email, VaiTro, HoatDong, NgayTao
    FROM dbo.TaiKhoan WHERE TenDangNhap = @tenDangNhap;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_TaiKhoan_LayTheoMa @maTK INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MaTK, TenDangNhap, HoTen, Email, VaiTro, HoatDong, NgayTao FROM dbo.TaiKhoan WHERE MaTK = @maTK;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_TaiKhoan_LayDanhSach @vaiTro VARCHAR(10) = NULL, @tuKhoa NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MaTK, TenDangNhap, HoTen, Email, VaiTro, HoatDong, NgayTao
    FROM dbo.TaiKhoan
    WHERE (@vaiTro IS NULL OR VaiTro = @vaiTro)
      AND (@tuKhoa IS NULL OR TenDangNhap LIKE N'%' + @tuKhoa + N'%' OR HoTen LIKE N'%' + @tuKhoa + N'%' OR Email LIKE N'%' + @tuKhoa + N'%')
    ORDER BY NgayTao DESC;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_TaiKhoan_DoiVaiTro @maTK INT, @vaiTro VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.TaiKhoan SET VaiTro = @vaiTro WHERE MaTK = @maTK;
    SELECT @@ROWCOUNT;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_TaiKhoan_DoiTrangThai @maTK INT, @hoatDong BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.TaiKhoan SET HoatDong = @hoatDong WHERE MaTK = @maTK;
    SELECT @@ROWCOUNT;
END
GO

/* ------------------------ PROC: BÀI VIẾT -------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_BaiViet_Them
    @tieuDe NVARCHAR(250), @tomTat NVARCHAR(500), @noiDung NVARCHAR(MAX), @anhDaiDien NVARCHAR(260),
    @maCM INT, @maTacGia INT, @trangThai INT, @noiBat BIT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.BaiViet(TieuDe, TomTat, NoiDung, AnhDaiDien, MaCM, MaTacGia, TrangThai, NoiBat, NgayDang, MaNguoiDuyet)
    VALUES (@tieuDe, @tomTat, @noiDung, @anhDaiDien, @maCM, @maTacGia, @trangThai, @noiBat,
            CASE WHEN @trangThai = 1 THEN GETDATE() END,
            CASE WHEN @trangThai = 1 THEN @maTacGia END);
    SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO
/* @anhDaiDien = NULL nghĩa là giữ ảnh cũ */
CREATE OR ALTER PROCEDURE dbo.sp_BaiViet_Sua
    @maBV INT, @tieuDe NVARCHAR(250), @tomTat NVARCHAR(500), @noiDung NVARCHAR(MAX), @anhDaiDien NVARCHAR(260),
    @maCM INT, @trangThai INT, @noiBat BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.BaiViet
    SET TieuDe = @tieuDe, TomTat = @tomTat, NoiDung = @noiDung,
        AnhDaiDien = ISNULL(@anhDaiDien, AnhDaiDien),
        MaCM = @maCM, NoiBat = @noiBat,
        NgayDang   = CASE WHEN @trangThai = 1 THEN ISNULL(NgayDang, GETDATE()) END,
        LyDoTuChoi = CASE WHEN @trangThai = 2 THEN LyDoTuChoi END,
        TrangThai  = @trangThai
    WHERE MaBV = @maBV;
    SELECT @@ROWCOUNT;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_BaiViet_Xoa @maBV INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE dbo.BaiViet WHERE MaBV = @maBV;
    SELECT @@ROWCOUNT;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_BaiViet_LayTheoMa @maBV INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT b.MaBV, b.TieuDe, b.TomTat, b.NoiDung, b.AnhDaiDien, b.MaCM, cm.TenCM, b.MaTacGia, tk.HoTen AS TenTacGia,
           b.TrangThai, b.LyDoTuChoi, b.NoiBat, b.LuotXem, b.NgayTao, b.NgayDang
    FROM dbo.BaiViet b
    JOIN dbo.ChuyenMuc cm ON cm.MaCM = b.MaCM
    JOIN dbo.TaiKhoan tk ON tk.MaTK = b.MaTacGia
    WHERE b.MaBV = @maBV;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_BaiViet_TimCongKhai
    @maCM INT = NULL, @tuKhoa NVARCHAR(100) = NULL, @batDau INT = 0, @soDong INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT b.MaBV, b.TieuDe, b.TomTat, b.AnhDaiDien, b.MaCM, cm.TenCM, b.MaTacGia, tk.HoTen AS TenTacGia,
           b.TrangThai, b.NoiBat, b.LuotXem, b.NgayTao, b.NgayDang
    FROM dbo.BaiViet b
    JOIN dbo.ChuyenMuc cm ON cm.MaCM = b.MaCM
    JOIN dbo.TaiKhoan tk ON tk.MaTK = b.MaTacGia
    WHERE b.TrangThai = 1 AND cm.HienThi = 1
      AND (@maCM IS NULL OR b.MaCM = @maCM)
      AND (@tuKhoa IS NULL OR b.TieuDe LIKE N'%' + @tuKhoa + N'%' OR b.TomTat LIKE N'%' + @tuKhoa + N'%')
    ORDER BY b.NgayDang DESC, b.MaBV DESC
    OFFSET @batDau ROWS FETCH NEXT @soDong ROWS ONLY;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_BaiViet_DemCongKhai @maCM INT = NULL, @tuKhoa NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*)
    FROM dbo.BaiViet b JOIN dbo.ChuyenMuc cm ON cm.MaCM = b.MaCM
    WHERE b.TrangThai = 1 AND cm.HienThi = 1
      AND (@maCM IS NULL OR b.MaCM = @maCM)
      AND (@tuKhoa IS NULL OR b.TieuDe LIKE N'%' + @tuKhoa + N'%' OR b.TomTat LIKE N'%' + @tuKhoa + N'%');
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_BaiViet_NoiBat @top INT = 3
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@top) b.MaBV, b.TieuDe, b.TomTat, b.AnhDaiDien, b.MaCM, cm.TenCM, b.NgayDang, b.LuotXem
    FROM dbo.BaiViet b JOIN dbo.ChuyenMuc cm ON cm.MaCM = b.MaCM
    WHERE b.TrangThai = 1 AND b.NoiBat = 1 AND cm.HienThi = 1
    ORDER BY b.NgayDang DESC;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_BaiViet_XemNhieu @top INT = 5
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@top) b.MaBV, b.TieuDe, b.LuotXem
    FROM dbo.BaiViet b JOIN dbo.ChuyenMuc cm ON cm.MaCM = b.MaCM
    WHERE b.TrangThai = 1 AND cm.HienThi = 1
    ORDER BY b.LuotXem DESC, b.NgayDang DESC;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_BaiViet_LienQuan @maBV INT, @top INT = 5
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@top) b.MaBV, b.TieuDe, b.NgayDang
    FROM dbo.BaiViet b
    WHERE b.TrangThai = 1 AND b.MaBV <> @maBV
      AND b.MaCM = (SELECT MaCM FROM dbo.BaiViet WHERE MaBV = @maBV)
    ORDER BY b.NgayDang DESC;
END
GO
/* Danh sách quản lý: @maTacGia = NULL (QTV xem tất cả) hoặc mã nhà báo (chỉ xem bài của mình) */
CREATE OR ALTER PROCEDURE dbo.sp_BaiViet_QuanLy
    @maTacGia INT = NULL, @trangThai INT = NULL, @tuKhoa NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT b.MaBV, b.TieuDe, b.MaCM, cm.TenCM, b.MaTacGia, tk.HoTen AS TenTacGia,
           b.TrangThai, b.LyDoTuChoi, b.NoiBat, b.LuotXem, b.NgayTao, b.NgayDang
    FROM dbo.BaiViet b
    JOIN dbo.ChuyenMuc cm ON cm.MaCM = b.MaCM
    JOIN dbo.TaiKhoan tk ON tk.MaTK = b.MaTacGia
    WHERE (@maTacGia IS NULL OR b.MaTacGia = @maTacGia)
      AND (@trangThai IS NULL OR b.TrangThai = @trangThai)
      AND (@tuKhoa IS NULL OR b.TieuDe LIKE N'%' + @tuKhoa + N'%')
    ORDER BY b.NgayTao DESC;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_BaiViet_DoiTrangThai
    @maBV INT, @trangThai INT, @maNguoiDuyet INT, @lyDo NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.BaiViet
    SET TrangThai    = @trangThai,
        MaNguoiDuyet = @maNguoiDuyet,
        LyDoTuChoi   = CASE WHEN @trangThai = 2 THEN @lyDo END,
        NgayDang     = CASE WHEN @trangThai = 1 THEN ISNULL(NgayDang, GETDATE()) END
    WHERE MaBV = @maBV;
    SELECT @@ROWCOUNT;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_BaiViet_TangLuotXem @maBV INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.BaiViet SET LuotXem = LuotXem + 1 WHERE MaBV = @maBV;
END
GO

/* ------------------------ PROC: BÌNH LUẬN ------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_BinhLuan_Them @maBV INT, @maTK INT, @noiDung NVARCHAR(1000)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.BinhLuan(MaBV, MaTK, NoiDung) VALUES (@maBV, @maTK, @noiDung);
    SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_BinhLuan_LayTheoBaiViet @maBV INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT bl.MaBL, bl.MaBV, bl.MaTK, bl.NoiDung, bl.NgayBL, tk.HoTen, tk.VaiTro
    FROM dbo.BinhLuan bl JOIN dbo.TaiKhoan tk ON tk.MaTK = bl.MaTK
    WHERE bl.MaBV = @maBV
    ORDER BY bl.NgayBL DESC;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_BinhLuan_Xoa @maBL INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE dbo.BinhLuan WHERE MaBL = @maBL;
    SELECT @@ROWCOUNT;
END
GO

/* ------------------------ DỮ LIỆU MẪU ----------------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan)
BEGIN
    INSERT dbo.TaiKhoan(TenDangNhap, MatKhauHash, Muoi, HoTen, Email, VaiTro) VALUES
    (N'qtv',      'EC6B0DC6B86E03A0A02AB995968098ADCFC2BCCEE9A6F7BF95CFB6352AC7E69E', 'A1B2C3D4E5F60718293A4B5C6D7E8F90', N'Quản trị viên', 'qtv@webtintuc.vn', 'QTV'),
    (N'nhabao',   '0DBC3E68CE632622BB4962EA0360407B6E09E49227DB91CA7F7E8330338D8F9E', '0F1E2D3C4B5A69788796A5B4C3D2E1F0', N'Nguyễn Văn Báo', 'nhabao@webtintuc.vn', 'NhaBao'),
    (N'nguoixem', '79A261D5B328381B5ACD2048BF38E952842EB89B21AA9C1657A4218968294B61', '1234ABCD5678EF901234ABCD5678EF90', N'Trần Thị Xem', 'nguoixem@webtintuc.vn', 'NguoiXem');
END
GO
IF NOT EXISTS (SELECT 1 FROM dbo.ChuyenMuc)
    INSERT dbo.ChuyenMuc(TenCM, MoTa, ThuTu) VALUES
    (N'Thời sự', N'Tin tức trong nước', 1), (N'Thế giới', N'Tin tức quốc tế', 2),
    (N'Kinh doanh', N'Kinh tế, tài chính', 3), (N'Thể thao', N'Bóng đá và các môn thể thao', 4),
    (N'Giải trí', N'Văn hóa, nghệ thuật', 5), (N'Công nghệ', N'Khoa học và công nghệ', 6);
GO
IF NOT EXISTS (SELECT 1 FROM dbo.BaiViet)
BEGIN
    DECLARE @nb INT = (SELECT MaTK FROM dbo.TaiKhoan WHERE TenDangNhap = N'nhabao');
    DECLARE @qtv INT = (SELECT MaTK FROM dbo.TaiKhoan WHERE TenDangNhap = N'qtv');
    INSERT dbo.BaiViet(TieuDe, TomTat, NoiDung, MaCM, MaTacGia, TrangThai, NoiBat, LuotXem, NgayDang, MaNguoiDuyet) VALUES
    (N'Hạ Long đón lượng khách kỷ lục dịp cuối năm', N'Các khách sạn và tàu du lịch trên vịnh kín phòng trong những ngày cuối tuần.',
     N'<p>Nhiều điểm đến tại Hạ Long ghi nhận lượng khách tăng mạnh so với cùng kỳ năm trước.</p><p>Ngành du lịch địa phương đang chuẩn bị thêm các tuyến tham quan mới.</p>',
     (SELECT MaCM FROM dbo.ChuyenMuc WHERE TenCM = N'Thời sự'), @nb, 1, 1, 120, GETDATE(), @qtv),
    (N'Ra mắt nền tảng học trực tuyến miễn phí cho sinh viên', N'Nền tảng cung cấp hàng trăm khóa học lập trình, ngoại ngữ và kỹ năng mềm.',
     N'<p>Sinh viên có thể đăng ký bằng email trường để truy cập toàn bộ khóa học.</p>',
     (SELECT MaCM FROM dbo.ChuyenMuc WHERE TenCM = N'Công nghệ'), @nb, 1, 1, 85, GETDATE(), @qtv),
    (N'Đội tuyển giành chiến thắng ngoạn mục ở phút bù giờ', N'Bàn thắng muộn giúp đội chủ nhà lên ngôi đầu bảng.',
     N'<p>Trận đấu diễn ra kịch tính với hai bàn thắng trong 10 phút cuối.</p>',
     (SELECT MaCM FROM dbo.ChuyenMuc WHERE TenCM = N'Thể thao'), @nb, 1, 0, 40, GETDATE(), @qtv);
END
GO
