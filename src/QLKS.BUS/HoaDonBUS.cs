using QLKS.BUS.TienIch;
using QLKS.DAL;
using QLKS.DTO;

namespace QLKS.BUS;

/// <summary>Lập hóa đơn UC04 (Bảng 3.48, mã giả Bảng 3.50). Phụ trách: Trần Đăng Quân. Tính tiền dùng TinhTienBUS (đã có).</summary>
public class HoaDonBUS
{
    private readonly PhienLamViec _phien;
    private readonly PhanQuyenBUS _quyen;
    private readonly TinhTienBUS _tinhTien;

    public HoaDonBUS(PhienLamViec phien)
    {
        _phien = phien;
        _quyen = new PhanQuyenBUS(phien);
        _tinhTien = new TinhTienBUS(new QuyDinhBUS(phien));
    }

    /// <summary>TODO [Quân - MH08]: các phiếu TrangThai = 1.</summary>
    public List<PhieuThueDTO> LayPhieuDangThue()
        => throw new NotImplementedException("TODO [Quân - MH08] HoaDonBUS.LayPhieuDangThue");

    /// <summary>
    /// TODO [Quân - MH08]: PhieuThueDAL.LayDuLieuTinhTien → với mỗi dòng: SoNgayThue = _tinhTien.TinhSoNgayThue(..., DateTime.Today);
    /// _tinhTien.TinhThanhTien(ct) → TriGia = _tinhTien.TinhTriGia(ds). Không ghi dữ liệu.
    /// </summary>
    public HoaDonDTO TinhTamTinh(List<int> dsMaPhieu)
        => throw new NotImplementedException("TODO [Quân - MH08] HoaDonBUS.TinhTamTinh");

    /// <summary>TODO [Quân - MH08] UC04: làm đúng mã giả Bảng 3.50 (giao dịch, tính lại tiền, so với trị giá đã xem).</summary>
    public KetQua LapHoaDon(HoaDonDTO hd)
        => throw new NotImplementedException("TODO [Quân - MH08] HoaDonBUS.LapHoaDon");
}
