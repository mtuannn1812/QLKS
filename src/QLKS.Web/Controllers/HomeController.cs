using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLKS.BUS;
using QLKS.Web.HaTang;

namespace QLKS.Web.Controllers;

/// <summary>MH02 - Màn hình chính.</summary>
[Authorize]
public class HomeController : Controller
{
    public IActionResult Index()
    {
        var phien = User.LayPhien();
        ViewBag.Quyen = new PhanQuyenBUS(phien).LayDanhSachChucNang();
        return View(phien);
    }

    public IActionResult KhongCoQuyen() => View();

    [AllowAnonymous]
    public IActionResult Loi() => View();
}
