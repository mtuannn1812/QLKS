using System.Data;

namespace QLKS.DAL;

/// <summary>Bảng PHANQUYEN. Đã làm sẵn.</summary>
public class PhanQuyenDAL
{
    /// <summary>
    /// Đọc lại TAIKHOAN mỗi lần (mục 3.1.5 - Phân quyền): tài khoản bị khóa hoặc đổi vai trò
    /// có hiệu lực ngay ở lần gọi kế tiếp.
    /// </summary>
    public bool CoQuyen(int maTaiKhoan, string maChucNang)
    {
        var kq = DataProvider.ExecuteScalar(
            @"SELECT COUNT(*) FROM TAIKHOAN t
              JOIN PHANQUYEN p ON p.MaVaiTro = t.MaVaiTro
              WHERE t.MaTaiKhoan = @ma AND t.TrangThai = 1 AND p.MaChucNang = @cn",
            new { ma = maTaiKhoan, cn = maChucNang });
        return Convert.ToInt32(kq) > 0;
    }

    public List<string> LayDanhSachChucNang(int maTaiKhoan)
    {
        var bang = DataProvider.ExecuteQuery(
            @"SELECT p.MaChucNang FROM TAIKHOAN t
              JOIN PHANQUYEN p ON p.MaVaiTro = t.MaVaiTro
              WHERE t.MaTaiKhoan = @ma AND t.TrangThai = 1",
            new { ma = maTaiKhoan });
        return bang.Rows.Cast<DataRow>().Select(r => r.Lay<string>("MaChucNang")).ToList();
    }
}
