using QLKS.BUS.TienIch;
using QLKS.DAL;

namespace QLKS.BUS;

/// <summary>Kiểm tra quyền (Bảng 3.53). Đã làm sẵn. Mọi phương thức nghiệp vụ gọi KiemTraQuyen() đầu tiên.</summary>
public class PhanQuyenBUS
{
    private readonly PhienLamViec _phien;
    private readonly PhanQuyenDAL _dal = new();

    public PhanQuyenBUS(PhienLamViec phien) => _phien = phien;

    /// <summary>Có phiên; tài khoản còn Hoạt động; vai trò hiện hành có quyền với mã chức năng.</summary>
    public bool KiemTraQuyen(string maChucNang)
        => _phien.DaDangNhap() && _dal.CoQuyen(_phien.MaTaiKhoan, maChucNang);

    /// <summary>Các mã chức năng của vai trò hiện hành, để giao diện ẩn menu không thuộc quyền.</summary>
    public List<string> LayDanhSachChucNang()
        => _phien.DaDangNhap() ? _dal.LayDanhSachChucNang(_phien.MaTaiKhoan) : new List<string>();
}
