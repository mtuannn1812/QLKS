using QLKS.BUS.TienIch;
using QLKS.DAL;
using QLKS.DTO;

namespace QLKS.BUS;

/// <summary>Vòng đời phiếu thuê: UC02, UC10.1-UC10.4 (Bảng 3.47). Phụ trách: Lê Huỳnh Thanh Phương.</summary>
public class PhieuThueBUS
{
    private readonly PhienLamViec _phien;
    private readonly PhanQuyenBUS _quyen;

    public PhieuThueBUS(PhienLamViec phien) { _phien = phien; _quyen = new PhanQuyenBUS(phien); }

    /// <summary>TODO [Phương - MH05]: các phòng TinhTrang = 0.</summary>
    public List<PhongDTO> LayPhongTrong()
        => throw new NotImplementedException("TODO [Phương - MH05] PhieuThueBUS.LayPhongTrong");

    /// <summary>TODO [Phương - MH05]: có phòng; ngày bắt đầu không sau hôm nay; ≥ 1 khách đủ thông tin; CMND không trùng trong phiếu.</summary>
    public KetQua KiemTraPhieu(PhieuThueDTO p)
        => throw new NotImplementedException("TODO [Phương - MH05] PhieuThueBUS.KiemTraPhieu");

    /// <summary>
    /// TODO [Phương - MH05] UC02: KiemTraQuyen("UC02") → KiemTraPhieu → mở giao dịch → số khách ≤ SoKhachToiDa, loại khách còn áp dụng
    /// → PhongDAL.CapNhatTinhTrang(0→1) phải đổi đúng 1 dòng → thêm PHIEUTHUE, KHACHLUUTRU → lịch sử TAO → Commit. Trả mã phiếu.
    /// </summary>
    public KetQua LapPhieuThue(PhieuThueDTO p)
        => throw new NotImplementedException("TODO [Phương - MH05] PhieuThueBUS.LapPhieuThue");

    /// <summary>TODO [Phương - MH06, P3] UC10.1: khoảng ngày đảo ngược thì báo lỗi.</summary>
    public List<PhieuThueDTO> TraCuu(TieuChiPhieuDTO tc)
        => throw new NotImplementedException("TODO [Phương - MH06] PhieuThueBUS.TraCuu");

    public PhieuThueDTO? LayChiTiet(int ma)
        => throw new NotImplementedException("TODO [Phương - MH06] PhieuThueBUS.LayChiTiet");

    /// <summary>TODO [Phương, P3] UC10.2: số khách từ 1 đến max(SoKhachToiDa, số khách đang lưu); kiểm tra PhienBan.</summary>
    public KetQua CapNhatKhach(PhieuThueDTO p)
        => throw new NotImplementedException("TODO [Phương, P3] PhieuThueBUS.CapNhatKhach");

    /// <summary>TODO [Phương - MH07, P3] UC10.3: lý do 1-200 ký tự, xn = true; 1 → 3 có điều kiện PhienBan; phòng về Trống; lịch sử HUY.</summary>
    public KetQua HuyPhieu(int ma, string lyDo, byte[] pb, bool xn)
        => throw new NotImplementedException("TODO [Phương - MH07, P3] PhieuThueBUS.HuyPhieu");

    /// <summary>TODO [Phương - MH07, P3] UC10.4: phòng phải đang Trống; 3 → 1; lịch sử KHOIPHUC.</summary>
    public KetQua KhoiPhucPhieu(int ma, string lyDo, byte[] pb)
        => throw new NotImplementedException("TODO [Phương - MH07, P3] PhieuThueBUS.KhoiPhucPhieu");
}
