namespace QLKS.Web.HaTang;

/// <summary>Một màn hình trong Bảng 3.55, kèm người phụ trách theo kế hoạch demo.</summary>
public record ManHinh(
    string Ma, string Ten, string? MaChucNang, string Nhom, string? DuongDan,
    string NguoiPhuTrach, string MucUuTien, string[] PhuongThucBUS);

/// <summary>
/// Danh mục 17 màn hình. Menu ở MH02 và trang "Đang xây dựng" đều đọc từ đây.
/// Khi làm xong một màn hình, không cần sửa danh mục này: chỉ thay View("DangXayDung") trong controller bằng view thật.
/// </summary>
public static class DanhMucManHinh
{
    public static readonly ManHinh[] TatCa =
    {
        new("MH01", "Đăng nhập", "UC07", "Hệ thống", "/DangNhap", "Ngô Minh Tuấn", "P1 - đã xong", new[] { "TaiKhoanBUS.DangNhap()" }),
        new("MH02", "Màn hình chính", "UC03", "Sơ đồ phòng", "/", "Ngô Minh Tuấn", "P1 - đã xong",
            new[] { "PhanQuyenBUS.LayDanhSachChucNang()", "PhongBUS.TraCuu(...)", "PhieuThueBUS.LayPhongTrong()", "HoaDonBUS.LayPhieuDangThue()", "HoaDonBUS.TinhTamTinh(dsMaPhieu)" }),
        new("MH03", "Danh mục phòng", "UC01", "Phòng", "/Phong/DanhMuc", "Đặng Quang Vinh", "P1",
            new[] { "PhongBUS.LayDanhSachLoaiPhongApDung()", "PhongBUS.LayDanhMucPhong()", "PhongBUS.ThemPhong(p)" }),
        new("MH04", "Tra cứu phòng", "UC03", "Phòng", "/Phong/TraCuu", "Đặng Quang Vinh", "P1",
            new[] { "PhongBUS.TraCuu(tenPhong, maLoaiPhong, tinhTrang)" }),
        new("MH05", "Phiếu thuê phòng", "UC02", "Thuê phòng", "/PhieuThue/Lap", "Lê Huỳnh Thanh Phương", "P1",
            new[] { "PhieuThueBUS.LayPhongTrong()", "QuyDinhBUS.LayLoaiKhachApDung()", "QuyDinhBUS.LaySoKhachToiDa()", "PhieuThueBUS.LapPhieuThue(p)" }),
        new("MH06", "Danh sách phiếu thuê", "UC10.1", "Thuê phòng", "/PhieuThue/DanhSach", "Lê Huỳnh Thanh Phương", "P3",
            new[] { "PhieuThueBUS.TraCuu(tc)", "PhieuThueBUS.LayChiTiet(ma)" }),
        new("MH07", "Xác nhận có lý do", "UC10.3", "Hộp thoại", null, "Lê Huỳnh Thanh Phương", "P3",
            new[] { "PhieuThueBUS.HuyPhieu(...)", "PhieuThueBUS.KhoiPhucPhieu(...)", "TaiKhoanBUS.Khoa(...)", "TaiKhoanBUS.MoKhoa(...)" }),
        new("MH08", "Lập hóa đơn thanh toán", "UC04", "Thanh toán", "/HoaDon/Lap", "Trần Đăng Quân", "P1",
            new[] { "HoaDonBUS.LayPhieuDangThue()", "HoaDonBUS.TinhTamTinh(dsMaPhieu)", "HoaDonBUS.LapHoaDon(hd)" }),
        new("MH09", "Báo cáo doanh thu tháng", "UC05.1", "Báo cáo", "/BaoCao/Thang", "Đặng Quang Vinh", "P1",
            new[] { "BaoCaoBUS.LapBaoCao(thang, nam)", "BaoCaoBUS.XuatExcel(bc) - P3" }),
        new("MH10", "Quy định loại phòng", "UC06.1", "Quy định", "/QuyDinh/LoaiPhong", "Lê Anh Tiến", "P2",
            new[] { "QuyDinhBUS.LuuLoaiPhong(ds)" }),
        new("MH11", "Quy định khách", "UC06.2", "Quy định", "/QuyDinh/Khach", "Lê Anh Tiến", "P2",
            new[] { "QuyDinhBUS.LuuQuyDinhKhach(ds, soKhachToiDa)" }),
        new("MH12", "Tỉ lệ phụ thu", "UC06.3", "Quy định", "/QuyDinh/PhuThu", "Lê Anh Tiến", "P2",
            new[] { "QuyDinhBUS.LayThamSo(\"TyLePhuThu\")", "QuyDinhBUS.LuuTyLePhuThu(tyLe)" }),
        new("MH13", "Quản lý tài khoản", "UC09.1", "Tài khoản", "/TaiKhoan", "Trần Đăng Quân", "P3",
            new[] { "TaiKhoanBUS.TraCuu(...)" }),
        new("MH14", "Thông tin tài khoản", "UC09.2", "Tài khoản", "/TaiKhoan/ThongTin", "Trần Đăng Quân", "P3",
            new[] { "TaiKhoanBUS.TaoTaiKhoan(tk, matKhau)", "TaiKhoanBUS.CapNhat(tk)" }),
        new("MH15", "Hộp thông báo", null, "Hộp thoại", null, "Trần Đăng Quân", "P2",
            new[] { "Views/Shared/_ThongBao.cshtml (dùng chung)" }),
        new("MH16", "Danh sách hóa đơn", "UC04", "Thanh toán", "/HoaDon/DanhSach", "Trần Đăng Quân", "P3",
            new[] { "HoaDonBUS.TraCuu(tc, trang)" }),
        new("MH17", "Hóa đơn", "UC04", "Thanh toán", null, "Trần Đăng Quân", "P3",
            new[] { "HoaDonBUS.LayHoaDon(ma)" }),
    };

    public static ManHinh Lay(string ma) => TatCa.First(m => m.Ma == ma);

    /// <summary>Thứ tự nhóm trên thanh menu.</summary>
    public static readonly string[] ThuTuNhom = { "Sơ đồ phòng", "Phòng", "Thuê phòng", "Thanh toán", "Báo cáo", "Quy định", "Tài khoản" };
}
