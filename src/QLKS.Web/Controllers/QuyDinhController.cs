using Microsoft.AspNetCore.Mvc;
using QLKS.BUS;
using QLKS.DTO;
using QLKS.Web.HaTang;

namespace QLKS.Web.Controllers;

public class QuyDinhController : Controller
{
    [HttpGet, CanQuyen("UC06.1")]
    public IActionResult LoaiPhong()
    {
        var bus = new QuyDinhBUS(User.LayPhien());
        return View(bus.LayTatCaLoaiPhong());
    }

    [HttpPost, ValidateAntiForgeryToken, CanQuyen("UC06.1")]
    public IActionResult LoaiPhong(List<LoaiPhongDTO> ds)
    {
        var bus = new QuyDinhBUS(User.LayPhien());
        var kq = bus.LuuLoaiPhong(ds);
        TempData["ThongBao"] = kq.ThongBao;
        TempData["LoaiThongBao"] = kq.ThanhCong ? "thanhcong" : "loi";
        if (kq.ThanhCong) return RedirectToAction(nameof(LoaiPhong));
        return View(ds ?? new List<LoaiPhongDTO>());
    }

    [HttpGet, CanQuyen("UC06.2")]
    public IActionResult Khach()
    {
        var bus = new QuyDinhBUS(User.LayPhien());
        ViewBag.SoKhachToiDa = bus.LaySoKhachToiDa();
        return View(bus.LayTatCaLoaiKhach());
    }

    [HttpPost, ValidateAntiForgeryToken, CanQuyen("UC06.2")]
    public IActionResult Khach(List<LoaiKhachDTO> ds, int soKhachToiDa)
    {
        var bus = new QuyDinhBUS(User.LayPhien());
        var kq = bus.LuuQuyDinhKhach(ds, soKhachToiDa);
        TempData["ThongBao"] = kq.ThongBao;
        TempData["LoaiThongBao"] = kq.ThanhCong ? "thanhcong" : "loi";
        if (kq.ThanhCong) return RedirectToAction(nameof(Khach));
        ViewBag.SoKhachToiDa = soKhachToiDa;
        ViewBag.TruongLoi = kq.TruongLoi;
        return View(ds ?? new List<LoaiKhachDTO>());
    }

    [HttpGet, CanQuyen("UC06.3")]
    public IActionResult PhuThu()
    {
        var bus = new QuyDinhBUS(User.LayPhien());
        ViewBag.TyLePhanTram = bus.LayThamSo("TyLePhuThu") * 100m;
        ViewBag.SoKhachBatDauPhuThu = (int)bus.LayThamSo("SoKhachBatDauPhuThu");
        ViewBag.HeSoKhachNuocNgoai = bus.LayThamSo("HeSoKhachNuocNgoai");
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken, CanQuyen("UC06.3")]
    public IActionResult PhuThu(decimal tyLePhanTram)
    {
        var bus = new QuyDinhBUS(User.LayPhien());
        decimal tyLe = Math.Round(tyLePhanTram / 100m, 4, MidpointRounding.AwayFromZero);
        var kq = bus.LuuTyLePhuThu(tyLe);
        TempData["ThongBao"] = kq.ThongBao;
        TempData["LoaiThongBao"] = kq.ThanhCong ? "thanhcong" : "loi";
        if (kq.ThanhCong) return RedirectToAction(nameof(PhuThu));
        ViewBag.TyLePhanTram = tyLePhanTram;
        ViewBag.SoKhachBatDauPhuThu = (int)bus.LayThamSo("SoKhachBatDauPhuThu");
        ViewBag.HeSoKhachNuocNgoai = bus.LayThamSo("HeSoKhachNuocNgoai");
        ViewBag.TruongLoi = kq.TruongLoi;
        return View();
    }
}
