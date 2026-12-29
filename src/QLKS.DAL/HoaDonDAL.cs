using System.Data;
using QLKS.DTO;

namespace QLKS.DAL;

/// <summary>Bảng HOADON, CTHOADON. Them/ThemChiTiet: Trần Đăng Quân (MH08). TongHopDoanhThu: Đặng Quang Vinh (MH09).</summary>
public class HoaDonDAL
{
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
