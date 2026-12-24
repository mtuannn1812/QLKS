namespace QLKS.DTO;

/// <summary>Bảng PHIEUTHUE (mục 3.2.4.4) kèm danh sách khách.</summary>
public class PhieuThueDTO
{
    public int MaPhieuThue { get; set; }
    public int MaPhong { get; set; }
    /// <summary>Chỉ hiển thị (PHONG.TenPhong).</summary>
    public string? TenPhong { get; set; }
    public DateTime NgayBatDauThue { get; set; }
    /// <summary>1 Đang thuê; 2 Đã thanh toán; 3 Đã hủy.</summary>
    public byte TrangThai { get; set; } = 1;
    public int MaNguoiLap { get; set; }
    public string? TenNguoiLap { get; set; }
    public DateTime NgayLap { get; set; }
    /// <summary>rowversion, dùng cho cập nhật có điều kiện.</summary>
    public byte[]? PhienBan { get; set; }
    public List<KhachLuuTruDTO> DanhSachKhach { get; set; } = new();

    /// <summary>Số phiếu hiển thị, ví dụ PT000012.</summary>
    public string SoPhieu => $"PT{MaPhieuThue:D6}";
}
