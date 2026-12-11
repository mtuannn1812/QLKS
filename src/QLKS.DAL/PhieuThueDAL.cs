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

    /// <summary>TODO [Quân - MH08]: UPDATE nhiều phiếu từ @tu sang @den, trả số dòng đổi được.</summary>
    public int CapNhatTrangThaiNhieu(List<int> dsMa, byte tu, byte den, GiaoDich tx)
        => throw new NotImplementedException("TODO [Quân - MH08] PhieuThueDAL.CapNhatTrangThaiNhieu");

    /// <summary>
    /// TODO [Quân - MH08]: mỗi phiếu một CTHoaDonDTO với MaPhong, TenPhong, MaLoaiPhong, DonGia hiện hành,
    /// NgayBatDauThue, SoKhach (COUNT khách) và CoKhachNuocNgoai (có khách loại ApDungHeSo = 1).
    /// </summary>
    public List<CTHoaDonDTO> LayDuLieuTinhTien(List<int> dsMa, GiaoDich? tx = null)
        => throw new NotImplementedException("TODO [Quân - MH08] PhieuThueDAL.LayDuLieuTinhTien");
}
