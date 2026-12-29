namespace QLKS.DTO;

/// <summary>Tiêu chí tìm lại hóa đơn đã lập. Trường để null là không lọc.</summary>
public class TieuChiHoaDonDTO
{
    public int? MaHoaDon { get; set; }
    public string? KhachHang { get; set; }
    public DateTime? TuNgay { get; set; }
    public DateTime? DenNgay { get; set; }
}

/// <summary>Một trang kết quả tìm hóa đơn. Hóa đơn trong danh sách không kèm dòng chi tiết.</summary>
public class TrangHoaDonDTO
{
    public List<HoaDonDTO> DanhSach { get; init; } = new();
    public int TongSo { get; init; }
    public int Trang { get; init; } = 1;
    public int SoTrang { get; init; } = 1;
}
