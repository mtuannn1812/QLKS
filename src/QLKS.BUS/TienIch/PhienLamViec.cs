namespace QLKS.BUS.TienIch;

/// <summary>
/// Thông tin phiên của người đang dùng (mục 3.1.5 - Phiên làm việc).
/// Bản WinForms dùng lớp tĩnh; bản web có nhiều người dùng cùng lúc nên mỗi yêu cầu HTTP
/// tạo một đối tượng PhienLamViec từ cookie đăng nhập, rồi truyền vào constructor của lớp BUS.
/// Phiên không được lưu vào CSDL.
/// </summary>
public sealed class PhienLamViec
{
    public int MaTaiKhoan { get; }
    public string HoTen { get; }
    public int MaVaiTro { get; }

    public PhienLamViec(int maTaiKhoan, string hoTen, int maVaiTro)
    {
        MaTaiKhoan = maTaiKhoan;
        HoTen = hoTen;
        MaVaiTro = maVaiTro;
    }

    public bool DaDangNhap() => MaTaiKhoan > 0;

    public string TenVaiTro => MaVaiTro == 1 ? "Quản lý" : "Lễ tân";

    /// <summary>Phiên rỗng, dùng cho trang chưa đăng nhập.</summary>
    public static PhienLamViec ChuaDangNhap { get; } = new(0, "", 0);
}
