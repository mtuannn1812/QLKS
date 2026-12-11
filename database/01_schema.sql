/* =====================================================================
   QLKS - Quan ly khach san (SE104 - Nhom 14)
   01_schema.sql : tao CSDL va 15 bang theo muc 3.2.4 - 3.2.5 bao cao
   Nguoi phu trach: Le Anh Tien (goi C). Chi Tien sua file nay.
   Chay tren SQL Server 2019 Express tro len (SSMS: mo file, bam Execute).
   ===================================================================== */

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;   -- bat buoc cho chi muc co dieu kien UX_PHIEUTHUE_PhongDangThue
GO
IF DB_ID(N'QLKS') IS NULL
    CREATE DATABASE QLKS COLLATE Vietnamese_CI_AS;
GO
USE QLKS;
GO

/* Chi chay tren CSDL moi: neu da co bang thi dung lai de khong xoa du lieu */
IF OBJECT_ID(N'dbo.LOAIPHONG', N'U') IS NOT NULL
BEGIN
    RAISERROR(N'CSDL QLKS da co bang. Muon tao lai thi DROP DATABASE QLKS truoc.', 16, 1);
    SET NOEXEC ON;
END
GO

/* ---------------------------------------------------------------------
   Nhom danh muc va quy dinh
   --------------------------------------------------------------------- */
CREATE TABLE dbo.LOAIPHONG (
    MaLoaiPhong   int IDENTITY(1,1) NOT NULL,
    TenLoaiPhong  nvarchar(50)      NOT NULL,
    DonGia        decimal(18,0)     NOT NULL,
    ConApDung     bit               NOT NULL CONSTRAINT DF_LOAIPHONG_ConApDung DEFAULT (1),
    CONSTRAINT PK_LOAIPHONG PRIMARY KEY (MaLoaiPhong),
    CONSTRAINT UQ_LOAIPHONG_TenLoaiPhong UNIQUE (TenLoaiPhong),                     -- RB09
    CONSTRAINT CK_LOAIPHONG_TenLoaiPhong CHECK (LEN(LTRIM(TenLoaiPhong)) > 0),      -- RB08
    CONSTRAINT CK_LOAIPHONG_DonGia CHECK (DonGia > 0)                               -- RB10
);

CREATE TABLE dbo.LOAIKHACH (
    MaLoaiKhach   int IDENTITY(1,1) NOT NULL,
    TenLoaiKhach  nvarchar(50)      NOT NULL,
    ApDungHeSo    bit               NOT NULL CONSTRAINT DF_LOAIKHACH_ApDungHeSo DEFAULT (0),
    ConApDung     bit               NOT NULL CONSTRAINT DF_LOAIKHACH_ConApDung DEFAULT (1),
    CONSTRAINT PK_LOAIKHACH PRIMARY KEY (MaLoaiKhach),
    CONSTRAINT UQ_LOAIKHACH_TenLoaiKhach UNIQUE (TenLoaiKhach),                     -- RB09
    CONSTRAINT CK_LOAIKHACH_TenLoaiKhach CHECK (LEN(LTRIM(TenLoaiKhach)) > 0)       -- RB08
);

CREATE TABLE dbo.THAMSO (
    TenThamSo       varchar(50)    NOT NULL,
    GiaTri          decimal(18,4)  NOT NULL,
    ChoPhepThayDoi  bit            NOT NULL,
    MoTa            nvarchar(255)  NULL,
    CONSTRAINT PK_THAMSO PRIMARY KEY (TenThamSo),
    -- RB32, RB33: kiem tra mien gia tri theo ten tham so
    CONSTRAINT CK_THAMSO_GiaTri CHECK (
           (TenThamSo = 'SoKhachToiDa'        AND GiaTri >= 1 AND GiaTri = FLOOR(GiaTri))
        OR (TenThamSo = 'TyLePhuThu'          AND GiaTri >= 0 AND GiaTri <= 9.9999)
        OR (TenThamSo = 'SoKhachBatDauPhuThu' AND GiaTri = 3)
        OR (TenThamSo = 'HeSoKhachNuocNgoai'  AND GiaTri = 1.5)
    )
);

/* ---------------------------------------------------------------------
   Nhom tai khoan va phan quyen
   --------------------------------------------------------------------- */
