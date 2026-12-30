using QLKS.BUS.TienIch;
using QLKS.DTO;

namespace QLKS.Web.Models;

/// <summary>
/// Tên, địa chỉ, điện thoại khách sạn in ở đầu hóa đơn, đọc từ mục "KhachSan" trong appsettings.json.
/// Mục nào để trống thì không in mục đó.
/// </summary>
public sealed class ThongTinKhachSan
{
    public string Ten { get; init; } = "";
    public string DiaChi { get; init; } = "";
    public string DienThoai { get; init; } = "";
}

public sealed class XemHoaDonView
{
    public HoaDonDTO HoaDon { get; init; } = new();
    public ThongTinKhachSan KhachSan { get; init; } = new();
    public string TienBangChu => SoTienBangChu.Doc(HoaDon.TriGia);
}

public sealed class DanhSachHoaDonView
{
    public string SoHoaDon { get; init; } = "";
    public string KhachHang { get; init; } = "";
    public string TuNgay { get; init; } = "";
    public string DenNgay { get; init; } = "";
    public TrangHoaDonDTO KetQua { get; init; } = new();
}
