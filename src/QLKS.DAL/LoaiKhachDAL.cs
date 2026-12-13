using QLKS.DTO;

namespace QLKS.DAL;

/// <summary>Bảng LOAIKHACH. Phụ trách: Lê Anh Tiến (MH11). Phương dùng LayDangApDung() cho MH05.</summary>
public class LoaiKhachDAL
{
    public List<LoaiKhachDTO> LayTatCa()
        => throw new NotImplementedException("TODO [Tiến - MH11] LoaiKhachDAL.LayTatCa");

    public List<LoaiKhachDTO> LayDangApDung()
        => DataProvider.ExecuteQuery("""
            SELECT MaLoaiKhach, TenLoaiKhach, ApDungHeSo, ConApDung
            FROM dbo.LOAIKHACH WHERE ConApDung = 1
            ORDER BY TenLoaiKhach, MaLoaiKhach
            """).Rows.Cast<System.Data.DataRow>().Select(r => new LoaiKhachDTO
            {
                MaLoaiKhach = r.Lay<int>("MaLoaiKhach"),
                TenLoaiKhach = r.Lay<string>("TenLoaiKhach"),
                ApDungHeSo = r.Lay<bool>("ApDungHeSo"),
                ConApDung = r.Lay<bool>("ConApDung")
            }).ToList();

    public int Them(LoaiKhachDTO dto, GiaoDich tx)
        => throw new NotImplementedException("TODO [Tiến - MH11] LoaiKhachDAL.Them");

    public int CapNhat(LoaiKhachDTO dto, GiaoDich tx)
        => throw new NotImplementedException("TODO [Tiến - MH11] LoaiKhachDAL.CapNhat");
}
