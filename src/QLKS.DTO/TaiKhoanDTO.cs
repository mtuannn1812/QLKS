namespace QLKS.DTO;

/// <summary>Bảng TAIKHOAN (mục 3.2.4.13). Cố ý KHÔNG có thuộc tính mật khẩu (BMBS01, RB38).</summary>
public class TaiKhoanDTO
{
    public int MaTaiKhoan { get; set; }
    public string TenDangNhap { get; set; } = "";
    public string HoTen { get; set; } = "";
    /// <summary>1 Quản lý; 2 Lễ tân.</summary>
    public int MaVaiTro { get; set; }
    /// <summary>Chỉ hiển thị (VAITRO.TenVaiTro).</summary>
    public string? TenVaiTro { get; set; }
    /// <summary>1 Hoạt động; 0 Khóa.</summary>
    public byte TrangThai { get; set; } = 1;
    public byte[]? PhienBan { get; set; }
}
