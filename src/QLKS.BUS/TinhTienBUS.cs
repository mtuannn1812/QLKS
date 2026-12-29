using QLKS.DTO;

namespace QLKS.BUS;

/// <summary>
/// Quy tắc tính tiền (Bảng 3.48, 3.49). Đã làm sẵn và có kiểm thử trong tests/QLKS.KiemThu.
/// T = G × N × (1 + p·a) × (1 + (k − 1)·b), làm tròn đến đồng theo MidpointRounding.AwayFromZero.
/// </summary>
public class TinhTienBUS
{
    private readonly Func<string, decimal> _layThamSo;

    /// <summary>Dùng trong chương trình: đọc tham số hiện hành từ THAMSO.</summary>
    public TinhTienBUS(QuyDinhBUS quyDinh) : this(quyDinh.LayThamSo) { }

    /// <summary>Dùng khi đã đọc sẵn tham số (tính nhiều phiếu một lượt) và khi kiểm thử, không cần CSDL.</summary>
    public TinhTienBUS(Func<string, decimal> layThamSo) => _layThamSo = layThamSo;

    /// <summary>N = max(1, ngày lập hóa đơn − ngày bắt đầu thuê), tính theo ngày lịch (XN01).</summary>
    public int TinhSoNgayThue(DateTime ngayBD, DateTime ngayHD)
        => Math.Max(1, (ngayHD.Date - ngayBD.Date).Days);

    /// <summary>Tính và ghi lại tỷ lệ, hệ số đã áp dụng vào dòng chi tiết; trả thành tiền.</summary>
    public decimal TinhThanhTien(CTHoaDonDTO ct)
    {
        decimal p = _layThamSo("TyLePhuThu");
        decimal m = _layThamSo("SoKhachBatDauPhuThu");
        decimal k = _layThamSo("HeSoKhachNuocNgoai");

        ct.TyLePhuThu = ct.SoKhach >= m ? p : 0m;                 // p·a
        ct.HeSoKhachNuocNgoai = ct.CoKhachNuocNgoai ? k : 1m;     // 1 + (k − 1)·b
        decimal t = ct.DonGia * ct.SoNgayThue * (1 + ct.TyLePhuThu) * ct.HeSoKhachNuocNgoai;
        ct.ThanhTien = Math.Round(t, 0, MidpointRounding.AwayFromZero);
        return ct.ThanhTien;
    }

    /// <summary>V = tổng thành tiền các dòng đã làm tròn (công thức 1.2).</summary>
    public decimal TinhTriGia(List<CTHoaDonDTO> ds) => ds.Sum(ct => ct.ThanhTien);
}
