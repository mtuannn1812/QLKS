using System.Data;
using System.Data.Common;
using QLKS.BUS.TienIch;
using QLKS.DAL;
using QLKS.DTO;

namespace QLKS.BUS;

public sealed record LichSuPhieu(string HanhDong, string? LyDo, string NoiDung,
    DateTime ThoiDiem, string NguoiThucHien);

/// <summary>Một trang của danh sách phiếu, kèm tổng số phiếu khớp tiêu chí.</summary>
public sealed record TrangPhieu(List<PhieuThueDTO> DanhSach, int TongSo, int Trang, int SoTrang)
{
    public static TrangPhieu Rong => new(new(), 0, 1, 1);
}

/// <summary>Vòng đời phiếu thuê (UC02, UC10.1–UC10.4).</summary>
public class PhieuThueBUS
{
    private const byte PhongTrong = 0;
    private const byte PhongDaThue = 1;
    private const byte DangThue = 1;
    private const byte DaHuy = 3;
    private const int SoPhieuMoiTrang = 50;
    private const string LoiXungDot = "Phiếu đã thay đổi hoặc đã thanh toán. Vui lòng tải lại.";

    private readonly PhienLamViec _phien;
    private readonly PhanQuyenBUS _quyen;
    private readonly PhieuThueDAL _phieu = new();
    private readonly PhongDAL _phong = new();
    private readonly KhachLuuTruDAL _khach = new();
    private readonly LoaiKhachDAL _loaiKhach = new();
    private readonly ThamSoDAL _thamSo = new();
    private readonly LichSuDAL _lichSu = new();

    public PhieuThueBUS(PhienLamViec phien)
    {
        _phien = phien;
        _quyen = new PhanQuyenBUS(phien);
    }

    public List<PhongDTO> LayPhongTrong()
        => _quyen.KiemTraQuyen("UC02") ? _phong.LayPhongTrong() : new();

    public List<PhongDTO> LayPhongTraCuu()
        => _quyen.KiemTraQuyen("UC10.1") ? _phieu.LayPhongTraCuu() : new();

    public List<LoaiKhachDTO> LayLoaiKhachDangApDung(bool capNhat)
        => _quyen.KiemTraQuyen(capNhat ? "UC10.2" : "UC02") ? _loaiKhach.LayDangApDung() : new();

    public decimal? LayGioiHanKhach(bool capNhat)
        => _quyen.KiemTraQuyen(capNhat ? "UC10.2" : "UC02") ? SoKhachToiDa() : null;

    public KetQua KiemTraPhieu(PhieuThueDTO p)
    {
        if (p.MaPhong <= 0) return KetQua.Loi("Hãy chọn phòng.", nameof(p.MaPhong));
        if (p.NgayBatDauThue == default || p.NgayBatDauThue.Date > DateTime.Today)
            return KetQua.Loi("Ngày bắt đầu phải hợp lệ và không sau hôm nay.", nameof(p.NgayBatDauThue));
        return KiemTraDanhSachKhach(p.DanhSachKhach);
    }

    public KetQua LapPhieuThue(PhieuThueDTO p)
    {
        if (!_quyen.KiemTraQuyen("UC02")) return LoiQuyen();
        var kiemTra = KiemTraPhieu(p);
        if (!kiemTra.ThanhCong) return kiemTra;

        try
        {
            using var tx = DataProvider.MoGiaoDich();
            if (p.DanhSachKhach.Count > SoKhachToiDa(tx))
                return KetQua.Loi("Số khách vượt giới hạn đang áp dụng.", nameof(p.DanhSachKhach));
            if (!LoaiKhachHopLe(p.DanhSachKhach, tx))
                return KetQua.Loi("Có loại khách không còn áp dụng.", nameof(p.DanhSachKhach));
            if (_phong.CapNhatTinhTrang(new() { p.MaPhong }, PhongTrong, PhongDaThue, tx) != 1)
                return KetQua.Loi("Phòng không còn trống. Hãy chọn phòng khác.", nameof(p.MaPhong));
            if (!_phieu.LoaiPhongConApDung(p.MaPhong, tx))
                return KetQua.Loi("Loại phòng đã ngừng áp dụng. Hãy chọn phòng khác.", nameof(p.MaPhong));

            p.MaNguoiLap = _phien.MaTaiKhoan;
            var ma = _phieu.Them(p, tx);
            _khach.ThemDanhSach(ma, p.DanhSachKhach, tx);
            _lichSu.GhiLichSuPhieu(ma, "TAO", null, $"Lập phiếu thuê với {p.DanhSachKhach.Count} khách.",
                _phien.MaTaiKhoan, tx);
            tx.Commit();
            return KetQua.Dung(ma, $"Đã lập phiếu thuê PT{ma:D6}.");
        }
        catch (DbException)
        {
            return KetQua.Loi("Không lưu được phiếu. Vui lòng tải lại dữ liệu và thử lại.");
        }
    }

