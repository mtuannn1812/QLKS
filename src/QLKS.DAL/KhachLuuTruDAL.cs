using QLKS.DTO;

namespace QLKS.DAL;

/// <summary>Bảng KHACHLUUTRU. Phụ trách: Lê Huỳnh Thanh Phương (MH05).</summary>
public class KhachLuuTruDAL
{
    public List<KhachLuuTruDTO> LayTheoPhieu(int maPhieu)
        => throw new NotImplementedException("TODO [Phương - MH05] KhachLuuTruDAL.LayTheoPhieu");

    public void ThemDanhSach(int maPhieu, List<KhachLuuTruDTO> ds, GiaoDich tx)
        => throw new NotImplementedException("TODO [Phương - MH05] KhachLuuTruDAL.ThemDanhSach");

    /// <summary>Chỉ dùng khi thay danh sách khách của phiếu Đang thuê (UC10.2).</summary>
    public void XoaTheoPhieu(int maPhieu, GiaoDich tx)
        => throw new NotImplementedException("TODO [Phương - UC10.2] KhachLuuTruDAL.XoaTheoPhieu");
}
