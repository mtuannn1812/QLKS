using ClosedXML.Excel;
using QLKS.DTO;

namespace QLKS.BUS.TienIch;

/// <summary>
/// Xuất BM5 ra .xlsx bằng ClosedXML (Bảng 3.6). Phụ trách: Đặng Quang Vinh (MH09 - UC05.2).
/// Bản web: trả về mảng byte để trình duyệt tải xuống, thay cho đường dẫn tệp của bản WinForms.
/// </summary>
public static class ExcelExporter
{
    public static byte[] XuatBaoCaoDoanhThu(BaoCaoDTO bc)
    {
        ArgumentNullException.ThrowIfNull(bc);

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add($"BM5_T{bc.Thang:D2}_{bc.Nam}");

        // Tiêu đề biểu mẫu BM5
        ws.Range("A1:D1").Merge();
        ws.Cell("A1").Value = "BÁO CÁO DOANH THU THEO LOẠI PHÒNG";
        ws.Cell("A1").Style.Font.Bold = true;
        ws.Cell("A1").Style.Font.FontSize = 14;
        ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        ws.Range("A2:D2").Merge();
        ws.Cell("A2").Value = $"Tháng {bc.Thang:D2}/{bc.Nam}";
        ws.Cell("A2").Style.Font.Italic = true;
        ws.Cell("A2").Style.Font.FontSize = 11;
        ws.Cell("A2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        // Dòng tiêu đề bảng (dòng 4)
        ws.Cell(4, 1).Value = "STT";
        ws.Cell(4, 2).Value = "Loại phòng";
        ws.Cell(4, 3).Value = "Doanh thu (đồng)";
        ws.Cell(4, 4).Value = "Tỷ lệ";

        var header = ws.Range("A4:D4");
        header.Style.Font.Bold = true;
        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#F0F1F3");
        header.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        ws.Cell(4, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Cell(4, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
        ws.Cell(4, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

        // Dữ liệu từng loại phòng
        int dongHienTai = 5;
        var dsDong = bc.DanhSachDong ?? new List<DongBaoCaoDTO>();
        for (int i = 0; i < dsDong.Count; i++)
        {
            var d = dsDong[i];
            ws.Cell(dongHienTai, 1).Value = i + 1;
            ws.Cell(dongHienTai, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            ws.Cell(dongHienTai, 2).Value = d.TenLoaiPhong;

            ws.Cell(dongHienTai, 3).Value = d.DoanhThu;
            ws.Cell(dongHienTai, 3).Style.NumberFormat.Format = "#,##0";
            ws.Cell(dongHienTai, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

            ws.Cell(dongHienTai, 4).Value = d.TyLe / 100m;
            ws.Cell(dongHienTai, 4).Style.NumberFormat.Format = "0.00%";
            ws.Cell(dongHienTai, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

            dongHienTai++;
        }

        // Dòng tổng cộng
        ws.Range(dongHienTai, 1, dongHienTai, 2).Merge();
        ws.Cell(dongHienTai, 1).Value = "Tổng doanh thu";
        ws.Cell(dongHienTai, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

        ws.Cell(dongHienTai, 3).Value = bc.TongDoanhThu;
        ws.Cell(dongHienTai, 3).Style.NumberFormat.Format = "#,##0";
        ws.Cell(dongHienTai, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

        ws.Cell(dongHienTai, 4).Value = bc.TongDoanhThu > 0m ? 1m : 0m;
        ws.Cell(dongHienTai, 4).Style.NumberFormat.Format = "0.00%";
        ws.Cell(dongHienTai, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

        var tongRow = ws.Range(dongHienTai, 1, dongHienTai, 4);
        tongRow.Style.Font.Bold = true;
        tongRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#F8F9FA");

        // Viền toàn bảng
        var bang = ws.Range(4, 1, dongHienTai, 4);
        bang.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        bang.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        // Độ rộng cột cố định hợp lý (không phụ thuộc font hệ điều hành)
        ws.Column(1).Width = 8;
        ws.Column(2).Width = 28;
        ws.Column(3).Width = 22;
        ws.Column(4).Width = 14;

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }
}