CREATE TABLE dbo.VAITRO (
    MaVaiTro   int           NOT NULL,          -- khong IDENTITY: 1 Quan ly, 2 Le tan
    TenVaiTro  nvarchar(50)  NOT NULL,
    CONSTRAINT PK_VAITRO PRIMARY KEY (MaVaiTro),
    CONSTRAINT CK_VAITRO_MaVaiTro CHECK (MaVaiTro IN (1, 2))                        -- RB36, RB40
);

CREATE TABLE dbo.CHUCNANG (
    MaChucNang   varchar(10)    NOT NULL,       -- ma use case thuc thi, vd UC10.4
    TenChucNang  nvarchar(100)  NOT NULL,
    TenManHinh   nvarchar(100)  NOT NULL,       -- ten form, khong phai FK
    CONSTRAINT PK_CHUCNANG PRIMARY KEY (MaChucNang)
);

CREATE TABLE dbo.PHANQUYEN (
    MaVaiTro    int          NOT NULL,
    MaChucNang  varchar(10)  NOT NULL,
    CONSTRAINT PK_PHANQUYEN PRIMARY KEY (MaVaiTro, MaChucNang),                     -- RB06: PK ghep
    CONSTRAINT FK_PHANQUYEN_VAITRO   FOREIGN KEY (MaVaiTro)   REFERENCES dbo.VAITRO (MaVaiTro),     -- R09
    CONSTRAINT FK_PHANQUYEN_CHUCNANG FOREIGN KEY (MaChucNang) REFERENCES dbo.CHUCNANG (MaChucNang)  -- R10
);

CREATE TABLE dbo.TAIKHOAN (
    MaTaiKhoan   int IDENTITY(1,1) NOT NULL,
    TenDangNhap  varchar(50)       NOT NULL,
    HoTen        nvarchar(100)     NOT NULL,
    MatKhauHash  varbinary(32)     NOT NULL,     -- PBKDF2-SHA256, 32 byte
    MuoiMatKhau  varbinary(16)     NOT NULL,     -- muoi ngau nhien, 16 byte
    MaVaiTro     int               NOT NULL,
    TrangThai    tinyint           NOT NULL CONSTRAINT DF_TAIKHOAN_TrangThai DEFAULT (1),
    NgayTao      datetime2(0)      NOT NULL CONSTRAINT DF_TAIKHOAN_NgayTao DEFAULT (SYSDATETIME()),
    PhienBan     rowversion        NOT NULL,
    CONSTRAINT PK_TAIKHOAN PRIMARY KEY (MaTaiKhoan),
    CONSTRAINT UQ_TAIKHOAN_TenDangNhap UNIQUE (TenDangNhap),                        -- RB37
    CONSTRAINT CK_TAIKHOAN_TenDangNhap CHECK (LEN(LTRIM(TenDangNhap)) > 0),
    CONSTRAINT CK_TAIKHOAN_HoTen CHECK (LEN(LTRIM(HoTen)) > 0),
    CONSTRAINT CK_TAIKHOAN_MatKhauHash CHECK (DATALENGTH(MatKhauHash) = 32),        -- RB38
    CONSTRAINT CK_TAIKHOAN_MuoiMatKhau CHECK (DATALENGTH(MuoiMatKhau) = 16),        -- RB38
    CONSTRAINT CK_TAIKHOAN_TrangThai CHECK (TrangThai IN (0, 1)),                   -- RB13: 1 Hoat dong, 0 Khoa
    CONSTRAINT FK_TAIKHOAN_VAITRO FOREIGN KEY (MaVaiTro) REFERENCES dbo.VAITRO (MaVaiTro)          -- R08
);

/* ---------------------------------------------------------------------
   Nhom luu tru va thanh toan
   --------------------------------------------------------------------- */
