namespace QLKS.DTO;

/// <summary>Bảng KHACHLUUTRU (mục 3.2.4.5).</summary>
public class KhachLuuTruDTO
{
    public int STT { get; set; }
    public string TenKhach { get; set; } = "";
    public int MaLoaiKhach { get; set; }
    /// <summary>Chỉ hiển thị (LOAIKHACH.TenLoaiKhach).</summary>
    public string? TenLoaiKhach { get; set; }
    public string CMND { get; set; } = "";
    public string DiaChi { get; set; } = "";
}
