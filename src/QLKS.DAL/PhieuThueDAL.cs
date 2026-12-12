using System.Data;
using QLKS.DTO;

namespace QLKS.DAL;

/// <summary>Bảng PHIEUTHUE. Phụ trách: Lê Huỳnh Thanh Phương (MH05–MH07); hai hàm cuối: Trần Đăng Quân (MH08).</summary>
public class PhieuThueDAL
{
    private const string TruyVanPhieu = """
        SELECT pt.MaPhieuThue, pt.MaPhong, p.TenPhong, pt.NgayBatDauThue,
               pt.TrangThai, pt.MaNguoiLap, tk.HoTen AS TenNguoiLap, pt.NgayLap, pt.PhienBan
        FROM dbo.PHIEUTHUE pt
        JOIN dbo.PHONG p ON p.MaPhong = pt.MaPhong
        JOIN dbo.TAIKHOAN tk ON tk.MaTaiKhoan = pt.MaNguoiLap
        """;

    public int Them(PhieuThueDTO p, GiaoDich tx)
        => Convert.ToInt32(DataProvider.ExecuteScalar("""
            INSERT INTO dbo.PHIEUTHUE (MaPhong, NgayBatDauThue, TrangThai, MaNguoiLap)
            OUTPUT INSERTED.MaPhieuThue
            VALUES (@MaPhong, @NgayBatDauThue, 1, @MaNguoiLap)
            """, new { p.MaPhong, NgayBatDauThue = p.NgayBatDauThue.Date, p.MaNguoiLap }, tx));

    public PhieuThueDTO? LayTheoMa(int ma, GiaoDich? tx = null)
        => DataProvider.ExecuteQuery(TruyVanPhieu + " WHERE pt.MaPhieuThue = @ma",
            new { ma }, tx).Rows.Cast<DataRow>().Select(DocPhieu).SingleOrDefault();

    public PhieuThueDTO? LayTheoMaKhoaDoc(int ma, GiaoDich tx)
        => DataProvider.ExecuteQuery(
            TruyVanPhieu.Replace("dbo.PHIEUTHUE pt", "dbo.PHIEUTHUE pt WITH (HOLDLOCK)") + " WHERE pt.MaPhieuThue = @ma",
            new { ma }, tx).Rows.Cast<DataRow>().Select(DocPhieu).SingleOrDefault();

    public List<PhieuThueDTO> TraCuu(TieuChiPhieuDTO tc)
        => DataProvider.ExecuteQuery(TruyVanPhieu + " " + """
            WHERE (@soPhieu IS NULL OR pt.MaPhieuThue = @soPhieu)
              AND (@MaPhong IS NULL OR pt.MaPhong = @MaPhong)
              AND (@TrangThai IS NULL OR pt.TrangThai = @TrangThai)
              AND (@TuNgay IS NULL OR pt.NgayBatDauThue >= @TuNgay)
              AND (@DenNgay IS NULL OR pt.NgayBatDauThue <= @DenNgay)
              AND (@tenKhach IS NULL OR EXISTS (
                  SELECT 1 FROM dbo.KHACHLUUTRU k
                  WHERE k.MaPhieuThue = pt.MaPhieuThue AND CHARINDEX(@tenKhach, k.TenKhach) > 0))
            ORDER BY pt.NgayBatDauThue DESC, pt.MaPhieuThue DESC
            """, new { soPhieu = DocSoPhieu(tc.SoPhieu), tc.MaPhong, tc.TrangThai,
                TuNgay = tc.TuNgay?.Date, DenNgay = tc.DenNgay?.Date, tenKhach = BoTrong(tc.TenKhach) })
            .Rows.Cast<DataRow>().Select(DocPhieu).ToList();

    public List<PhongDTO> LayPhongTraCuu()
        => DataProvider.ExecuteQuery("SELECT MaPhong, TenPhong FROM dbo.PHONG ORDER BY TenPhong, MaPhong")
            .Rows.Cast<DataRow>().Select(r => new PhongDTO
            {
                MaPhong = r.Lay<int>("MaPhong"),
                TenPhong = r.Lay<string>("TenPhong")
            }).ToList();

    public bool LoaiPhongConApDung(int maPhong, GiaoDich tx)
        => DataProvider.ExecuteScalar("""
            SELECT 1 FROM dbo.PHONG p
            JOIN dbo.LOAIPHONG lp WITH (HOLDLOCK) ON lp.MaLoaiPhong = p.MaLoaiPhong
            WHERE p.MaPhong = @maPhong AND lp.ConApDung = 1
            """, new { maPhong }, tx) is not null;

    /// <summary>Điều kiện phiên bản bảo vệ cả cập nhật khách (1→1), hủy và khôi phục.</summary>
    public bool CapNhatTrangThai(int ma, byte tu, byte den, byte[] pb, GiaoDich tx)
        => DataProvider.ExecuteNonQuery("""
            UPDATE dbo.PHIEUTHUE SET TrangThai = @den
            WHERE MaPhieuThue = @ma AND TrangThai = @tu AND PhienBan = @pb
              AND NOT EXISTS (SELECT 1 FROM dbo.CTHOADON WHERE MaPhieuThue = @ma)
            """, new { ma, tu, den, pb }, tx) == 1;

    private static PhieuThueDTO DocPhieu(DataRow r) => new()
    {
        MaPhieuThue = r.Lay<int>("MaPhieuThue"),
        MaPhong = r.Lay<int>("MaPhong"),
        TenPhong = r.Lay<string>("TenPhong"),
        NgayBatDauThue = r.Lay<DateTime>("NgayBatDauThue"),
        TrangThai = r.Lay<byte>("TrangThai"),
        MaNguoiLap = r.Lay<int>("MaNguoiLap"),
        TenNguoiLap = r.Lay<string>("TenNguoiLap"),
        NgayLap = r.Lay<DateTime>("NgayLap"),
        PhienBan = r.LayBytes("PhienBan")
    };

    private static string? BoTrong(string? giaTri) => string.IsNullOrWhiteSpace(giaTri) ? null : giaTri.Trim();

    private static int? DocSoPhieu(string? soPhieu)
    {
        var so = BoTrong(soPhieu);
        if (so is null) return null;
        if (so.StartsWith("PT", StringComparison.OrdinalIgnoreCase)) so = so[2..];
        return int.TryParse(so, out var ma) && ma > 0 ? ma : 0;
    }

    /// <summary>TODO [Quân - MH08]: UPDATE nhiều phiếu từ @tu sang @den, trả số dòng đổi được.</summary>
    public int CapNhatTrangThaiNhieu(List<int> dsMa, byte tu, byte den, GiaoDich tx)
        => throw new NotImplementedException("TODO [Quân - MH08] PhieuThueDAL.CapNhatTrangThaiNhieu");

    /// <summary>
    /// TODO [Quân - MH08]: mỗi phiếu một CTHoaDonDTO với MaPhong, TenPhong, MaLoaiPhong, DonGia hiện hành,
    /// NgayBatDauThue, SoKhach (COUNT khách) và CoKhachNuocNgoai (có khách loại ApDungHeSo = 1).
    /// </summary>
    public List<CTHoaDonDTO> LayDuLieuTinhTien(List<int> dsMa, GiaoDich? tx = null)
        => throw new NotImplementedException("TODO [Quân - MH08] PhieuThueDAL.LayDuLieuTinhTien");
}