    /// <summary>Đọc hết phiếu khớp tiêu chí, chỉ dùng khi chắc chắn ít phiếu, ví dụ phiếu đang thuê (mỗi phòng một phiếu).</summary>
    public List<PhieuThueDTO> TraCuu(TieuChiPhieuDTO tc)
    {
        if (!_quyen.KiemTraQuyen("UC10.1")) return new();
        KiemTraKhoangNgay(tc);
        return _phieu.TraCuu(tc);
    }

    /// <summary>Đọc một trang của danh sách phiếu. Số trang ngoài phạm vi được đưa về trang gần nhất.</summary>
    public TrangPhieu TraCuu(TieuChiPhieuDTO tc, int trang)
    {
        if (!_quyen.KiemTraQuyen("UC10.1")) return TrangPhieu.Rong;
        KiemTraKhoangNgay(tc);

        List<PhieuThueDTO>? ds = null;
        if (trang <= 1)
        {
            ds = _phieu.TraCuu(tc, 0, SoPhieuMoiTrang);
            // Trang 1 chưa đầy là đã đọc hết, biết ngay tổng số. Bớt được một lần dò tên khách, việc lâu nhất của trang này.
            if (ds.Count < SoPhieuMoiTrang) return new(ds, ds.Count, 1, 1);
        }

        var tongSo = _phieu.DemTraCuu(tc);
        if (tongSo == 0) return TrangPhieu.Rong;
        (trang, var soTrang) = ChiaTrang(tongSo, trang);
        if (ds is null)
        {
            var (boQua, soDong, tuCuoi) = ViTriDoc(tongSo, trang);
            ds = _phieu.TraCuu(tc, boQua, soDong, tuCuoi);
        }
        return new(ds, tongSo, trang, soTrang);
    }

    /// <summary>Tính tổng số trang và đưa số trang ngoài phạm vi về trang gần nhất.</summary>
    public static (int Trang, int SoTrang) ChiaTrang(int tongSo, int trang)
    {
        var soTrang = Math.Max(1, (int)Math.Ceiling(tongSo / (double)SoPhieuMoiTrang));
        return (Math.Clamp(trang, 1, soTrang), soTrang);
    }

    /// <summary>
    /// Chỗ bắt đầu đọc một trang. Trang ở nửa sau được đọc ngược từ phiếu cuối lên,
    /// để SQL Server không phải đi qua hàng chục nghìn phiếu đứng trước nó.
    /// </summary>
    public static (int BoQua, int SoDong, bool TuCuoi) ViTriDoc(int tongSo, int trang)
    {
        var dungTruoc = (trang - 1) * SoPhieuMoiTrang;
        var soDong = Math.Min(SoPhieuMoiTrang, tongSo - dungTruoc);
        var dungSau = tongSo - dungTruoc - soDong;
        return dungSau < dungTruoc ? (dungSau, soDong, true) : (dungTruoc, soDong, false);
    }

    public PhieuThueDTO? LayChiTiet(int ma)
        => _quyen.KiemTraQuyen("UC10.1") ? LayPhieuVaKhach(ma) : null;

    public PhieuThueDTO? LayPhieuCapNhat(int ma)
        => _quyen.KiemTraQuyen("UC10.2") ? LayPhieuVaKhach(ma) : null;

    public PhieuThueDTO? LayPhieuXacNhan(int ma, bool khoiPhuc)
        => _quyen.KiemTraQuyen(khoiPhuc ? "UC10.4" : "UC10.3") ? _phieu.LayTheoMa(ma) : null;

    public List<LichSuPhieu> LayLichSuPhieu(int ma)
    {
        if (!_quyen.KiemTraQuyen("UC10.1")) return new();
        return _lichSu.LayLichSuPhieu(ma).Rows.Cast<DataRow>().Select(r => new LichSuPhieu(
            r.Field<string>("HanhDong")!, r.Field<string>("LyDo"), r.Field<string>("NoiDungThayDoi")!,
            r.Field<DateTime>("ThoiDiem"), r.Field<string>("NguoiThucHien")!)).ToList();
    }

