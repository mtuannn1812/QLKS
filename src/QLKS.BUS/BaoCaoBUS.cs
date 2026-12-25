using System.Data;
using QLKS.BUS.TienIch;
using QLKS.DAL;
using QLKS.DTO;

namespace QLKS.BUS;

/// <summary>Báo cáo doanh thu tháng UC05.1, UC05.2 (Bảng 3.51). Phụ trách: Đặng Quang Vinh.</summary>
public class BaoCaoBUS
{
    private const string LoiKhongCoQuyen = "Không có quyền thực hiện chức năng.";

    private readonly PhienLamViec _phien;
    private readonly PhanQuyenBUS _quyen;
    private readonly HoaDonDAL _hoaDon = new();

    public BaoCaoBUS(PhienLamViec phien) { _phien = phien; _quyen = new PhanQuyenBUS(phien); }

    /// <summary>
    /// Lập báo cáo doanh thu tháng theo loại phòng (UC05.1 - BM5):
    /// tháng 1–12, kỳ không sau tháng hiện tại; mọi loại phòng có dòng;
    /// tỷ lệ = doanh thu loại / tổng × 100, làm tròn 2 chữ số AwayFromZero; tổng = 0 thì mọi tỷ lệ = 0.
    /// </summary>
    public BaoCaoDTO LapBaoCao(int thang, int nam)
    {
        if (!_quyen.KiemTraQuyen("UC05.1"))
            throw new UnauthorizedAccessException(LoiKhongCoQuyen);

        if (thang < 1 || thang > 12)
            throw new ArgumentOutOfRangeException(nameof(thang), "Tháng báo cáo phải từ 1 đến 12.");

        var homNay = DateTime.Today;
        if (nam < 1900 || nam > 9999)
            throw new ArgumentOutOfRangeException(nameof(nam), "Năm báo cáo không hợp lệ.");
        if (nam > homNay.Year || (nam == homNay.Year && thang > homNay.Month))
            throw new ArgumentOutOfRangeException(nameof(thang), "Kỳ báo cáo không được sau tháng hiện tại.");

        var bang = _hoaDon.TongHopDoanhThu(thang, nam);
        var dsDong = new List<DongBaoCaoDTO>(bang.Rows.Count);
        foreach (DataRow r in bang.Rows)
        {
            dsDong.Add(new DongBaoCaoDTO
            {
                MaLoaiPhong = Convert.ToInt32(r["MaLoaiPhong"]),
                TenLoaiPhong = Convert.ToString(r["TenLoaiPhong"]) ?? "",
                DoanhThu = r["DoanhThu"] is DBNull ? 0m : Convert.ToDecimal(r["DoanhThu"]),
            });
        }

        decimal tongDoanhThu = dsDong.Sum(d => d.DoanhThu);
        foreach (var dong in dsDong)
        {
            dong.TyLe = TinhTyLe(dong.DoanhThu, tongDoanhThu);
        }

        return new BaoCaoDTO
        {
            Thang = thang,
            Nam = nam,
            TongDoanhThu = tongDoanhThu,
            DanhSachDong = dsDong,
        };
    }

    internal static decimal TinhTyLe(decimal doanhThu, decimal tongDoanhThu)
        => tongDoanhThu == 0m
            ? 0m
            : Math.Round(doanhThu * 100m / tongDoanhThu, 2, MidpointRounding.AwayFromZero);

    /// <summary>Xuất báo cáo doanh thu tháng ra mảng byte .xlsx (UC05.2 - BM5).</summary>
    public KetQua XuatExcel(BaoCaoDTO bc)
    {
        if (!_quyen.KiemTraQuyen("UC05.2"))
            return KetQua.Loi(LoiKhongCoQuyen);

        if (bc is null)
            return KetQua.Loi("Không có dữ liệu báo cáo để xuất.");

        if (bc.Thang < 1 || bc.Thang > 12 || bc.Nam < 1900 || bc.Nam > 9999)
            return KetQua.Loi("Kỳ báo cáo không hợp lệ.");

        try
        {
            byte[] noiDung = ExcelExporter.XuatBaoCaoDoanhThu(bc);
            return KetQua.Dung(noiDung, $"Đã xuất báo cáo doanh thu tháng {bc.Thang:D2}/{bc.Nam}.");
        }
        catch (Exception)
        {
            return KetQua.Loi("Không xuất được tệp Excel. Vui lòng thử lại.");
        }
    }
}
