namespace QLKS.DTO;

/// <summary>Tiêu chí tra cứu phiếu thuê (UC10.1). Trường để null là không lọc.</summary>
public class TieuChiPhieuDTO
{
    public string? SoPhieu { get; set; }
    public int? MaPhong { get; set; }
    public string? TenKhach { get; set; }
    public byte? TrangThai { get; set; }
    public DateTime? TuNgay { get; set; }
    public DateTime? DenNgay { get; set; }
}