    public KetQua CapNhatKhach(PhieuThueDTO p)
    {
        if (!_quyen.KiemTraQuyen("UC10.2")) return LoiQuyen();
        if (p.MaPhieuThue <= 0 || p.PhienBan is not { Length: 8 }) return KetQua.Loi(LoiXungDot);
        var kiemTra = KiemTraDanhSachKhach(p.DanhSachKhach);
        if (!kiemTra.ThanhCong) return kiemTra;

        try
        {
            using var tx = DataProvider.MoGiaoDich();
            // Ghi giữ khóa trên phiếu đến khi Commit và tăng rowversion cho danh sách khách mới.
            if (!_phieu.CapNhatTrangThai(p.MaPhieuThue, DangThue, DangThue, p.PhienBan, tx))
                return KetQua.Loi(LoiXungDot);

            var cu = _khach.LayTheoPhieu(p.MaPhieuThue, tx);
            if (p.DanhSachKhach.Count > Math.Max(SoKhachToiDa(tx), cu.Count))
                return KetQua.Loi("Số khách vượt giới hạn áp dụng cho phiếu này.", nameof(p.DanhSachKhach));
            var soDongCu = p.DanhSachKhach.Where(k => k.STT != 0).Select(k => k.STT).ToList();
            if (soDongCu.Count != soDongCu.Distinct().Count() || soDongCu.Any(stt => cu.All(k => k.STT != stt)))
                return KetQua.Loi("Danh sách khách không còn phù hợp. Vui lòng tải lại phiếu.");
            if (!LoaiKhachHopLe(p.DanhSachKhach, tx, cu))
                return KetQua.Loi("Khách mới hoặc đổi loại khách phải dùng loại đang áp dụng.", nameof(p.DanhSachKhach));

            _khach.XoaTheoPhieu(p.MaPhieuThue, tx);
            _khach.ThemDanhSach(p.MaPhieuThue, p.DanhSachKhach, tx);
            var noiDung = $"Trước khi sửa: {MoTaKhach(cu)}\nSau khi sửa: {MoTaKhach(p.DanhSachKhach)}";
            _lichSu.GhiLichSuPhieu(p.MaPhieuThue, "CAPNHAT", null, noiDung, _phien.MaTaiKhoan, tx);
            tx.Commit();
            return KetQua.Dung(p.MaPhieuThue, "Đã cập nhật danh sách khách.");
        }
        catch (DbException)
        {
            return KetQua.Loi("Không cập nhật được danh sách khách. Vui lòng tải lại và thử lại.");
        }
    }

    public KetQua HuyPhieu(int ma, string lyDo, byte[] pb, bool xn)
    {
        if (!_quyen.KiemTraQuyen("UC10.3")) return LoiQuyen();
        if (!xn) return KetQua.Loi("Hãy xác nhận phiếu lập sai và chưa có khoản lưu trú cần thu.", "XacNhan");
        return DoiTrangThaiPhieu(ma, lyDo, pb, khoiPhuc: false);
    }

    public KetQua KhoiPhucPhieu(int ma, string lyDo, byte[] pb)
    {
        if (!_quyen.KiemTraQuyen("UC10.4")) return LoiQuyen();
        return DoiTrangThaiPhieu(ma, lyDo, pb, khoiPhuc: true);
    }

    private KetQua DoiTrangThaiPhieu(int ma, string? lyDo, byte[]? pb, bool khoiPhuc)
    {
        if (string.IsNullOrWhiteSpace(lyDo) || lyDo.Trim().Length > 200)
            return KetQua.Loi("Nhập lý do từ 1 đến 200 ký tự.", "LyDo");
        if (ma <= 0 || pb is not { Length: 8 }) return KetQua.Loi(LoiXungDot);
        var tu = khoiPhuc ? DaHuy : DangThue;
        var den = khoiPhuc ? DangThue : DaHuy;
        var phongTu = khoiPhuc ? PhongTrong : PhongDaThue;
        var phongDen = khoiPhuc ? PhongDaThue : PhongTrong;
        var thaoTac = khoiPhuc ? "khôi phục" : "hủy";

        try
        {
            using var tx = DataProvider.MoGiaoDich();
            var p = _phieu.LayTheoMa(ma, tx);
            if (p is null || p.TrangThai != tu || p.PhienBan is null || !p.PhienBan.SequenceEqual(pb))
                return KetQua.Loi(LoiXungDot);

            // Khôi phục giữ phòng trước khi kích hoạt phiếu để chỉ mục một phiếu đang thuê được bảo toàn.
            if (khoiPhuc && _phong.CapNhatTinhTrang(new() { p.MaPhong }, phongTu, phongDen, tx) != 1)
                return KetQua.Loi("Phòng không còn trống nên không thể khôi phục phiếu.");
            if (!_phieu.CapNhatTrangThai(ma, tu, den, pb, tx)) return KetQua.Loi(LoiXungDot);

            if (khoiPhuc)
            {
                p.DanhSachKhach = _khach.LayTheoPhieu(ma, tx);
                if (!KiemTraPhieu(p).ThanhCong || p.DanhSachKhach.Count > SoKhachToiDa(tx)
                    || !LoaiKhachHopLe(p.DanhSachKhach, tx) || !_phieu.LoaiPhongConApDung(p.MaPhong, tx))
                    return KetQua.Loi("Phiếu không còn đáp ứng quy định hiện hành. Hãy lập phiếu mới.");
            }
            else if (_phong.CapNhatTinhTrang(new() { p.MaPhong }, phongTu, phongDen, tx) != 1)
            {
                return KetQua.Loi("Tình trạng phòng đã đổi. Vui lòng tải lại.");
            }

            _lichSu.GhiLichSuPhieu(ma, khoiPhuc ? "KHOIPHUC" : "HUY", lyDo.Trim(),
                khoiPhuc ? "Khôi phục phiếu của lần lưu trú ban đầu." : "Hủy phiếu lập sai, chưa có khoản lưu trú cần thu.",
                _phien.MaTaiKhoan, tx);
            tx.Commit();
            return KetQua.Dung(ma, $"Đã {thaoTac} phiếu {p.SoPhieu}.");
        }
        catch (DbException)
        {
            return KetQua.Loi($"Không {thaoTac} được phiếu. Vui lòng tải lại và thử lại.");
        }
    }

