using System.Data.Common;
using Microsoft.AspNetCore.Mvc;
using QLKS.BUS;
using QLKS.DTO;
using QLKS.Web.HaTang;

namespace QLKS.Web.Controllers;

/// <summary>MH09 - Báo cáo doanh thu tháng theo loại phòng (UC05.1, UC05.2 - BM5). Phụ trách: Đặng Quang Vinh.</summary>
public class BaoCaoController : Controller
{
    /// <summary>MH09 - Lập và hiển thị báo cáo doanh thu tháng (BM5 - UC05.1).</summary>
    [HttpGet, CanQuyen("UC05.1")]
    public IActionResult Thang(int? thang, int? nam)
    {
        var homNay = DateTime.Today;
        int thangChon = thang ?? homNay.Month;
        int namChon = nam ?? homNay.Year;

        ViewBag.Thang = thangChon;
        ViewBag.Nam = namChon;
        ViewBag.NamHienTai = homNay.Year;

        var phien = User.LayPhien();
        var bus = new BaoCaoBUS(phien);

        try
        {
            ViewBag.CoQuyenXuatExcel = new PhanQuyenBUS(phien).KiemTraQuyen("UC05.2");
            var baoCao = bus.LapBaoCao(thangChon, namChon);
            return View(baoCao);
        }
        catch (UnauthorizedAccessException)
        {
            return RedirectToAction("KhongCoQuyen", "Home");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            ViewBag.Loi = LayThongBaoSach(ex.Message);
            ViewBag.TruongLoi = ex.ParamName;
            return View((BaoCaoDTO?)null);
        }
        catch (DbException)
        {
            ViewBag.Loi = "Không kết nối được cơ sở dữ liệu. Không thể lập báo cáo lúc này.";
            return View((BaoCaoDTO?)null);
        }
    }

    /// <summary>MH09 - Xuất báo cáo doanh thu tháng ra tệp Excel .xlsx (UC05.2 - BM5).</summary>
    [HttpGet, CanQuyen("UC05.2")]
    public IActionResult XuatExcel(int thang, int nam)
    {
        var bus = new BaoCaoBUS(User.LayPhien());
        try
        {
            var baoCao = bus.LapBaoCao(thang, nam);
            var kq = bus.XuatExcel(baoCao);
            if (!kq.ThanhCong || kq.DuLieu is not byte[] noiDung)
            {
                TempData["ThongBao"] = kq.ThongBao;
                TempData["LoaiThongBao"] = "loi";
                return RedirectToAction(nameof(Thang), new { thang, nam });
            }

            string tenTep = $"BaoCaoDoanhThu_{nam}_{thang:D2}.xlsx";
            return File(noiDung, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", tenTep);
        }
        catch (UnauthorizedAccessException)
        {
            return RedirectToAction("KhongCoQuyen", "Home");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            TempData["ThongBao"] = LayThongBaoSach(ex.Message);
            TempData["LoaiThongBao"] = "loi";
            return RedirectToAction(nameof(Thang), new { thang, nam });
        }
        catch (DbException)
        {
            TempData["ThongBao"] = "Không kết nối được cơ sở dữ liệu. Không thể xuất tệp Excel lúc này.";
            TempData["LoaiThongBao"] = "loi";
            return RedirectToAction(nameof(Thang), new { thang, nam });
        }
    }

    private static string LayThongBaoSach(string thongBao)
    {
        int viTri = thongBao.IndexOf(" (Parameter '", StringComparison.Ordinal);
        return viTri > 0 ? thongBao[..viTri] : thongBao;
    }
}
