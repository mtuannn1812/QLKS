/* =====================================================================
   03_demo_data.sql : dữ liệu mẫu CHỈ DÙNG KHI DEMO (không thuộc bản cài đặt thật)
   Chạy SAU KHI đã tạo tài khoản Quản lý đầu tiên ở trang /CaiDat.
   Tạo 7 phòng và 1 phiếu đang thuê để demo hóa đơn 562.500 đồng:
   phòng 101 (loại A, 150.000), bắt đầu 2 ngày trước, 3 khách, có 1 khách nước ngoài
   => 150.000 x 2 x 1,25 x 1,5 = 562.500 đồng.
   Tạo thêm tài khoản Lễ tân le_tan / letan123 để demo phân quyền khi MH14 chưa xong.
   (Mật khẩu này chỉ có trong dữ liệu demo, không dùng cho bản cài đặt thật.)
   ===================================================================== */
USE QLKS;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @NguoiLap int = (SELECT MIN(MaTaiKhoan) FROM dbo.TAIKHOAN);
IF @NguoiLap IS NULL
    RAISERROR(N'Chưa có tài khoản. Hãy tạo Quản lý đầu tiên ở trang /CaiDat trước.', 16, 1);
ELSE IF EXISTS (SELECT 1 FROM dbo.PHONG)
    RAISERROR(N'Đã có phòng. Dữ liệu mẫu chỉ chạy trên CSDL chưa có phòng.', 16, 1);
ELSE
BEGIN
    DECLARE @A int = (SELECT MaLoaiPhong FROM dbo.LOAIPHONG WHERE TenLoaiPhong = N'A');
    DECLARE @B int = (SELECT MaLoaiPhong FROM dbo.LOAIPHONG WHERE TenLoaiPhong = N'B');
    DECLARE @C int = (SELECT MaLoaiPhong FROM dbo.LOAIPHONG WHERE TenLoaiPhong = N'C');
    DECLARE @NoiDia   int = (SELECT MaLoaiKhach FROM dbo.LOAIKHACH WHERE TenLoaiKhach = N'Nội địa');
    DECLARE @NuocNgoai int = (SELECT MaLoaiKhach FROM dbo.LOAIKHACH WHERE TenLoaiKhach = N'Nước ngoài');

    INSERT INTO dbo.PHONG (TenPhong, MaLoaiPhong, GhiChu, TinhTrang) VALUES
        (N'101', @A, N'Tầng 1', 0), (N'102', @A, N'Tầng 1', 0), (N'105', @A, N'Tầng 1', 0),
        (N'201', @B, N'Tầng 2', 0), (N'203', @B, N'Tầng 2', 0),
        (N'301', @C, N'Tầng 3', 0), (N'302', @C, N'Tầng 3', 0);

    DECLARE @P101 int = (SELECT MaPhong FROM dbo.PHONG WHERE TenPhong = N'101');

    INSERT INTO dbo.PHIEUTHUE (MaPhong, NgayBatDauThue, TrangThai, MaNguoiLap)
    VALUES (@P101, DATEADD(DAY, -2, CAST(SYSDATETIME() AS date)), 1, @NguoiLap);
    DECLARE @Phieu int = SCOPE_IDENTITY();

    INSERT INTO dbo.KHACHLUUTRU (MaPhieuThue, STT, TenKhach, MaLoaiKhach, CMND, DiaChi) VALUES
        (@Phieu, 1, N'Nguyễn Văn A', @NoiDia,    '079201000123', N'TP.HCM'),
        (@Phieu, 2, N'Trần Thị B',   @NoiDia,    '079201000456', N'TP.HCM'),
        (@Phieu, 3, N'John Smith',   @NuocNgoai, 'P1234567',     N'London');

    UPDATE dbo.PHONG SET TinhTrang = 1 WHERE MaPhong = @P101;

    INSERT INTO dbo.TAIKHOAN (TenDangNhap, HoTen, MatKhauHash, MuoiMatKhau, MaVaiTro, TrangThai)
    VALUES ('le_tan', N'Nhân viên mẫu A', 0x48B91A946F71AAD89136C049BC3ADAAF6C0B840F2C2CDDD2C4A510211ED2F990, 0x0102030405060708090A0B0C0D0E0F10, 2, 1);
    DECLARE @LeTan int = SCOPE_IDENTITY();
    INSERT INTO dbo.LICHSUTAIKHOAN (MaTaiKhoan, HanhDong, LyDo, NoiDungThayDoi, MaNguoiThucHien)
    VALUES (@LeTan, 'TAO', NULL, N'Dữ liệu mẫu cho demo: tài khoản Lễ tân', @NguoiLap);

    INSERT INTO dbo.LICHSUPHIEUTHUE (MaPhieuThue, HanhDong, LyDo, NoiDungThayDoi, MaNguoiThucHien)
    VALUES (@Phieu, 'TAO', NULL, N'Dữ liệu mẫu cho demo: phòng 101, 3 khách', @NguoiLap);
END

COMMIT TRANSACTION;
GO
