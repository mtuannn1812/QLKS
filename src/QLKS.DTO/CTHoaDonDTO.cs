namespace QLKS.DTO;

/// <summary>Bảng CTHOADON (mục 3.2.4.7). Giá trị đơn giá, tỷ lệ, hệ số được chốt tại lúc thanh toán (XN02).</summary>
public class CTHoaDonDTO
{
    public int MaPhieuThue { get; set; }
    /// <summary>Chỉ hiển thị.</summary>
    public int MaPhong { get; set; }
    /// <summary>Chỉ hiển thị.</summary>
    public string? TenPhong { get; set; }
    public int MaLoaiPhong { get; set; }
    /// <summary>Chỉ hiển thị.</summary>
    public DateTime NgayBatDauThue { get; set; }
    public int SoNgayThue { get; set; }
    public int SoKhach { get; set; }
    /// <summary>Chỉ hiển thị: phiếu có ít nhất một khách thuộc loại ApDungHeSo = 1.</summary>
    public bool CoKhachNuocNgoai { get; set; }
    public decimal DonGia { get; set; }
    public decimal TyLePhuThu { get; set; }
    public decimal HeSoKhachNuocNgoai { get; set; } = 1m;
    public decimal ThanhTien { get; set; }
}