CREATE TABLE dbo.PHONG (
    MaPhong      int IDENTITY(1,1) NOT NULL,
    TenPhong     nvarchar(50)      NOT NULL,
    MaLoaiPhong  int               NOT NULL,
    GhiChu       nvarchar(255)     NULL,
    TinhTrang    tinyint           NOT NULL CONSTRAINT DF_PHONG_TinhTrang DEFAULT (0),
    CONSTRAINT PK_PHONG PRIMARY KEY (MaPhong),
    CONSTRAINT UQ_PHONG_TenPhong UNIQUE (TenPhong),                                 -- RB09
    CONSTRAINT CK_PHONG_TenPhong CHECK (LEN(LTRIM(TenPhong)) > 0),
    CONSTRAINT CK_PHONG_TinhTrang CHECK (TinhTrang IN (0, 1)),                      -- RB13: 0 Trong, 1 Da thue
    CONSTRAINT FK_PHONG_LOAIPHONG FOREIGN KEY (MaLoaiPhong) REFERENCES dbo.LOAIPHONG (MaLoaiPhong) -- R01
);

CREATE TABLE dbo.PHIEUTHUE (
    MaPhieuThue     int IDENTITY(1,1) NOT NULL,
    MaPhong         int               NOT NULL,
    NgayBatDauThue  date              NOT NULL,
    TrangThai       tinyint           NOT NULL CONSTRAINT DF_PHIEUTHUE_TrangThai DEFAULT (1),
    MaNguoiLap      int               NOT NULL,
    NgayLap         datetime2(0)      NOT NULL CONSTRAINT DF_PHIEUTHUE_NgayLap DEFAULT (SYSDATETIME()),
    PhienBan        rowversion        NOT NULL,
    CONSTRAINT PK_PHIEUTHUE PRIMARY KEY (MaPhieuThue),
    CONSTRAINT CK_PHIEUTHUE_TrangThai CHECK (TrangThai IN (1, 2, 3)),               -- 1 Dang thue, 2 Da thanh toan, 3 Da huy
    CONSTRAINT FK_PHIEUTHUE_PHONG    FOREIGN KEY (MaPhong)    REFERENCES dbo.PHONG (MaPhong),         -- R02
    CONSTRAINT FK_PHIEUTHUE_TAIKHOAN FOREIGN KEY (MaNguoiLap) REFERENCES dbo.TAIKHOAN (MaTaiKhoan)    -- R11
);

CREATE TABLE dbo.KHACHLUUTRU (
    MaKhachLuuTru  int IDENTITY(1,1) NOT NULL,
    MaPhieuThue    int               NOT NULL,
    STT            int               NOT NULL,
    TenKhach       nvarchar(100)     NOT NULL,
    MaLoaiKhach    int               NOT NULL,
    CMND           varchar(20)       NOT NULL,
    DiaChi         nvarchar(255)     NOT NULL,
    CONSTRAINT PK_KHACHLUUTRU PRIMARY KEY (MaKhachLuuTru),
    CONSTRAINT UQ_KHACHLUUTRU_Phieu_STT  UNIQUE (MaPhieuThue, STT),                 -- RB12
    CONSTRAINT UQ_KHACHLUUTRU_Phieu_CMND UNIQUE (MaPhieuThue, CMND),                -- RB11
    CONSTRAINT CK_KHACHLUUTRU_STT CHECK (STT >= 1),
    CONSTRAINT CK_KHACHLUUTRU_TenKhach CHECK (LEN(LTRIM(TenKhach)) > 0),
    CONSTRAINT CK_KHACHLUUTRU_CMND CHECK (LEN(LTRIM(CMND)) > 0),
    CONSTRAINT CK_KHACHLUUTRU_DiaChi CHECK (LEN(LTRIM(DiaChi)) > 0),
    CONSTRAINT FK_KHACHLUUTRU_PHIEUTHUE FOREIGN KEY (MaPhieuThue) REFERENCES dbo.PHIEUTHUE (MaPhieuThue), -- R03
    CONSTRAINT FK_KHACHLUUTRU_LOAIKHACH FOREIGN KEY (MaLoaiKhach) REFERENCES dbo.LOAIKHACH (MaLoaiKhach)  -- R04
);

