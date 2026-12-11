/* =====================================================================
   02_seed.sql : dữ liệu khởi tạo theo Bảng 3.41 - 3.43
   Chạy sau 01_schema.sql, chỉ trên CSDL mới (15 bảng rỗng).
   Không tạo phòng, phiếu, hóa đơn và KHÔNG có mật khẩu mặc định:
   tài khoản Quản lý đầu tiên được tạo ở trang /CaiDat của website.
   ===================================================================== */
USE QLKS;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF EXISTS (SELECT 1 FROM dbo.VAITRO) OR EXISTS (SELECT 1 FROM dbo.LOAIPHONG)
BEGIN
    RAISERROR(N'Dữ liệu khởi tạo đã có. Không chạy lại 02_seed.sql.', 16, 1);
END
ELSE
BEGIN
    /* Bảng 3.41 - Danh mục khởi tạo */
    INSERT INTO dbo.LOAIPHONG (TenLoaiPhong, DonGia, ConApDung) VALUES
        (N'A', 150000, 1),
        (N'B', 170000, 1),
        (N'C', 200000, 1);

    INSERT INTO dbo.LOAIKHACH (TenLoaiKhach, ApDungHeSo, ConApDung) VALUES
        (N'Nội địa',    0, 1),
        (N'Nước ngoài', 1, 1);

    INSERT INTO dbo.VAITRO (MaVaiTro, TenVaiTro) VALUES
        (1, N'Quản lý'),
        (2, N'Lễ tân');

    /* Bảng 3.42 - THAMSO */
    INSERT INTO dbo.THAMSO (TenThamSo, GiaTri, ChoPhepThayDoi, MoTa) VALUES
        ('SoKhachToiDa',        3,    1, N'Giới hạn số khách mỗi phòng (QĐ2)'),
        ('TyLePhuThu',          0.25, 1, N'Tỷ lệ phụ thu khách thứ ba (QĐ4)'),
        ('SoKhachBatDauPhuThu', 3,    0, N'Ngưỡng phụ thu cố định (QĐ4)'),
        ('HeSoKhachNuocNgoai',  1.5,  0, N'Hệ số khách nước ngoài cố định (QĐ4)');

    /* Bảng 3.43 - 20 chức năng */
    INSERT INTO dbo.CHUCNANG (MaChucNang, TenChucNang, TenManHinh) VALUES
        ('UC01',   N'Lập danh mục phòng',            N'frmDanhMucPhong'),
        ('UC02',   N'Lập phiếu thuê phòng',          N'frmPhieuThue'),
        ('UC03',   N'Tra cứu phòng',                 N'frmTraCuuPhong'),
        ('UC04',   N'Lập hóa đơn thanh toán',        N'frmHoaDon'),
        ('UC05.1', N'Lập báo cáo tháng',             N'frmBaoCaoThang'),
        ('UC05.2', N'Xuất báo cáo ra Excel',         N'frmBaoCaoThang'),
        ('UC06.1', N'Thay đổi quy định loại phòng',  N'frmQuyDinhLoaiPhong'),
        ('UC06.2', N'Thay đổi quy định khách',       N'frmQuyDinhKhach'),
        ('UC06.3', N'Thay đổi tỉ lệ phụ thu',        N'frmQuyDinhPhuThu'),
        ('UC07',   N'Đăng nhập',                     N'frmDangNhap'),
        ('UC08',   N'Đăng xuất',                     N'frmMain'),
        ('UC09.1', N'Xem và tra cứu tài khoản',      N'frmTaiKhoan'),
        ('UC09.2', N'Tạo tài khoản',                 N'frmThongTinTaiKhoan'),
        ('UC09.3', N'Cập nhật tài khoản',            N'frmThongTinTaiKhoan'),
        ('UC09.4', N'Khóa tài khoản',                N'frmXacNhanLyDo'),
        ('UC09.5', N'Mở khóa tài khoản',             N'frmXacNhanLyDo'),
        ('UC10.1', N'Xem và tra cứu phiếu thuê',     N'frmDanhSachPhieuThue'),
        ('UC10.2', N'Cập nhật phiếu thuê',           N'frmPhieuThue'),
        ('UC10.3', N'Hủy phiếu thuê',                N'frmXacNhanLyDo'),
        ('UC10.4', N'Khôi phục phiếu thuê',          N'frmXacNhanLyDo');

    /* Quản lý: đủ 20 quyền */
    INSERT INTO dbo.PHANQUYEN (MaVaiTro, MaChucNang)
    SELECT 1, MaChucNang FROM dbo.CHUCNANG;

    /* Lễ tân: 10 quyền theo Bảng 1.11 */
    INSERT INTO dbo.PHANQUYEN (MaVaiTro, MaChucNang) VALUES
        (2, 'UC01'), (2, 'UC02'), (2, 'UC03'), (2, 'UC04'), (2, 'UC07'), (2, 'UC08'),
        (2, 'UC10.1'), (2, 'UC10.2'), (2, 'UC10.3'), (2, 'UC10.4');
END

COMMIT TRANSACTION;
GO
SELECT (SELECT COUNT(*) FROM dbo.CHUCNANG)  AS SoChucNang,   -- mong đợi 20
       (SELECT COUNT(*) FROM dbo.PHANQUYEN) AS SoDongQuyen;  -- mong đợi 30
