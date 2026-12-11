using QLKS.DTO;

namespace QLKS.DAL;

/// <summary>Bảng LOAIPHONG. Phụ trách: Lê Anh Tiến (MH10). Vinh dùng LayDangApDung() cho MH03.</summary>
public class LoaiPhongDAL
{
    public List<LoaiPhongDTO> LayTatCa()
        => throw new NotImplementedException("TODO [Tiến - MH10] LoaiPhongDAL.LayTatCa");

    public List<LoaiPhongDTO> LayDangApDung()
        => throw new NotImplementedException("TODO [Tiến - làm sớm ngày 2 vì MH03 cần] LoaiPhongDAL.LayDangApDung");

    public int Them(LoaiPhongDTO dto, GiaoDich tx)
        => throw new NotImplementedException("TODO [Tiến - MH10] LoaiPhongDAL.Them");

    public int CapNhat(LoaiPhongDTO dto, GiaoDich tx)
        => throw new NotImplementedException("TODO [Tiến - MH10] LoaiPhongDAL.CapNhat");
}
