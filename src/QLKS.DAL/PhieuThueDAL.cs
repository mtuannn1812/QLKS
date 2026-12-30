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

    private const string DieuKienTraCuu = """
        WHERE (@soPhieu IS NULL OR pt.MaPhieuThue = @soPhieu)
          AND (@MaPhong IS NULL OR pt.MaPhong = @MaPhong)
          AND (@TrangThai IS NULL OR pt.TrangThai = @TrangThai)
          AND (@TuNgay IS NULL OR pt.NgayBatDauThue >= @TuNgay)
          AND (@DenNgay IS NULL OR pt.NgayBatDauThue <= @DenNgay)
          AND (@tenKhach IS NULL OR EXISTS (
              SELECT 1 FROM dbo.KHACHLUUTRU k
              WHERE k.MaPhieuThue = pt.MaPhieuThue AND k.TenKhach LIKE @tenKhach))
        """;

    /// <summary>
    /// RECOMPILE để SQL Server lập kế hoạch theo đúng điều kiện đang nhập, bỏ các điều kiện để trống.
    /// MAX_GRANT_PERCENT giữ câu lệnh xin ít bộ nhớ: khi máy gần hết RAM, câu xin nhiều phải chờ tới 30 giây rồi báo lỗi.
    /// </summary>
    private const string TuyChonTraCuu = "OPTION (RECOMPILE, MAX_GRANT_PERCENT = 1)";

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

    /// <summary>Đọc hết phiếu khớp tiêu chí. Màn hình danh sách dùng bản đọc từng trang bên dưới.</summary>
    public List<PhieuThueDTO> TraCuu(TieuChiPhieuDTO tc)
        => DataProvider.ExecuteQuery($"""
            {TruyVanPhieu}
            {DieuKienTraCuu}
            ORDER BY pt.NgayBatDauThue DESC, pt.MaPhieuThue DESC
            """, ThamSoTraCuu(tc))
            .Rows.Cast<DataRow>().Select(DocPhieu).ToList();

    public int DemTraCuu(TieuChiPhieuDTO tc)
        => Convert.ToInt32(DataProvider.ExecuteScalar(
            $"SELECT COUNT(*) FROM dbo.PHIEUTHUE pt {DieuKienTraCuu} {TuyChonTraCuu}", ThamSoTraCuu(tc)));

    /// <summary>
    /// Đọc một trang, cùng thứ tự với bản đọc hết. Tìm mã phiếu của trang trước, rồi mới ghép tên phòng và người lập,
    /// để không phải sắp xếp cả danh sách với đủ cột. Khi tuCuoi = true thì boQua đếm từ phiếu cuối danh sách lên.
    /// </summary>
    public List<PhieuThueDTO> TraCuu(TieuChiPhieuDTO tc, int boQua, int soDong, bool tuCuoi = false)
    {
        var chieu = tuCuoi ? "ASC" : "DESC";
        var ds = DataProvider.ExecuteQuery($"""
            WITH trang AS (
                SELECT pt.MaPhieuThue, pt.NgayBatDauThue FROM dbo.PHIEUTHUE pt
                {DieuKienTraCuu}
                ORDER BY pt.NgayBatDauThue {chieu}, pt.MaPhieuThue {chieu}
                OFFSET @boQua ROWS FETCH NEXT @soDong ROWS ONLY)
            {TruyVanPhieu}
            JOIN trang ON trang.MaPhieuThue = pt.MaPhieuThue
            ORDER BY trang.NgayBatDauThue {chieu}, trang.MaPhieuThue {chieu}
            {TuyChonTraCuu}
            """, ThamSoTraCuu(tc, boQua, soDong))
            .Rows.Cast<DataRow>().Select(DocPhieu).ToList();
        if (tuCuoi) ds.Reverse();
        return ds;
    }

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

    private static object ThamSoTraCuu(TieuChiPhieuDTO tc, int boQua = 0, int soDong = 0) => new
    {
        soPhieu = DocSoPhieu(tc.SoPhieu), tc.MaPhong, tc.TrangThai, TuNgay = tc.TuNgay?.Date,
        DenNgay = tc.DenNgay?.Date, tenKhach = MauTimTen(tc.TenKhach), boQua, soDong
    };

    /// <summary>
    /// Mẫu LIKE tìm tên có chứa chuỗi nhập; ký tự đặc biệt của LIKE được coi là chữ thường.
    /// Không dùng ESCAPE vì khi đó SQL Server không ước lượng được số khách khớp và xin nhiều bộ nhớ.
    /// </summary>
    private static string? MauTimTen(string? ten)
        => BoTrong(ten) is { } s ? $"%{s.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]")}%" : null;

    private static string? BoTrong(string? giaTri) => string.IsNullOrWhiteSpace(giaTri) ? null : giaTri.Trim();

    private static int? DocSoPhieu(string? soPhieu)
    {
        var so = BoTrong(soPhieu);
        if (so is null) return null;
        if (so.StartsWith("PT", StringComparison.OrdinalIgnoreCase)) so = so[2..];
        return int.TryParse(so, out var ma) && ma > 0 ? ma : 0;
    }

    /// <summary>Cập nhật trạng thái nhiều phiếu thuê có điều kiện, trả số dòng đổi được (MH08).</summary>
    public int CapNhatTrangThaiNhieu(List<int> dsMa, byte tu, byte den, GiaoDich tx)
    {
        var danhSachMa = dsMa?.Where(m => m > 0).Distinct().ToList() ?? new List<int>();
        if (danhSachMa.Count == 0) return 0;

        var danhSach = System.Text.Json.JsonSerializer.Serialize(danhSachMa);
        return DataProvider.ExecuteNonQuery(
            @"UPDATE dbo.PHIEUTHUE
              SET TrangThai = @den
              WHERE TrangThai = @tu
                AND MaPhieuThue IN (SELECT Ma FROM OPENJSON(@danhSach) WITH (Ma int '$'))
                AND NOT EXISTS (SELECT 1 FROM dbo.CTHOADON c WHERE c.MaPhieuThue = dbo.PHIEUTHUE.MaPhieuThue)",
            new { tu, den, danhSach }, tx);
    }

    /// <summary>
    /// Lấy dữ liệu tính tiền cho các phiếu thuê (MH08): MaPhong, TenPhong, MaLoaiPhong, DonGia hiện hành,
    /// NgayBatDauThue, SoKhach (COUNT khách) và CoKhachNuocNgoai (có khách loại ApDungHeSo = 1).
    /// Khi tx là null (tạm tính) chỉ lấy phiếu đang thuê (TrangThai = 1); trong giao dịch cho phép đọc cả trạng thái 2.
    /// </summary>
    public List<CTHoaDonDTO> LayDuLieuTinhTien(List<int> dsMa, GiaoDich? tx = null)
    {
        var danhSachMa = dsMa?.Where(m => m > 0).Distinct().ToList() ?? new List<int>();
        if (danhSachMa.Count == 0) return new List<CTHoaDonDTO>();

        var danhSach = System.Text.Json.JsonSerializer.Serialize(danhSachMa);
        var chiDangThue = tx is null ? 1 : 0;

        var bang = DataProvider.ExecuteQuery(
            @"SELECT pt.MaPhieuThue, pt.MaPhong, p.TenPhong, p.MaLoaiPhong, lp.DonGia, pt.NgayBatDauThue,
                     COUNT(k.MaKhachLuuTru) AS SoKhach,
                     MAX(CASE WHEN lk.ApDungHeSo = 1 THEN 1 ELSE 0 END) AS CoKhachNuocNgoai
              FROM dbo.PHIEUTHUE pt
              JOIN dbo.PHONG p ON p.MaPhong = pt.MaPhong
              JOIN dbo.LOAIPHONG lp ON lp.MaLoaiPhong = p.MaLoaiPhong
              LEFT JOIN dbo.KHACHLUUTRU k ON k.MaPhieuThue = pt.MaPhieuThue
              LEFT JOIN dbo.LOAIKHACH lk ON lk.MaLoaiKhach = k.MaLoaiKhach
              WHERE pt.MaPhieuThue IN (SELECT Ma FROM OPENJSON(@danhSach) WITH (Ma int '$'))
                AND (@chiDangThue = 0 OR pt.TrangThai = 1)
              GROUP BY pt.MaPhieuThue, pt.MaPhong, p.TenPhong, p.MaLoaiPhong, lp.DonGia, pt.NgayBatDauThue
              ORDER BY p.TenPhong, pt.MaPhieuThue",
            new { danhSach, chiDangThue }, tx);

        var ketQua = new List<CTHoaDonDTO>(bang.Rows.Count);
        foreach (DataRow r in bang.Rows)
        {
            ketQua.Add(new CTHoaDonDTO
            {
                MaPhieuThue = r.Lay<int>("MaPhieuThue"),
                MaPhong = r.Lay<int>("MaPhong"),
                TenPhong = r.Lay<string>("TenPhong"),
                MaLoaiPhong = r.Lay<int>("MaLoaiPhong"),
                DonGia = r.Lay<decimal>("DonGia"),
                NgayBatDauThue = r.Lay<DateTime>("NgayBatDauThue"),
                SoKhach = r.Lay<int>("SoKhach"),
                CoKhachNuocNgoai = r.Lay<int>("CoKhachNuocNgoai") == 1,
            });
        }
        return ketQua;
    }
}
