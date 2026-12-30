using System.Data;
using QLKS.DTO;

namespace QLKS.DAL;

/// <summary>Bảng HOADON, CTHOADON. Them/ThemChiTiet: Trần Đăng Quân (MH08). TongHopDoanhThu: Đặng Quang Vinh (MH09).</summary>
public class HoaDonDAL
{
    private const string TruyVanHoaDon = """
        SELECT hd.MaHoaDon, hd.KhachHangCoQuan, hd.DiaChi, hd.NgayLap, hd.TriGia, hd.MaNguoiLap, tk.HoTen AS TenNguoiLap
        FROM dbo.HOADON hd
        JOIN dbo.TAIKHOAN tk ON tk.MaTaiKhoan = hd.MaNguoiLap
        """;

    // Vietnamese_CI_AS coi Th, Tr, Ng... là một chữ nên gõ "Nguyễn Văn T" không ra "Nguyễn Văn Thành".
    // Latin1_General_100_CI_AI tìm được từng chữ cái và cả khi gõ không dấu.
    private const string DieuKienTraCuu = """
        WHERE (@maHoaDon IS NULL OR hd.MaHoaDon = @maHoaDon)
          AND (@khachHang IS NULL OR CHARINDEX(@khachHang, hd.KhachHangCoQuan COLLATE Latin1_General_100_CI_AI) > 0)
          AND (@tuNgay IS NULL OR hd.NgayLap >= @tuNgay)
          AND (@truocNgay IS NULL OR hd.NgayLap < @truocNgay)
        """;

    public int Them(HoaDonDTO hd, GiaoDich tx)
    {
        var ma = DataProvider.ExecuteScalar(
            @"INSERT INTO dbo.HOADON (KhachHangCoQuan, DiaChi, TriGia, MaNguoiLap)
              OUTPUT INSERTED.MaHoaDon
              VALUES (@khachHang, @diaChi, @triGia, @maNguoiLap)",
            new
            {
                khachHang = hd.KhachHangCoQuan,
                diaChi = hd.DiaChi,
                triGia = hd.TriGia,
                maNguoiLap = hd.MaNguoiLap,
            }, tx);
        return Convert.ToInt32(ma);
    }

    public void ThemChiTiet(int maHoaDon, CTHoaDonDTO ct, GiaoDich tx)
        => DataProvider.ExecuteNonQuery(
            @"INSERT INTO dbo.CTHOADON (MaHoaDon, MaPhieuThue, MaLoaiPhong, SoNgayThue, SoKhach, DonGia, TyLePhuThu, HeSoKhachNuocNgoai, ThanhTien)
              VALUES (@maHoaDon, @maPhieuThue, @maLoaiPhong, @soNgayThue, @soKhach, @donGia, @tyLePhuThu, @heSoKhachNuocNgoai, @thanhTien)",
            new
            {
                maHoaDon,
                maPhieuThue = ct.MaPhieuThue,
                maLoaiPhong = ct.MaLoaiPhong,
                soNgayThue = ct.SoNgayThue,
                soKhach = ct.SoKhach,
                donGia = ct.DonGia,
                tyLePhuThu = ct.TyLePhuThu,
                heSoKhachNuocNgoai = ct.HeSoKhachNuocNgoai,
                thanhTien = ct.ThanhTien,
            }, tx);

