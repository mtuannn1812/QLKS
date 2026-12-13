using QLKS.DTO;

namespace QLKS.DAL;

/// <summary>Bảng PHONG. Phụ trách: Đặng Quang Vinh (MH03, MH04).</summary>
public class PhongDAL
{
    /// <summary>TODO [Vinh - MH03]: PHONG JOIN LOAIPHONG, kèm tên loại và đơn giá hiện hành.</summary>
    public List<PhongDTO> LayDanhMuc()
        => throw new NotImplementedException("TODO [Vinh - MH03] PhongDAL.LayDanhMuc");

    /// <summary>Phòng trống thuộc loại phòng đang áp dụng.</summary>
    public List<PhongDTO> LayPhongTrong()
        => DataProvider.ExecuteQuery("""
            SELECT p.MaPhong, p.TenPhong, p.MaLoaiPhong, lp.TenLoaiPhong, lp.DonGia, p.GhiChu, p.TinhTrang
            FROM dbo.PHONG p JOIN dbo.LOAIPHONG lp ON lp.MaLoaiPhong = p.MaLoaiPhong
            WHERE p.TinhTrang = 0 AND lp.ConApDung = 1
            ORDER BY p.TenPhong, p.MaPhong
            """).Rows.Cast<System.Data.DataRow>().Select(r => new PhongDTO
            {
                MaPhong = r.Lay<int>("MaPhong"),
                TenPhong = r.Lay<string>("TenPhong"),
                MaLoaiPhong = r.Lay<int>("MaLoaiPhong"),
                TenLoaiPhong = r.Lay<string>("TenLoaiPhong"),
                DonGia = r.Lay<decimal>("DonGia"),
                GhiChu = r.Lay<string?>("GhiChu"),
                TinhTrang = r.Lay<byte>("TinhTrang")
            }).ToList();

    /// <summary>TODO [Vinh - MH04]: AND các tiêu chí; tên dùng LIKE '%' + @ten + '%'; null thì không lọc (RB48).</summary>
    public List<PhongDTO> TraCuu(string? tenPhong, int? maLoaiPhong, byte? tinhTrang)
        => throw new NotImplementedException("TODO [Vinh - MH04] PhongDAL.TraCuu");

    /// <summary>TODO [Vinh - MH03]: INSERT PHONG với TinhTrang = 0, trả MaPhong.</summary>
    public int Them(PhongDTO p)
        => throw new NotImplementedException("TODO [Vinh - MH03] PhongDAL.Them");

    /// <summary>
    /// Đổi tình trạng phòng có điều kiện và trả số dòng đã cập nhật.
    /// </summary>
    public int CapNhatTinhTrang(List<int> dsMaPhong, byte tu, byte den, GiaoDich tx)
    {
        if (dsMaPhong.Count == 0) return 0;
        var danhSach = System.Text.Json.JsonSerializer.Serialize(dsMaPhong);
        return DataProvider.ExecuteNonQuery("""
            UPDATE dbo.PHONG SET TinhTrang = @den
            WHERE TinhTrang = @tu
              AND MaPhong IN (SELECT MaPhong FROM OPENJSON(@danhSach) WITH (MaPhong int '$'))
            """, new { tu, den, danhSach }, tx);
    }
}