CREATE TABLE dbo.HOADON (
    MaHoaDon         int IDENTITY(1,1) NOT NULL,
    KhachHangCoQuan  nvarchar(200)     NOT NULL,
    DiaChi           nvarchar(255)     NOT NULL,
    NgayLap          datetime2(0)      NOT NULL CONSTRAINT DF_HOADON_NgayLap DEFAULT (SYSDATETIME()),
    TriGia           decimal(18,0)     NOT NULL,
    MaNguoiLap       int               NOT NULL,
    CONSTRAINT PK_HOADON PRIMARY KEY (MaHoaDon),
    CONSTRAINT CK_HOADON_KhachHangCoQuan CHECK (LEN(LTRIM(KhachHangCoQuan)) > 0),
    CONSTRAINT CK_HOADON_DiaChi CHECK (LEN(LTRIM(DiaChi)) > 0),
    CONSTRAINT CK_HOADON_TriGia CHECK (TriGia >= 0),                                -- RB05 (tong do BUS dam bao)
    CONSTRAINT FK_HOADON_TAIKHOAN FOREIGN KEY (MaNguoiLap) REFERENCES dbo.TAIKHOAN (MaTaiKhoan)       -- R12
);

CREATE TABLE dbo.CTHOADON (
    MaCTHoaDon          int IDENTITY(1,1) NOT NULL,
    MaHoaDon            int               NOT NULL,
    MaPhieuThue         int               NOT NULL,
    MaLoaiPhong         int               NOT NULL,
    SoNgayThue          int               NOT NULL,
    SoKhach             int               NOT NULL,
    DonGia              decimal(18,0)     NOT NULL,
    TyLePhuThu          decimal(5,4)      NOT NULL,
    HeSoKhachNuocNgoai  decimal(4,2)      NOT NULL,
    ThanhTien           decimal(18,0)     NOT NULL,
    CONSTRAINT PK_CTHOADON PRIMARY KEY (MaCTHoaDon),
    CONSTRAINT UQ_CTHOADON_MaPhieuThue UNIQUE (MaPhieuThue),                        -- RB03
    CONSTRAINT CK_CTHOADON_SoNgayThue CHECK (SoNgayThue >= 1),                      -- RB24
    CONSTRAINT CK_CTHOADON_SoKhach CHECK (SoKhach >= 1),
    CONSTRAINT CK_CTHOADON_DonGia CHECK (DonGia > 0),
    CONSTRAINT CK_CTHOADON_TyLePhuThu CHECK (TyLePhuThu >= 0),                      -- RB25
    CONSTRAINT CK_CTHOADON_HeSo CHECK (HeSoKhachNuocNgoai IN (1.00, 1.50)),         -- RB26
    CONSTRAINT CK_CTHOADON_ThanhTien CHECK (ThanhTien >= 0),                        -- RB27
    CONSTRAINT FK_CTHOADON_HOADON    FOREIGN KEY (MaHoaDon)    REFERENCES dbo.HOADON (MaHoaDon),       -- R05
    CONSTRAINT FK_CTHOADON_PHIEUTHUE FOREIGN KEY (MaPhieuThue) REFERENCES dbo.PHIEUTHUE (MaPhieuThue), -- R06
    CONSTRAINT FK_CTHOADON_LOAIPHONG FOREIGN KEY (MaLoaiPhong) REFERENCES dbo.LOAIPHONG (MaLoaiPhong)  -- R07
);

/* ---------------------------------------------------------------------
   Nhom truy vet (lich su)
   --------------------------------------------------------------------- */
CREATE TABLE dbo.LICHSUQUYDINH (
    MaLichSu         int IDENTITY(1,1) NOT NULL,
    LoaiQuyDinh      varchar(20)       NOT NULL,
    DoiTuong         nvarchar(max)     NOT NULL,
    NoiDungCu        nvarchar(max)     NULL,         -- NULL khi tao moi
    NoiDungMoi       nvarchar(max)     NOT NULL,
    ThoiDiem         datetime2(0)      NOT NULL CONSTRAINT DF_LICHSUQUYDINH_ThoiDiem DEFAULT (SYSDATETIME()),
    MaNguoiThucHien  int               NOT NULL,
    CONSTRAINT PK_LICHSUQUYDINH PRIMARY KEY (MaLichSu),
    CONSTRAINT CK_LICHSUQUYDINH_LoaiQuyDinh CHECK (LoaiQuyDinh IN ('LOAIPHONG', 'LOAIKHACH', 'THAMSO')), -- RB21
    CONSTRAINT FK_LICHSUQUYDINH_TAIKHOAN FOREIGN KEY (MaNguoiThucHien) REFERENCES dbo.TAIKHOAN (MaTaiKhoan) -- R13
);