    private PhieuThueDTO? LayPhieuVaKhach(int ma)
    {
        using var tx = DataProvider.MoGiaoDich();
        var p = _phieu.LayTheoMaKhoaDoc(ma, tx);
        if (p is not null) p.DanhSachKhach = _khach.LayTheoPhieu(ma, tx);
        tx.Commit();
        return p;
    }

    private decimal SoKhachToiDa(GiaoDich? tx = null) => _thamSo.LayGiaTri("SoKhachToiDa", tx);

    private bool LoaiKhachHopLe(List<KhachLuuTruDTO> danhSach, GiaoDich tx, List<KhachLuuTruDTO>? cu = null)
    {
        var conApDung = new Dictionary<int, bool>();
        foreach (var khach in danhSach)
        {
            if (cu?.Any(k => k.STT == khach.STT && k.MaLoaiKhach == khach.MaLoaiKhach) == true)
                continue;
            if (!conApDung.TryGetValue(khach.MaLoaiKhach, out var hopLe))
                conApDung[khach.MaLoaiKhach] = hopLe = _khach.LoaiConApDung(khach.MaLoaiKhach, tx);
            if (!hopLe) return false;
        }
        return true;
    }

    private static KetQua KiemTraDanhSachKhach(List<KhachLuuTruDTO>? danhSach)
    {
        const string truong = nameof(PhieuThueDTO.DanhSachKhach);
        if (danhSach is null || danhSach.Count == 0) return KetQua.Loi("Phiếu phải có ít nhất một khách.", truong);
        var daCo = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var k in danhSach)
        {
            k.TenKhach = k.TenKhach?.Trim() ?? "";
            k.CMND = k.CMND?.Trim() ?? "";
            k.DiaChi = k.DiaChi?.Trim() ?? "";
            if (k.MaLoaiKhach <= 0 || k.TenKhach.Length is 0 or > 100 || k.DiaChi.Length is 0 or > 255)
                return KetQua.Loi("Nhập đủ thông tin khách. Tên tối đa 100 và địa chỉ tối đa 255 ký tự.", truong);
            if (k.CMND.Length is 0 or > 20 || k.CMND.Any(c => !char.IsAsciiLetterOrDigit(c)))
                return KetQua.Loi("Số CMND hoặc hộ chiếu gồm từ 1 đến 20 chữ số hoặc chữ cái không dấu.", truong);
            if (!daCo.Add(k.CMND)) return KetQua.Loi("CMND bị trùng trong phiếu thuê.", truong);
        }
        return KetQua.Dung();
    }

    private static void KiemTraKhoangNgay(TieuChiPhieuDTO tc)
    {
        if (tc.TuNgay?.Date > tc.DenNgay?.Date)
            throw new ArgumentException("Từ ngày phải trước hoặc bằng đến ngày.", nameof(tc));
    }

    private static string MoTaKhach(List<KhachLuuTruDTO> khach)
        => string.Join(" | ", khach.Select(k => $"{k.TenKhach}, CMND {k.CMND}, loại {k.MaLoaiKhach}, {k.DiaChi}"));

    private static KetQua LoiQuyen() => KetQua.Loi("Không có quyền thực hiện chức năng.");
}
