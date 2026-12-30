using System.Globalization;
using QLKS.BUS;
using QLKS.DTO;

namespace QLKS.Web.Models;

public sealed class PhieuThueForm
{
    public PhieuThueDTO Phieu { get; init; } = new();
    public List<PhongDTO> PhongTrong { get; init; } = new();
    public List<LoaiKhachDTO> LoaiKhach { get; init; } = new();
    public Dictionary<int, KhachLuuTruDTO> KhachGoc { get; init; } = new();
    public decimal? GioiHan { get; init; }
    public string PhienBan { get; init; } = "";
    public string NgayBatDauNhap { get; init; } = "";
    public bool CapNhat => Phieu.MaPhieuThue > 0;
}

public sealed class DanhSachPhieuView
{
    public TieuChiPhieuDTO TieuChi { get; init; } = new();
    public string TuNgayNhap { get; init; } = "";
    public string DenNgayNhap { get; init; } = "";
    public List<PhongDTO> Phong { get; init; } = new();
    public TrangPhieu KetQua { get; init; } = TrangPhieu.Rong;
    public PhieuThueDTO? ChiTiet { get; init; }
    /// <summary>Hóa đơn của phiếu đang xem, null khi phiếu chưa thanh toán.</summary>
    public HoaDonDTO? HoaDon { get; init; }
    public List<LichSuPhieu> LichSu { get; init; } = new();
    public bool DaTraCuu { get; init; }
    public bool DuocSua { get; init; }
    public bool DuocHuy { get; init; }
    public bool DuocKhoiPhuc { get; init; }
    public bool DuocThanhToan { get; init; }

    public static string CmndRutGon(string cmnd) => cmnd.Length <= 3
        ? new string('•', cmnd.Length)
        : new string('•', cmnd.Length - 3) + cmnd[^3..];

    public static string TenTrangThai(byte trangThai) => trangThai switch
    {
        1 => "Đang thuê",
        2 => "Đã thanh toán",
        3 => "Đã hủy",
        _ => "Chưa xác định"
    };

    public static string TenThaoTac(string hanhDong) => hanhDong switch
    {
        "TAO" => "Tạo phiếu",
        "CAPNHAT" => "Cập nhật khách",
        "HUY" => "Hủy phiếu",
        "KHOIPHUC" => "Khôi phục phiếu",
        "THANHTOAN" => "Thanh toán",
        _ => hanhDong
    };
}

public sealed class XacNhanPhieuView
{
    public PhieuThueDTO Phieu { get; init; } = new();
    public string PhienBan { get; init; } = "";
    public string? LyDo { get; init; }
    public bool XacNhan { get; init; }
    public bool KhoiPhuc { get; init; }
    public string TieuDe => KhoiPhuc ? "Khôi phục phiếu thuê" : "Hủy phiếu thuê";
}

public sealed record NgayNhapView(string Ten, string Id, string GiaTri, string Nhan,
    bool BatBuoc = false, string? NgayToiDa = null)
{
    public static string DinhDang(DateTime? ngay, string? giaTriNhap = null)
        => ngay?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? giaTriNhap?.Trim() ?? "";
}
