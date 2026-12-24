using System.Data;
using QLKS.DTO;

namespace QLKS.DAL;

public class LoaiKhachDAL
{
    public List<LoaiKhachDTO> LayTatCa(GiaoDich? tx = null)
    {
        var bang = DataProvider.ExecuteQuery(
            "SELECT MaLoaiKhach, TenLoaiKhach, ApDungHeSo, ConApDung FROM LOAIKHACH ORDER BY MaLoaiKhach",
            null,
            tx);
        return ChuyenDanhSach(bang);
    }

    public List<LoaiKhachDTO> LayDangApDung()
    {
        var bang = DataProvider.ExecuteQuery(
            "SELECT MaLoaiKhach, TenLoaiKhach, ApDungHeSo, ConApDung FROM LOAIKHACH WHERE ConApDung = 1 ORDER BY MaLoaiKhach");
        return ChuyenDanhSach(bang);
    }

    public int Them(LoaiKhachDTO dto, GiaoDich tx)
    {
        var kq = DataProvider.ExecuteScalar(
            @"INSERT INTO LOAIKHACH (TenLoaiKhach, ApDungHeSo, ConApDung)
              VALUES (@ten, @apDungHeSo, @conApDung);
              SELECT CAST(SCOPE_IDENTITY() AS int);",
            new { ten = dto.TenLoaiKhach, apDungHeSo = dto.ApDungHeSo, conApDung = dto.ConApDung },
            tx);
        return Convert.ToInt32(kq);
    }

    public int CapNhat(LoaiKhachDTO dto, GiaoDich tx)
        => DataProvider.ExecuteNonQuery(
            @"UPDATE LOAIKHACH
              SET TenLoaiKhach = @ten, ApDungHeSo = @apDungHeSo, ConApDung = @conApDung
              WHERE MaLoaiKhach = @ma",
            new { ma = dto.MaLoaiKhach, ten = dto.TenLoaiKhach, apDungHeSo = dto.ApDungHeSo, conApDung = dto.ConApDung },
            tx);

    private static List<LoaiKhachDTO> ChuyenDanhSach(DataTable bang)
        => bang.Rows.Cast<DataRow>().Select(r => new LoaiKhachDTO
        {
            MaLoaiKhach = r.Lay<int>("MaLoaiKhach"),
            TenLoaiKhach = r.Lay<string>("TenLoaiKhach"),
            ApDungHeSo = r.Lay<bool>("ApDungHeSo"),
            ConApDung = r.Lay<bool>("ConApDung")
        }).ToList();
}
