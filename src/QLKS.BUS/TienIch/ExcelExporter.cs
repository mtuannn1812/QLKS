using QLKS.DTO;

namespace QLKS.BUS.TienIch;

/// <summary>
/// Xuất BM5 ra .xlsx bằng ClosedXML (Bảng 3.6). Phụ trách: Đặng Quang Vinh (MH09) - mức P3, làm nếu kịp.
/// Cài thư viện: dotnet add src/QLKS.BUS package ClosedXML
/// Bản web: trả về mảng byte để trình duyệt tải xuống, thay cho đường dẫn tệp của bản WinForms.
/// </summary>
public static class ExcelExporter
{
    public static byte[] XuatBaoCaoDoanhThu(BaoCaoDTO bc)
        => throw new NotImplementedException("TODO [Vinh - MH09, P3] ExcelExporter.XuatBaoCaoDoanhThu");
}
