using QLKS.DTO;

namespace QLKS.DAL;

public class LichSuDAL
{
    public void GhiLichSuTaiKhoan(int maTaiKhoan, string hanhDong, string? lyDo, string noiDung, int maNguoi, GiaoDich tx)
        => DataProvider.ExecuteNonQuery(
            @"INSERT INTO LICHSUTAIKHOAN (MaTaiKhoan, HanhDong, LyDo, NoiDungThayDoi, MaNguoiThucHien)
              VALUES (@maTaiKhoan, @hanhDong, @lyDo, @noiDung, @maNguoi)",
            new { maTaiKhoan, hanhDong, lyDo, noiDung, maNguoi }, tx);

    /// <summary>TODO [Phương - MH05]: INSERT LICHSUPHIEUTHUE (TAO/CAPNHAT/HUY/KHOIPHUC/THANHTOAN).</summary>
    public void GhiLichSuPhieu(int maPhieu, string hanhDong, string? lyDo, string noiDung, int maNguoi, GiaoDich tx)
        => throw new NotImplementedException("TODO [Phương - MH05] LichSuDAL.GhiLichSuPhieu");

    public void GhiLichSuQuyDinh(string loaiQuyDinh, string doiTuong, string? noiDungCu, string noiDungMoi, int maNguoi, GiaoDich tx)
        => DataProvider.ExecuteNonQuery(
            @"INSERT INTO LICHSUQUYDINH (LoaiQuyDinh, DoiTuong, NoiDungCu, NoiDungMoi, MaNguoiThucHien)
              VALUES (@loaiQuyDinh, @doiTuong, @noiDungCu, @noiDungMoi, @maNguoi)",
            new { loaiQuyDinh, doiTuong, noiDungCu, noiDungMoi, maNguoi }, tx);

    /// <summary>TODO [Phương - MH06]: đọc lịch sử thao tác của phiếu, mới nhất trước.</summary>
    public System.Data.DataTable LayLichSuPhieu(int maPhieu)
        => throw new NotImplementedException("TODO [Phương - MH06] LichSuDAL.LayLichSuPhieu");
}
