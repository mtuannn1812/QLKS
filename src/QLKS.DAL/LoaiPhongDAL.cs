using System.Data;
using QLKS.DTO;

namespace QLKS.DAL;

public class LoaiPhongDAL
{
    public List<LoaiPhongDTO> LayTatCa(GiaoDich? tx = null)
    {
        var bang = DataProvider.ExecuteQuery(
            "SELECT MaLoaiPhong, TenLoaiPhong, DonGia, ConApDung FROM LOAIPHONG ORDER BY MaLoaiPhong",
            null,
            tx);
        return ChuyenDanhSach(bang);
    }

    public List<LoaiPhongDTO> LayDangApDung()
    {
        var bang = DataProvider.ExecuteQuery(
            "SELECT MaLoaiPhong, TenLoaiPhong, DonGia, ConApDung FROM LOAIPHONG WHERE ConApDung = 1 ORDER BY MaLoaiPhong");
        return ChuyenDanhSach(bang);
    }

    public int Them(LoaiPhongDTO dto, GiaoDich tx)
    {
        var kq = DataProvider.ExecuteScalar(
            @"INSERT INTO LOAIPHONG (TenLoaiPhong, DonGia, ConApDung)
              VALUES (@ten, @donGia, @conApDung);
              SELECT CAST(SCOPE_IDENTITY() AS int);",
            new { ten = dto.TenLoaiPhong, donGia = dto.DonGia, conApDung = dto.ConApDung },
            tx);
        return Convert.ToInt32(kq);
    }

    public int CapNhat(LoaiPhongDTO dto, GiaoDich tx)
        => DataProvider.ExecuteNonQuery(
            @"UPDATE LOAIPHONG
              SET TenLoaiPhong = @ten, DonGia = @donGia, ConApDung = @conApDung
              WHERE MaLoaiPhong = @ma",
            new { ma = dto.MaLoaiPhong, ten = dto.TenLoaiPhong, donGia = dto.DonGia, conApDung = dto.ConApDung },
            tx);

    private static List<LoaiPhongDTO> ChuyenDanhSach(DataTable bang)
        => bang.Rows.Cast<DataRow>().Select(r => new LoaiPhongDTO
        {
            MaLoaiPhong = r.Lay<int>("MaLoaiPhong"),
            TenLoaiPhong = r.Lay<string>("TenLoaiPhong"),
            DonGia = r.Lay<decimal>("DonGia"),
            ConApDung = r.Lay<bool>("ConApDung")
        }).ToList();
}
