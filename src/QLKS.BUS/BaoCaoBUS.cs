using QLKS.BUS.TienIch;
using QLKS.DAL;
using QLKS.DTO;

namespace QLKS.BUS;

/// <summary>Báo cáo doanh thu tháng UC05.1, UC05.2 (Bảng 3.51). Phụ trách: Đặng Quang Vinh.</summary>
public class BaoCaoBUS
{
    private readonly PhienLamViec _phien;
    private readonly PhanQuyenBUS _quyen;

    public BaoCaoBUS(PhienLamViec phien) { _phien = phien; _quyen = new PhanQuyenBUS(phien); }

    /// <summary>
    /// TODO [Vinh - MH09] UC05.1: tháng 1-12, kỳ không sau tháng hiện tại; mọi loại phòng có dòng;
    /// tỷ lệ = doanh thu loại / tổng × 100, làm tròn 2 chữ số AwayFromZero; tổng = 0 thì mọi tỷ lệ = 0.
    /// </summary>
    public BaoCaoDTO LapBaoCao(int thang, int nam)
        => throw new NotImplementedException("TODO [Vinh - MH09] BaoCaoBUS.LapBaoCao");

    /// <summary>TODO [Vinh - MH09, P3] UC05.2: kiểm tra quyền UC05.2 rồi gọi ExcelExporter.</summary>
    public KetQua XuatExcel(BaoCaoDTO bc)
        => throw new NotImplementedException("TODO [Vinh - MH09, P3] BaoCaoBUS.XuatExcel");
}
