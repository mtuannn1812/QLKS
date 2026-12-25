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

    /// <summary>UC09.1: tra cứu tài khoản theo AND, không chứa mật khẩu.</summary>
    public List<TaiKhoanDTO> TraCuu(string? ten, string? hoTen, int? maVaiTro, byte? trangThai)
    {
        if (!new PhanQuyenBUS(_phien).KiemTraQuyen("UC09.1")) return new List<TaiKhoanDTO>();
        return _dal.TraCuu(ten, hoTen, maVaiTro, trangThai);
    }

    /// <summary>Đọc một tài khoản để mở MH14 chế độ cập nhật (UC09.3). Không chứa mật khẩu.</summary>
    public TaiKhoanDTO? LayTheoMa(int ma)
    {
        if (!new PhanQuyenBUS(_phien).KiemTraQuyen("UC09.3")) return null;
        return _dal.LayTheoMa(ma);
    }

    /// <summary>UC09.2: tên không trùng, vai trò hợp lệ; tạo muối, băm PBKDF2-SHA256; lưu và ghi lịch sử TAO.</summary>
    public KetQua TaoTaiKhoan(TaiKhoanDTO tk, string matKhau)
    {
        // (1) Kiểm tra quyền
        if (!new PhanQuyenBUS(_phien).KiemTraQuyen("UC09.2"))
            return KetQua.Loi("Không có quyền tạo tài khoản.");

        // (2) Kiểm tra dữ liệu
        if (tk is null)
            return KetQua.Loi("Dữ liệu tài khoản không hợp lệ.");

        var ten = tk.TenDangNhap?.Trim() ?? "";
        var hoTen = tk.HoTen?.Trim() ?? "";
        if (string.IsNullOrEmpty(ten))
            return KetQua.Loi("Vui lòng nhập tên đăng nhập.", "TenDangNhap");
        if (ten.Length > 50)
            return KetQua.Loi("Tên đăng nhập tối đa 50 ký tự.", "TenDangNhap");
        if (ten.Any(c => char.IsWhiteSpace(c) || c > 127))
            return KetQua.Loi("Tên đăng nhập không được chứa dấu tiếng Việt hoặc khoảng trắng.", "TenDangNhap");
        if (string.IsNullOrEmpty(hoTen))
            return KetQua.Loi("Vui lòng nhập họ tên.", "HoTen");
        if (hoTen.Length > 100)
            return KetQua.Loi("Họ tên tối đa 100 ký tự.", "HoTen");
        if (tk.MaVaiTro is not (1 or 2))
            return KetQua.Loi("Vai trò không hợp lệ.", "MaVaiTro");
        if (string.IsNullOrEmpty(matKhau) || matKhau.Length < 6)
            return KetQua.Loi("Mật khẩu tối thiểu 6 ký tự.", "MatKhau");

        try
        {
            // (3) Mở giao dịch
            using var tx = DataProvider.MoGiaoDich();

            // (4) Kiểm tra trùng tên đăng nhập và lưu tài khoản (mật khẩu chỉ lưu hash + muối)
            if (_dal.LayThongTinXacThuc(ten) is not null)
                return KetQua.Loi($"Tên đăng nhập '{ten}' đã tồn tại. Vui lòng chọn tên khác.", "TenDangNhap");

            var muoi = MatKhauHelper.TaoMuoi();
            var hash = MatKhauHelper.Bam(matKhau, muoi);
            var dtoLuu = new TaiKhoanDTO
            {
                TenDangNhap = ten,
                HoTen = hoTen,
                MaVaiTro = tk.MaVaiTro,
            };
            int maMoi = _dal.Them(dtoLuu, hash, muoi, tx);

            // (5) Ghi lịch sử TAO (tuyệt đối không ghi mật khẩu)
            var tenVaiTro = dtoLuu.MaVaiTro == 1 ? "Quản lý" : "Lễ tân";
            _lichSu.GhiLichSuTaiKhoan(maMoi, "TAO", null, $"Tạo tài khoản {ten} ({hoTen}, vai trò: {tenVaiTro})", _phien.MaTaiKhoan, tx);

            // (6) Commit và (7) trả kết quả
            tx.Commit();
            return KetQua.Dung(maMoi, $"Đã tạo tài khoản '{ten}' thành công.");
        }
        catch (DbException ex) when (ex.Message.Contains("UQ_TAIKHOAN_TenDangNhap", StringComparison.OrdinalIgnoreCase)
            || ex.Message.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase))
        {
            return KetQua.Loi($"Tên đăng nhập '{ten}' đã tồn tại. Vui lòng chọn tên khác.", "TenDangNhap");
        }
        catch (DbException)
        {
            return KetQua.Loi("Không tạo được tài khoản, dữ liệu chưa thay đổi.");
        }
    }

    /// <summary>UC09.3: chỉ sửa họ tên, vai trò; không tự hạ quyền; giữ Quản lý cuối (RB04, RB43); kiểm tra PhienBan.</summary>
    public KetQua CapNhat(TaiKhoanDTO tk)
    {
        // (1) Kiểm tra quyền
        if (!new PhanQuyenBUS(_phien).KiemTraQuyen("UC09.3"))
            return KetQua.Loi("Không có quyền cập nhật tài khoản.");

        // (2) Kiểm tra dữ liệu
        if (tk is null || tk.MaTaiKhoan <= 0)
            return KetQua.Loi("Không xác định được tài khoản cần cập nhật.");

        var hoTen = tk.HoTen?.Trim() ?? "";
        if (string.IsNullOrEmpty(hoTen))
            return KetQua.Loi("Vui lòng nhập họ tên.", "HoTen");
        if (hoTen.Length > 100)
            return KetQua.Loi("Họ tên tối đa 100 ký tự.", "HoTen");
        if (tk.MaVaiTro is not (1 or 2))
            return KetQua.Loi("Vai trò không hợp lệ.", "MaVaiTro");
        if (tk.PhienBan is null || tk.PhienBan.Length == 0)
            return KetQua.Loi("Thiếu thông tin phiên bản dữ liệu. Vui lòng tải lại trang.");
        if (tk.MaTaiKhoan == _phien.MaTaiKhoan && tk.MaVaiTro != 1)
            return KetQua.Loi("Bạn không thể tự hạ quyền Quản lý của chính mình (QĐBS01).", "MaVaiTro");

        try
        {
            // (3) Mở giao dịch
            using var tx = DataProvider.MoGiaoDich();

            // (4) Đọc bản ghi hiện tại và kiểm tra ràng buộc Quản lý cuối cùng
            var cu = _dal.LayTheoMa(tk.MaTaiKhoan, tx);
            if (cu is null)
                return KetQua.Loi("Không tìm thấy tài khoản cần cập nhật.");

            if (cu.MaVaiTro == 1 && cu.TrangThai == 1 && tk.MaVaiTro != 1 && _dal.DemQuanLyHoatDong(tx) <= 1)
                return KetQua.Loi("Không thể hạ quyền Quản lý hoạt động cuối cùng của hệ thống (RB04).", "MaVaiTro");

            var dtoCapNhat = new TaiKhoanDTO
            {
                MaTaiKhoan = tk.MaTaiKhoan,
                HoTen = hoTen,
                MaVaiTro = tk.MaVaiTro,
                PhienBan = tk.PhienBan,
            };
            int soDong = _dal.CapNhat(dtoCapNhat, tx);
            if (soDong == 0)
                return KetQua.Loi("Dữ liệu tài khoản vừa bị người khác thay đổi. Vui lòng tải lại trước khi lưu.");

            // (5) Ghi lịch sử CAPNHAT
            var vaiTroCu = cu.MaVaiTro == 1 ? "Quản lý" : "Lễ tân";
            var vaiTroMoi = dtoCapNhat.MaVaiTro == 1 ? "Quản lý" : "Lễ tân";
            _lichSu.GhiLichSuTaiKhoan(
                tk.MaTaiKhoan,
                "CAPNHAT",
                null,
                $"Họ tên: '{cu.HoTen}' -> '{hoTen}'; Vai trò: {vaiTroCu} -> {vaiTroMoi}",
                _phien.MaTaiKhoan,
                tx);

            // (6) Commit và (7) trả kết quả
            tx.Commit();
            return KetQua.Dung(tk.MaTaiKhoan, $"Đã cập nhật tài khoản '{cu.TenDangNhap}' thành công.");
        }
        catch (DbException)
        {
            return KetQua.Loi("Không cập nhật được tài khoản, dữ liệu chưa thay đổi.");
        }
    }

    /// <summary>UC09.4: lý do bắt buộc; không tự khóa; không khóa Quản lý hoạt động cuối (đếm với UPDLOCK, HOLDLOCK).</summary>
    public KetQua Khoa(int ma, string lyDo, byte[] pb)
    {
        // (1) Kiểm tra quyền
        if (!new PhanQuyenBUS(_phien).KiemTraQuyen("UC09.4"))
            return KetQua.Loi("Không có quyền khóa tài khoản.");

        // (2) Kiểm tra dữ liệu
        var lyDoSach = lyDo?.Trim() ?? "";
        if (string.IsNullOrEmpty(lyDoSach) || lyDoSach.Length > 200)
            return KetQua.Loi("Lý do khóa tài khoản bắt buộc, tối đa 200 ký tự.", "LyDo");
        if (pb is null || pb.Length == 0)
            return KetQua.Loi("Thiếu thông tin phiên bản dữ liệu. Vui lòng tải lại trang.");
        if (ma == _phien.MaTaiKhoan)
            return KetQua.Loi("Bạn không thể tự khóa tài khoản đang đăng nhập của chính mình (QĐBS01).");

        try
        {
            // (3) Mở giao dịch
            using var tx = DataProvider.MoGiaoDich();

            // (4) Đọc bản ghi hiện tại và bảo vệ Quản lý hoạt động cuối
            var cu = _dal.LayTheoMa(ma, tx);
            if (cu is null)
                return KetQua.Loi("Không tìm thấy tài khoản cần khóa.");
            if (cu.TrangThai != 1)
                return KetQua.Loi($"Tài khoản '{cu.TenDangNhap}' không còn ở trạng thái Hoạt động. Vui lòng tải lại danh sách.");
            if (cu.MaVaiTro == 1 && _dal.DemQuanLyHoatDong(tx) <= 1)
                return KetQua.Loi("Không thể khóa Quản lý hoạt động cuối cùng của hệ thống (RB04).");

            int soDong = _dal.CapNhatTrangThai(ma, 1, 0, pb, tx);
            if (soDong == 0)
                return KetQua.Loi("Dữ liệu tài khoản vừa bị người khác thay đổi. Vui lòng tải lại danh sách.");

            // (5) Ghi lịch sử KHOA
            _lichSu.GhiLichSuTaiKhoan(ma, "KHOA", lyDoSach, $"Khóa tài khoản '{cu.TenDangNhap}'", _phien.MaTaiKhoan, tx);

            // (6) Commit và (7) trả kết quả
            tx.Commit();
            return KetQua.Dung(ma, $"Đã khóa tài khoản '{cu.TenDangNhap}'.");
        }
        catch (DbException)
        {
            return KetQua.Loi("Không khóa được tài khoản, dữ liệu chưa thay đổi.");
        }
    }

    /// <summary>UC09.5: lý do bắt buộc; Khóa -> Hoạt động; ghi lịch sử MOKHOA.</summary>
    public KetQua MoKhoa(int ma, string lyDo, byte[] pb)
    {
        // (1) Kiểm tra quyền
        if (!new PhanQuyenBUS(_phien).KiemTraQuyen("UC09.5"))
            return KetQua.Loi("Không có quyền mở khóa tài khoản.");

        // (2) Kiểm tra dữ liệu
        var lyDoSach = lyDo?.Trim() ?? "";
        if (string.IsNullOrEmpty(lyDoSach) || lyDoSach.Length > 200)
            return KetQua.Loi("Lý do mở khóa tài khoản bắt buộc, tối đa 200 ký tự.", "LyDo");
        if (pb is null || pb.Length == 0)
            return KetQua.Loi("Thiếu thông tin phiên bản dữ liệu. Vui lòng tải lại trang.");

        try
        {
            // (3) Mở giao dịch
            using var tx = DataProvider.MoGiaoDich();

            // (4) Đọc bản ghi hiện tại và chuyển trạng thái 0 -> 1
            var cu = _dal.LayTheoMa(ma, tx);
            if (cu is null)
                return KetQua.Loi("Không tìm thấy tài khoản cần mở khóa.");
            if (cu.TrangThai != 0)
                return KetQua.Loi($"Tài khoản '{cu.TenDangNhap}' không ở trạng thái Khóa. Vui lòng tải lại danh sách.");

            int soDong = _dal.CapNhatTrangThai(ma, 0, 1, pb, tx);
            if (soDong == 0)
                return KetQua.Loi("Dữ liệu tài khoản vừa bị người khác thay đổi. Vui lòng tải lại danh sách.");

            // (5) Ghi lịch sử MOKHOA
            _lichSu.GhiLichSuTaiKhoan(ma, "MOKHOA", lyDoSach, $"Mở khóa tài khoản '{cu.TenDangNhap}'", _phien.MaTaiKhoan, tx);

            // (6) Commit và (7) trả kết quả
            tx.Commit();
            return KetQua.Dung(ma, $"Đã mở khóa tài khoản '{cu.TenDangNhap}'.");
        }
        catch (DbException)
        {
            return KetQua.Loi("Không mở khóa được tài khoản, dữ liệu chưa thay đổi.");
        }
    }
}
