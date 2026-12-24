using QLKS.DTO;

namespace QLKS.DAL;

public class LichSuDAL
{
    public void GhiLichSuTaiKhoan(int maTaiKhoan, string hanhDong, string? lyDo, string noiDung, int maNguoi, GiaoDich tx)
        => DataProvider.ExecuteNonQuery(
            @"INSERT INTO LICHSUTAIKHOAN (MaTaiKhoan, HanhDong, LyDo, NoiDungThayDoi, MaNguoiThucHien)
              VALUES (@maTaiKhoan, @hanhDong, @lyDo, @noiDung, @maNguoi)",
            new { maTaiKhoan, hanhDong, lyDo, noiDung, maNguoi }, tx);

    /// <summary>Ghi sự kiện vòng đời phiếu trong cùng giao dịch.</summary>
    public void GhiLichSuPhieu(int maPhieu, string hanhDong, string? lyDo, string noiDung, int maNguoi, GiaoDich tx)
        => DataProvider.ExecuteNonQuery("""
            INSERT INTO dbo.LICHSUPHIEUTHUE (MaPhieuThue, HanhDong, LyDo, NoiDungThayDoi, MaNguoiThucHien)
            VALUES (@maPhieu, @hanhDong, @lyDo, @noiDung, @maNguoi)
            """, new { maPhieu, hanhDong, lyDo, noiDung, maNguoi }, tx);

    public void GhiLichSuQuyDinh(string loaiQuyDinh, string doiTuong, string? noiDungCu, string noiDungMoi, int maNguoi, GiaoDich tx)
        => DataProvider.ExecuteNonQuery(
            @"INSERT INTO LICHSUQUYDINH (LoaiQuyDinh, DoiTuong, NoiDungCu, NoiDungMoi, MaNguoiThucHien)
              VALUES (@loaiQuyDinh, @doiTuong, @noiDungCu, @noiDungMoi, @maNguoi)",
            new { loaiQuyDinh, doiTuong, noiDungCu, noiDungMoi, maNguoi }, tx);

    /// <summary>Đọc lịch sử thao tác của phiếu, mới nhất trước.</summary>
    public System.Data.DataTable LayLichSuPhieu(int maPhieu)
        => DataProvider.ExecuteQuery("""
            SELECT ls.HanhDong, ls.LyDo, ls.NoiDungThayDoi, ls.ThoiDiem, tk.HoTen AS NguoiThucHien
            FROM dbo.LICHSUPHIEUTHUE ls
            JOIN dbo.TAIKHOAN tk ON tk.MaTaiKhoan = ls.MaNguoiThucHien
            WHERE ls.MaPhieuThue = @maPhieu
            ORDER BY ls.ThoiDiem DESC, ls.MaLichSu DESC
            """, new { maPhieu });
}
