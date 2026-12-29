namespace QLKS.DTO;

/// <summary>Bảng HOADON (mục 3.2.4.6) kèm các dòng chi tiết.</summary>
public class HoaDonDTO
{
    public int MaHoaDon { get; set; }
    public string KhachHangCoQuan { get; set; } = "";
    public string DiaChi { get; set; } = "";
    public DateTime NgayLap { get; set; }
    public decimal TriGia { get; set; }
    public int MaNguoiLap { get; set; }
    /// <summary>Chỉ hiển thị (TAIKHOAN.HoTen).</summary>
    public string? TenNguoiLap { get; set; }
    public List<CTHoaDonDTO> ChiTiet { get; set; } = new();

    /// <summary>Số hóa đơn hiển thị, ví dụ HD000001.</summary>
    public string SoHoaDon => $"HD{MaHoaDon:D6}";
}
