using QLKS.DTO;

namespace QLKS.DAL;

/// <summary>Bảng LOAIKHACH. Phụ trách: Lê Anh Tiến (MH11). Phương dùng LayDangApDung() cho MH05.</summary>
public class LoaiKhachDAL
{
    public List<LoaiKhachDTO> LayTatCa()
        => throw new NotImplementedException("TODO [Tiến - MH11] LoaiKhachDAL.LayTatCa");

    public List<LoaiKhachDTO> LayDangApDung()
        => throw new NotImplementedException("TODO [Tiến - làm sớm ngày 2 vì MH05 cần] LoaiKhachDAL.LayDangApDung");

    public int Them(LoaiKhachDTO dto, GiaoDich tx)
        => throw new NotImplementedException("TODO [Tiến - MH11] LoaiKhachDAL.Them");

    public int CapNhat(LoaiKhachDTO dto, GiaoDich tx)
        => throw new NotImplementedException("TODO [Tiến - MH11] LoaiKhachDAL.CapNhat");
}
