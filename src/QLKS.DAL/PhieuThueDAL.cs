using System.Data;
using QLKS.DTO;

namespace QLKS.DAL;

/// <summary>Bảng PHIEUTHUE. Phụ trách: Lê Huỳnh Thanh Phương (MH05, MH06); hai hàm cuối: Trần Đăng Quân (MH08).</summary>
public class PhieuThueDAL
{
    /// <summary>TODO [Phương - MH05]: INSERT PHIEUTHUE (TrangThai = 1) OUTPUT INSERTED.MaPhieuThue.</summary>
    public int Them(PhieuThueDTO p, GiaoDich tx)
        => throw new NotImplementedException("TODO [Phương - MH05] PhieuThueDAL.Them");

    public PhieuThueDTO? LayTheoMa(int ma, GiaoDich? tx = null)
        => throw new NotImplementedException("TODO [Phương - MH06] PhieuThueDAL.LayTheoMa");

    public List<PhieuThueDTO> TraCuu(TieuChiPhieuDTO tc)
        => throw new NotImplementedException("TODO [Phương - MH06] PhieuThueDAL.TraCuu");

    /// <summary>TODO [Phương - MH07]: UPDATE ... WHERE MaPhieuThue = @ma AND TrangThai = @tu AND PhienBan = @pb; true nếu đổi được 1 dòng.</summary>
    public bool CapNhatTrangThai(int ma, byte tu, byte den, byte[] pb, GiaoDich tx)
        => throw new NotImplementedException("TODO [Phương - MH07] PhieuThueDAL.CapNhatTrangThai");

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
