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
    /// Tổng hợp doanh thu theo từng loại phòng trong kỳ (thang, nam) cho BM5 (MH09, RB47).
    /// Lọc nửa mở NgayLap &gt;= @tuNgay AND NgayLap &lt; @denNgay; LEFT JOIN từ LOAIPHONG để loại không có doanh thu vẫn có dòng.
    /// </summary>
    public DataTable TongHopDoanhThu(int thang, int nam)
    {
        var tuNgay = new DateTime(nam, thang, 1);
        var denNgay = tuNgay.AddMonths(1);
        return DataProvider.ExecuteQuery(
            @"SELECT lp.MaLoaiPhong,
                     lp.TenLoaiPhong,
                     COALESCE(dt.DoanhThu, CAST(0 AS decimal(18,0))) AS DoanhThu
              FROM dbo.LOAIPHONG lp
              LEFT JOIN (
                  SELECT ct.MaLoaiPhong, SUM(ct.ThanhTien) AS DoanhThu
                  FROM dbo.CTHOADON ct
                  JOIN dbo.HOADON hd ON hd.MaHoaDon = ct.MaHoaDon
                  WHERE hd.NgayLap >= @tuNgay AND hd.NgayLap < @denNgay
                  GROUP BY ct.MaLoaiPhong
              ) dt ON dt.MaLoaiPhong = lp.MaLoaiPhong
              ORDER BY lp.MaLoaiPhong",
            new { tuNgay, denNgay });
    }
}