CREATE TABLE dbo.LICHSUPHIEUTHUE (
    MaLichSu         int IDENTITY(1,1) NOT NULL,
    MaPhieuThue      int               NOT NULL,
    HanhDong         varchar(20)       NOT NULL,
    LyDo             nvarchar(200)     NULL,
    NoiDungThayDoi   nvarchar(max)     NOT NULL,
    ThoiDiem         datetime2(0)      NOT NULL CONSTRAINT DF_LICHSUPHIEUTHUE_ThoiDiem DEFAULT (SYSDATETIME()),
    MaNguoiThucHien  int               NOT NULL,
    CONSTRAINT PK_LICHSUPHIEUTHUE PRIMARY KEY (MaLichSu),
    CONSTRAINT CK_LICHSUPHIEUTHUE_HanhDong CHECK (HanhDong IN ('TAO', 'CAPNHAT', 'HUY', 'KHOIPHUC', 'THANHTOAN')), -- RB21
    CONSTRAINT CK_LICHSUPHIEUTHUE_LyDo CHECK (                                                            -- RB22
        HanhDong NOT IN ('HUY', 'KHOIPHUC') OR (LyDo IS NOT NULL AND LEN(LTRIM(LyDo)) > 0)),
    CONSTRAINT FK_LICHSUPHIEUTHUE_PHIEUTHUE FOREIGN KEY (MaPhieuThue)     REFERENCES dbo.PHIEUTHUE (MaPhieuThue), -- R14
    CONSTRAINT FK_LICHSUPHIEUTHUE_TAIKHOAN  FOREIGN KEY (MaNguoiThucHien) REFERENCES dbo.TAIKHOAN (MaTaiKhoan)    -- R15
);

CREATE TABLE dbo.LICHSUTAIKHOAN (
    MaLichSu         int IDENTITY(1,1) NOT NULL,
    MaTaiKhoan       int               NOT NULL,
    HanhDong         varchar(20)       NOT NULL,
    LyDo             nvarchar(200)     NULL,
    NoiDungThayDoi   nvarchar(max)     NOT NULL,
    ThoiDiem         datetime2(0)      NOT NULL CONSTRAINT DF_LICHSUTAIKHOAN_ThoiDiem DEFAULT (SYSDATETIME()),
    MaNguoiThucHien  int               NOT NULL,
    CONSTRAINT PK_LICHSUTAIKHOAN PRIMARY KEY (MaLichSu),
    CONSTRAINT CK_LICHSUTAIKHOAN_HanhDong CHECK (HanhDong IN ('TAO', 'CAPNHAT', 'KHOA', 'MOKHOA')),       -- RB21
    CONSTRAINT CK_LICHSUTAIKHOAN_LyDo CHECK (                                                             -- RB22
        HanhDong NOT IN ('KHOA', 'MOKHOA') OR (LyDo IS NOT NULL AND LEN(LTRIM(LyDo)) > 0)),
    CONSTRAINT FK_LICHSUTAIKHOAN_TaiKhoanDich FOREIGN KEY (MaTaiKhoan)      REFERENCES dbo.TAIKHOAN (MaTaiKhoan), -- R16
    CONSTRAINT FK_LICHSUTAIKHOAN_NguoiThucHien FOREIGN KEY (MaNguoiThucHien) REFERENCES dbo.TAIKHOAN (MaTaiKhoan) -- R17
);
GO

/* ---------------------------------------------------------------------
   Chi muc (muc 3.2.1.9, Bang 3.17) va chi muc duy nhat co dieu kien (RB02)
   --------------------------------------------------------------------- */
CREATE UNIQUE INDEX UX_PHIEUTHUE_PhongDangThue ON dbo.PHIEUTHUE (MaPhong) WHERE TrangThai = 1;  -- RB02
CREATE INDEX IX_PHONG_MaLoaiPhong_TinhTrang ON dbo.PHONG (MaLoaiPhong, TinhTrang);
CREATE INDEX IX_HOADON_NgayLap ON dbo.HOADON (NgayLap);
CREATE INDEX IX_PHIEUTHUE_NgayBatDauThue ON dbo.PHIEUTHUE (NgayBatDauThue);
CREATE INDEX IX_KHACHLUUTRU_TenKhach ON dbo.KHACHLUUTRU (TenKhach);
GO

SET NOEXEC OFF;
GO
PRINT N'Da tao xong 15 bang. Chay tiep 02_seed.sql.';
