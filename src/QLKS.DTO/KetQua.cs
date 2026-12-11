namespace QLKS.DTO;

/// <summary>
/// Kết quả trả về từ BUS cho GUI (mục 3.1.5 - Thông báo và lỗi).
/// Dùng: return KetQua.Dung(maPhieu);  hoặc  return KetQua.Loi("Tên phòng đã tồn tại", "TenPhong");
/// </summary>
public class KetQua
{
    public bool ThanhCong { get; init; }
    public string ThongBao { get; init; } = "";
    /// <summary>Tên trường bị lỗi để GUI đặt con trỏ / tô đỏ, có thể null.</summary>
    public string? TruongLoi { get; init; }
    public object? DuLieu { get; init; }

    public static KetQua Dung(object? duLieu = null, string thongBao = "Thao tác thành công.")
        => new() { ThanhCong = true, DuLieu = duLieu, ThongBao = thongBao };

    public static KetQua Loi(string thongBao, string? truongLoi = null)
        => new() { ThanhCong = false, ThongBao = thongBao, TruongLoi = truongLoi };
}
