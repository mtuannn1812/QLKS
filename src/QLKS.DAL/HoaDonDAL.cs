using System.Data;
using QLKS.DTO;

namespace QLKS.DAL;

/// <summary>Bảng HOADON, CTHOADON. Them/ThemChiTiet: Trần Đăng Quân (MH08). TongHopDoanhThu: Đặng Quang Vinh (MH09).</summary>
public class HoaDonDAL
{
    public int Them(HoaDonDTO hd, GiaoDich tx)
        => throw new NotImplementedException("TODO [Quân - MH08] HoaDonDAL.Them");

    public void ThemChiTiet(int maHoaDon, CTHoaDonDTO ct, GiaoDich tx)
        => throw new NotImplementedException("TODO [Quân - MH08] HoaDonDAL.ThemChiTiet");

    /// <summary>
    /// TODO [Vinh - MH09]: lọc NgayLap &gt;= @tuNgay AND NgayLap &lt; @denNgay (đầu tháng sau),
    /// LEFT JOIN từ LOAIPHONG để loại không có doanh thu vẫn có dòng, SUM(CTHOADON.ThanhTien) theo MaLoaiPhong (RB47).
    /// </summary>
    public DataTable TongHopDoanhThu(int thang, int nam)
        => throw new NotImplementedException("TODO [Vinh - MH09] HoaDonDAL.TongHopDoanhThu");
}
