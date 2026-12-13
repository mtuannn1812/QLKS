using System.Data;
using QLKS.DTO;

namespace QLKS.DAL;

/// <summary>Bảng KHACHLUUTRU. Phụ trách: Lê Huỳnh Thanh Phương (MH05).</summary>
public class KhachLuuTruDAL
{
    public List<KhachLuuTruDTO> LayTheoPhieu(int maPhieu) => LayTheoPhieu(maPhieu, null);

    public List<KhachLuuTruDTO> LayTheoPhieu(int maPhieu, GiaoDich? tx)
        => DataProvider.ExecuteQuery("""
            SELECT k.STT, k.TenKhach, k.MaLoaiKhach, l.TenLoaiKhach, k.CMND, k.DiaChi
            FROM dbo.KHACHLUUTRU k JOIN dbo.LOAIKHACH l ON l.MaLoaiKhach = k.MaLoaiKhach
            WHERE k.MaPhieuThue = @maPhieu ORDER BY k.STT
            """, new { maPhieu }, tx).Rows.Cast<DataRow>().Select(r => new KhachLuuTruDTO
        {
            STT = r.Lay<int>("STT"),
            TenKhach = r.Lay<string>("TenKhach"),
            MaLoaiKhach = r.Lay<int>("MaLoaiKhach"),
            TenLoaiKhach = r.Lay<string>("TenLoaiKhach"),
            CMND = r.Lay<string>("CMND"),
            DiaChi = r.Lay<string>("DiaChi")
        }).ToList();

    public bool LoaiConApDung(int maLoaiKhach, GiaoDich tx)
        => DataProvider.ExecuteScalar("""
            SELECT 1 FROM dbo.LOAIKHACH WITH (HOLDLOCK)
            WHERE MaLoaiKhach = @maLoaiKhach AND ConApDung = 1
            """, new { maLoaiKhach }, tx) is not null;

    public void ThemDanhSach(int maPhieu, List<KhachLuuTruDTO> ds, GiaoDich tx)
    {
        for (var i = 0; i < ds.Count; i++)
        {
            var k = ds[i];
            DataProvider.ExecuteNonQuery("""
                INSERT INTO dbo.KHACHLUUTRU (MaPhieuThue, STT, TenKhach, MaLoaiKhach, CMND, DiaChi)
                VALUES (@maPhieu, @stt, @TenKhach, @MaLoaiKhach, @CMND, @DiaChi)
                """, new { maPhieu, stt = i + 1, k.TenKhach, k.MaLoaiKhach, k.CMND, k.DiaChi }, tx);
        }
    }

    /// <summary>Chỉ dùng khi thay danh sách khách của phiếu Đang thuê (UC10.2).</summary>
    public void XoaTheoPhieu(int maPhieu, GiaoDich tx)
        => DataProvider.ExecuteNonQuery("DELETE FROM dbo.KHACHLUUTRU WHERE MaPhieuThue = @maPhieu",
            new { maPhieu }, tx);
}