    /// <summary>Đọc lại một hóa đơn kèm các dòng chi tiết, đúng số liệu đã lưu lúc thanh toán (MH17, XN02).</summary>
    public HoaDonDTO? LayTheoMa(int maHoaDon)
    {
        var hd = DataProvider.ExecuteQuery(TruyVanHoaDon + " WHERE hd.MaHoaDon = @maHoaDon", new { maHoaDon })
            .Rows.Cast<DataRow>().Select(DocHoaDon).SingleOrDefault();
        if (hd is null) return null;

        hd.ChiTiet = DataProvider.ExecuteQuery(
            @"SELECT ct.MaPhieuThue, pt.MaPhong, p.TenPhong, ct.MaLoaiPhong, pt.NgayBatDauThue, ct.SoNgayThue, ct.SoKhach,
                     ct.DonGia, ct.TyLePhuThu, ct.HeSoKhachNuocNgoai, ct.ThanhTien
              FROM dbo.CTHOADON ct
              JOIN dbo.PHIEUTHUE pt ON pt.MaPhieuThue = ct.MaPhieuThue
              JOIN dbo.PHONG p ON p.MaPhong = pt.MaPhong
              WHERE ct.MaHoaDon = @maHoaDon
              ORDER BY ct.MaCTHoaDon",
            new { maHoaDon }).Rows.Cast<DataRow>().Select(r => new CTHoaDonDTO
            {
                MaPhieuThue = r.Lay<int>("MaPhieuThue"),
                MaPhong = r.Lay<int>("MaPhong"),
                TenPhong = r.Lay<string>("TenPhong"),
                MaLoaiPhong = r.Lay<int>("MaLoaiPhong"),
                NgayBatDauThue = r.Lay<DateTime>("NgayBatDauThue"),
                SoNgayThue = r.Lay<int>("SoNgayThue"),
                SoKhach = r.Lay<int>("SoKhach"),
                DonGia = r.Lay<decimal>("DonGia"),
                TyLePhuThu = r.Lay<decimal>("TyLePhuThu"),
                HeSoKhachNuocNgoai = r.Lay<decimal>("HeSoKhachNuocNgoai"),
                ThanhTien = r.Lay<decimal>("ThanhTien"),
            }).ToList();
        return hd;
    }

    /// <summary>Hóa đơn đã thanh toán phiếu thuê này, không kèm dòng chi tiết (MH06).</summary>
    public HoaDonDTO? LayTheoPhieu(int maPhieuThue)
        => DataProvider.ExecuteQuery(
            TruyVanHoaDon + " WHERE hd.MaHoaDon = (SELECT MaHoaDon FROM dbo.CTHOADON WHERE MaPhieuThue = @maPhieuThue)",
            new { maPhieuThue }).Rows.Cast<DataRow>().Select(DocHoaDon).SingleOrDefault();

    /// <summary>Số hóa đơn khớp tiêu chí, dùng để chia trang (MH16).</summary>
    public int DemTraCuu(TieuChiHoaDonDTO tc)
        => Convert.ToInt32(DataProvider.ExecuteScalar("SELECT COUNT(*) FROM dbo.HOADON hd " + DieuKienTraCuu, ThamSoTraCuu(tc)));

    /// <summary>
    /// Các hóa đơn khớp tiêu chí, mới nhất trước: bỏ qua boQua dòng đầu rồi lấy soDong dòng (MH16).
    /// Lấy mã hóa đơn của một trang trước, sau đó mới đọc đủ cột của trang đó, nên với 100.000 hóa đơn
    /// trang cuối vẫn nhanh như trang đầu. Dòng OPTION cho SQL Server chọn cách đọc theo đúng tiêu chí đang nhập.
    /// </summary>
    public List<HoaDonDTO> TraCuu(TieuChiHoaDonDTO tc, int boQua, int soDong)
        => DataProvider.ExecuteQuery($"""
            {TruyVanHoaDon}
            WHERE hd.MaHoaDon IN (
                SELECT hd.MaHoaDon FROM dbo.HOADON hd
                {DieuKienTraCuu}
                ORDER BY hd.NgayLap DESC, hd.MaHoaDon DESC
                OFFSET @boQua ROWS FETCH NEXT @soDong ROWS ONLY)
            ORDER BY hd.NgayLap DESC, hd.MaHoaDon DESC
            OPTION (RECOMPILE, USE HINT ('DISABLE_OPTIMIZER_ROWGOAL'))
            """, ThamSoTraCuu(tc, boQua, soDong)).Rows.Cast<DataRow>().Select(DocHoaDon).ToList();

    private static object ThamSoTraCuu(TieuChiHoaDonDTO tc, int boQua = 0, int soDong = 0) => new
    {
        maHoaDon = tc.MaHoaDon,
        khachHang = string.IsNullOrWhiteSpace(tc.KhachHang) ? null : tc.KhachHang.Trim(),
        tuNgay = tc.TuNgay?.Date,
        truocNgay = tc.DenNgay?.Date.AddDays(1),   // NgayLap có cả giờ nên lấy hết ngày cuối
        boQua,
        soDong,
    };

