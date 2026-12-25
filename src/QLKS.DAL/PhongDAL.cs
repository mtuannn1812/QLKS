using System.Data;
using System.Text.Json;
using QLKS.DTO;

namespace QLKS.DAL;

/// <summary>Bảng PHONG. Phụ trách: Đặng Quang Vinh (MH03, MH04).</summary>
public class PhongDAL
{
    private const string CotDoc = @"p.MaPhong, p.TenPhong, p.MaLoaiPhong, lp.TenLoaiPhong, lp.DonGia, p.GhiChu, p.TinhTrang";

    private static PhongDTO DocDong(DataRow r) => new()
    {
        MaPhong = r.Lay<int>("MaPhong"),
        TenPhong = r.Lay<string>("TenPhong"),
        MaLoaiPhong = r.Lay<int>("MaLoaiPhong"),
        TenLoaiPhong = r.Lay<string?>("TenLoaiPhong"),
        DonGia = r.Lay<decimal?>("DonGia"),
        GhiChu = r.Lay<string?>("GhiChu"),
        TinhTrang = r.Lay<byte>("TinhTrang"),
    };

    /// <summary>Danh mục toàn bộ phòng kèm tên loại phòng và đơn giá hiện hành (BM1 - MH03).</summary>
    public List<PhongDTO> LayDanhMuc()
    {
        var bang = DataProvider.ExecuteQuery(
            $@"SELECT {CotDoc}
               FROM dbo.PHONG p
               JOIN dbo.LOAIPHONG lp ON lp.MaLoaiPhong = p.MaLoaiPhong
               ORDER BY p.TenPhong, p.MaPhong");
        return bang.Rows.Cast<DataRow>().Select(DocDong).ToList();
    }

    /// <summary>Danh sách phòng trống (TinhTrang = 0) thuộc loại phòng còn áp dụng (dùng cho MH05).</summary>
    public List<PhongDTO> LayPhongTrong()
    {
        var bang = DataProvider.ExecuteQuery(
            $@"SELECT {CotDoc}
               FROM dbo.PHONG p
               JOIN dbo.LOAIPHONG lp ON lp.MaLoaiPhong = p.MaLoaiPhong
               WHERE p.TinhTrang = 0 AND lp.ConApDung = 1
               ORDER BY p.TenPhong, p.MaPhong");
        return bang.Rows.Cast<DataRow>().Select(DocDong).ToList();
    }

    /// <summary>Tra cứu phòng theo AND các tiêu chí; tên tìm chuỗi chứa không phân biệt hoa thường; null thì không lọc (RB48 - MH04).</summary>
    public List<PhongDTO> TraCuu(string? tenPhong, int? maLoaiPhong, byte? tinhTrang)
    {
        string? ten = string.IsNullOrWhiteSpace(tenPhong)
            ? null
            : tenPhong.Trim()
                .Replace(@"\", @"\\")
                .Replace("%", @"\%")
                .Replace("_", @"\_")
                .Replace("[", @"\[");

        var bang = DataProvider.ExecuteQuery(
            $@"SELECT {CotDoc}
               FROM dbo.PHONG p
               JOIN dbo.LOAIPHONG lp ON lp.MaLoaiPhong = p.MaLoaiPhong
               WHERE (@ten IS NULL OR p.TenPhong LIKE N'%' + @ten + N'%' ESCAPE N'\')
                 AND (@maLoaiPhong IS NULL OR p.MaLoaiPhong = @maLoaiPhong)
                 AND (@tinhTrang IS NULL OR p.TinhTrang = @tinhTrang)
               ORDER BY p.TenPhong, p.MaPhong",
            new { ten, maLoaiPhong, tinhTrang });
        return bang.Rows.Cast<DataRow>().Select(DocDong).ToList();
    }

    /// <summary>Thêm phòng mới với TinhTrang = 0 (Trống), trả về MaPhong vừa tạo (MH03).</summary>
    public int Them(PhongDTO p)
    {
        string? ghiChu = string.IsNullOrWhiteSpace(p.GhiChu) ? null : p.GhiChu.Trim();
        var ma = DataProvider.ExecuteScalar(
            @"INSERT INTO dbo.PHONG (TenPhong, MaLoaiPhong, GhiChu, TinhTrang)
              OUTPUT INSERTED.MaPhong
              VALUES (@tenPhong, @maLoaiPhong, @ghiChu, 0)",
            new { tenPhong = p.TenPhong.Trim(), maLoaiPhong = p.MaLoaiPhong, ghiChu });
        return Convert.ToInt32(ma);
    }

    /// <summary>Đổi tình trạng phòng có điều kiện trong giao dịch và trả số dòng cập nhật được (dùng cho MH05, MH07, MH08).</summary>
    public int CapNhatTinhTrang(List<int> dsMaPhong, byte tu, byte den, GiaoDich tx)
    {
        if (dsMaPhong is null || dsMaPhong.Count == 0) return 0;
        var danhSach = JsonSerializer.Serialize(dsMaPhong.Distinct().ToList());
        return DataProvider.ExecuteNonQuery(
            @"UPDATE dbo.PHONG
              SET TinhTrang = @den
              WHERE TinhTrang = @tu
                AND MaPhong IN (SELECT MaPhong FROM OPENJSON(@danhSach) WITH (MaPhong int '$'))",
            new { tu, den, danhSach }, tx);
    }
}
