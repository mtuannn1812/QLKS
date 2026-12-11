using System.Data.Common;
using QLKS.BUS.TienIch;
using QLKS.DAL;
using QLKS.DTO;

namespace QLKS.BUS;

/// <summary>
/// Đăng nhập, đăng xuất, quản trị tài khoản (Bảng 3.53).
/// Đã làm sẵn: DangNhap, CanCaiDat, TaoQuanLyDauTien. Phần còn lại: Trần Đăng Quân (MH13, MH14) - mức P3.
/// </summary>
public class TaiKhoanBUS
{
    public const string ThongBaoDangNhapSai = "Tên đăng nhập hoặc mật khẩu không đúng.";

    private readonly PhienLamViec _phien;
    private readonly TaiKhoanDAL _dal = new();
    private readonly LichSuDAL _lichSu = new();

    public TaiKhoanBUS(PhienLamViec phien) => _phien = phien;

    /// <summary>UC07. Thành công: KetQua.DuLieu là PhienLamViec mới. Mọi trường hợp sai trả cùng một thông báo (RB39).</summary>
    public KetQua DangNhap(string? ten, string? matKhau)
    {
        if (string.IsNullOrWhiteSpace(ten)) return KetQua.Loi("Vui lòng nhập tên đăng nhập.", "TenDangNhap");
        if (string.IsNullOrEmpty(matKhau)) return KetQua.Loi("Vui lòng nhập mật khẩu.", "MatKhau");
        try
        {
            var tt = _dal.LayThongTinXacThuc(ten.Trim());
            if (tt is null || tt.Value.TaiKhoan.TrangThai != 1 || !MatKhauHelper.KiemTra(matKhau, tt.Value.Muoi, tt.Value.Hash))
                return KetQua.Loi(ThongBaoDangNhapSai);
            var tk = tt.Value.TaiKhoan;
            return KetQua.Dung(new PhienLamViec(tk.MaTaiKhoan, tk.HoTen, tk.MaVaiTro));
        }
        catch (DbException)
        {
            return KetQua.Loi("Không kết nối được cơ sở dữ liệu. Vui lòng thử lại."); // UC07 nhánh 2a
        }
    }

    /// <summary>UC08. Bản web: xóa cookie ở tầng Web; BUS không giữ trạng thái phiên.</summary>
    public void DangXuat() { }

    /// <summary>true khi CSDL chưa có tài khoản nào: website mở trang /CaiDat để tạo Quản lý đầu tiên.</summary>
    public bool CanCaiDat() => _dal.DemTatCa() == 0;

    /// <summary>
    /// Công cụ cài đặt (mục 3.2.5 c): tạo Quản lý đầu tiên và ghi lịch sử TAO với người thực hiện là chính tài khoản đó.
    /// Chỉ chạy khi bảng TAIKHOAN rỗng; đếm với UPDLOCK, HOLDLOCK trong giao dịch để không tạo trùng.
    /// </summary>
    public KetQua TaoQuanLyDauTien(string? ten, string? hoTen, string? matKhau)
    {
        ten = ten?.Trim(); hoTen = hoTen?.Trim();
        if (string.IsNullOrEmpty(ten) || ten.Length > 50) return KetQua.Loi("Tên đăng nhập bắt buộc, tối đa 50 ký tự.", "TenDangNhap");
        if (string.IsNullOrEmpty(hoTen) || hoTen.Length > 100) return KetQua.Loi("Họ tên bắt buộc, tối đa 100 ký tự.", "HoTen");
        if (string.IsNullOrEmpty(matKhau) || matKhau.Length < 6) return KetQua.Loi("Mật khẩu tối thiểu 6 ký tự.", "MatKhau");

        using var tx = DataProvider.MoGiaoDich();
        if (_dal.DemTatCa(tx) > 0) return KetQua.Loi("Hệ thống đã có tài khoản, không thể chạy cài đặt lần nữa.");
        var muoi = MatKhauHelper.TaoMuoi();
        var tk = new TaiKhoanDTO { TenDangNhap = ten, HoTen = hoTen, MaVaiTro = 1 };
        int ma = _dal.Them(tk, MatKhauHelper.Bam(matKhau, muoi), muoi, tx);
        _lichSu.GhiLichSuTaiKhoan(ma, "TAO", null, $"Tạo Quản lý đầu tiên: {ten} - {hoTen}", ma, tx);
        tx.Commit();
        return KetQua.Dung(ma, "Đã tạo tài khoản Quản lý đầu tiên. Hãy đăng nhập.");
    }

    /// <summary>TODO [Quân - MH13] UC09.1: kiểm tra quyền UC09.1; AND các tiêu chí; kết quả không có mật khẩu.</summary>
    public List<TaiKhoanDTO> TraCuu(string? ten, string? hoTen, int? maVaiTro, byte? trangThai)
        => throw new NotImplementedException("TODO [Quân - MH13] TaiKhoanBUS.TraCuu");

    /// <summary>TODO [Quân - MH14] UC09.2: tên không trùng, vai trò hợp lệ; tạo muối, băm; lưu + lịch sử TAO.</summary>
    public KetQua TaoTaiKhoan(TaiKhoanDTO tk, string matKhau)
        => throw new NotImplementedException("TODO [Quân - MH14] TaiKhoanBUS.TaoTaiKhoan");

    /// <summary>TODO [Quân - MH14] UC09.3: chỉ sửa họ tên, vai trò; không tự hạ quyền; giữ Quản lý cuối (RB04, RB43); kiểm tra PhienBan.</summary>
    public KetQua CapNhat(TaiKhoanDTO tk)
        => throw new NotImplementedException("TODO [Quân - MH14] TaiKhoanBUS.CapNhat");

    /// <summary>TODO [Quân - MH13] UC09.4: lý do bắt buộc; không tự khóa; không khóa Quản lý hoạt động cuối (đếm với UPDLOCK, HOLDLOCK).</summary>
    public KetQua Khoa(int ma, string lyDo, byte[] pb)
        => throw new NotImplementedException("TODO [Quân - MH13] TaiKhoanBUS.Khoa");

    /// <summary>TODO [Quân - MH13] UC09.5: lý do bắt buộc; Khóa -> Hoạt động; ghi lịch sử MOKHOA.</summary>
    public KetQua MoKhoa(int ma, string lyDo, byte[] pb)
        => throw new NotImplementedException("TODO [Quân - MH13] TaiKhoanBUS.MoKhoa");
}
