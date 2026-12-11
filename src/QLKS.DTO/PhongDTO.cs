namespace QLKS.DTO;

/// <summary>Bảng PHONG (mục 3.2.4.2). Thuộc tính có ghi chú "chỉ hiển thị" được DAL nạp bằng phép kết bảng.</summary>
public class PhongDTO
{
    public int MaPhong { get; set; }
    public string TenPhong { get; set; } = "";
    public int MaLoaiPhong { get; set; }
    /// <summary>Chỉ hiển thị (LOAIPHONG.TenLoaiPhong).</summary>
    public string? TenLoaiPhong { get; set; }
    /// <summary>Chỉ hiển thị (LOAIPHONG.DonGia hiện hành).</summary>
    public decimal? DonGia { get; set; }
    public string? GhiChu { get; set; }
    /// <summary>0 Trống; 1 Đã thuê.</summary>
    public byte TinhTrang { get; set; }
}