    private static HoaDonDTO DocHoaDon(DataRow r) => new()
    {
        MaHoaDon = r.Lay<int>("MaHoaDon"),
        KhachHangCoQuan = r.Lay<string>("KhachHangCoQuan"),
        DiaChi = r.Lay<string>("DiaChi"),
        NgayLap = r.Lay<DateTime>("NgayLap"),
        TriGia = r.Lay<decimal>("TriGia"),
        MaNguoiLap = r.Lay<int>("MaNguoiLap"),
        TenNguoiLap = r.Lay<string>("TenNguoiLap"),
    };

    /// <summary>Lấy danh sách phiếu thuê đang thuê (TrangThai = 1) chưa lập hóa đơn kèm danh sách khách (MH08).</summary>
    public List<PhieuThueDTO> LayPhieuDangThue()
    {
        var bang = DataProvider.ExecuteQuery(
            @"SELECT pt.MaPhieuThue, pt.MaPhong, p.TenPhong, pt.NgayBatDauThue,
                     pt.TrangThai, pt.MaNguoiLap, pt.NgayLap, pt.PhienBan
              FROM dbo.PHIEUTHUE pt
              JOIN dbo.PHONG p ON p.MaPhong = pt.MaPhong
              WHERE pt.TrangThai = 1
                AND NOT EXISTS (SELECT 1 FROM dbo.CTHOADON c WHERE c.MaPhieuThue = pt.MaPhieuThue)
              ORDER BY p.TenPhong, pt.MaPhieuThue");

        var danhSach = new List<PhieuThueDTO>(bang.Rows.Count);
        var theoMa = new Dictionary<int, PhieuThueDTO>(bang.Rows.Count);
        foreach (DataRow r in bang.Rows)
        {
            var pt = new PhieuThueDTO
            {
                MaPhieuThue = r.Lay<int>("MaPhieuThue"),
                MaPhong = r.Lay<int>("MaPhong"),
                TenPhong = r.Lay<string>("TenPhong"),
                NgayBatDauThue = r.Lay<DateTime>("NgayBatDauThue"),
                TrangThai = r.Lay<byte>("TrangThai"),
                MaNguoiLap = r.Lay<int>("MaNguoiLap"),
                NgayLap = r.Lay<DateTime>("NgayLap"),
                PhienBan = r.LayBytes("PhienBan"),
            };
            danhSach.Add(pt);
            theoMa[pt.MaPhieuThue] = pt;
        }

        if (danhSach.Count == 0) return danhSach;

        // Dùng STRING_SPLIT thay OPENJSON để không phải xin bộ nhớ, xem PhieuThueDAL.LayDuLieuTinhTien.
        var dsMa = string.Join(',', theoMa.Keys);
        var bangKhach = DataProvider.ExecuteQuery(
            @"SELECT k.MaPhieuThue, k.STT, k.TenKhach, k.MaLoaiKhach, lk.TenLoaiKhach, k.CMND, k.DiaChi
              FROM dbo.KHACHLUUTRU k
              JOIN dbo.LOAIKHACH lk ON lk.MaLoaiKhach = k.MaLoaiKhach
              WHERE k.MaPhieuThue IN (SELECT CAST(value AS int) FROM STRING_SPLIT(@danhSach, ','))
              ORDER BY k.MaPhieuThue, k.STT",
            new { danhSach = dsMa });

        foreach (DataRow r in bangKhach.Rows)
        {
            var maPhieu = r.Lay<int>("MaPhieuThue");
            if (!theoMa.TryGetValue(maPhieu, out var pt)) continue;
            pt.DanhSachKhach.Add(new KhachLuuTruDTO
            {
                STT = r.Lay<int>("STT"),
                TenKhach = r.Lay<string>("TenKhach"),
                MaLoaiKhach = r.Lay<int>("MaLoaiKhach"),
                TenLoaiKhach = r.Lay<string>("TenLoaiKhach"),
                CMND = r.Lay<string>("CMND"),
                DiaChi = r.Lay<string>("DiaChi"),
            });
        }

        return danhSach;
    }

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
