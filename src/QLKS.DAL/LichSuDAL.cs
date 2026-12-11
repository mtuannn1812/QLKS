using QLKS.DTO;

namespace QLKS.DAL;

/// <summary>Ghi các bảng lịch sử, luôn trong cùng giao dịch với thao tác chính (RB22, RB46).</summary>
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

    /// <summary>TODO [Tiến - MH10]: INSERT LICHSUQUYDINH (LoaiQuyDinh: LOAIPHONG/LOAIKHACH/THAMSO).</summary>
    public void GhiLichSuQuyDinh(string loaiQuyDinh, string doiTuong, string? noiDungCu, string noiDungMoi, int maNguoi, GiaoDich tx)
        => throw new NotImplementedException("TODO [Tiến - MH10] LichSuDAL.GhiLichSuQuyDinh");

    /// <summary>TODO [Phương - MH06]: đọc lịch sử thao tác của phiếu, mới nhất trước.</summary>
    public System.Data.DataTable LayLichSuPhieu(int maPhieu)
        => throw new NotImplementedException("TODO [Phương - MH06] LichSuDAL.LayLichSuPhieu");
}
