using System.Data.Common;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using QLKS.BUS;
using QLKS.BUS.TienIch;
using QLKS.Web.HaTang;

namespace QLKS.Web.Controllers;

/// <summary>MH01 - Đăng nhập (UC07) và đăng xuất (UC08).</summary>
public class DangNhapController : Controller
{
    [HttpGet]
    public IActionResult Index(string? returnUrl, bool biKhoa = false)
    {
        try
        {
            if (new TaiKhoanBUS(PhienLamViec.ChuaDangNhap).CanCaiDat()) return RedirectToAction("Index", "CaiDat");
        }
        catch (Exception ex) when (ex is DbException or InvalidOperationException)
        {
            ViewBag.Loi = "Không kết nối được cơ sở dữ liệu. Kiểm tra SQL Server và chuỗi kết nối trong appsettings.json.";
        }
        if (biKhoa) ViewBag.Loi = "Phiên làm việc đã kết thúc. Vui lòng đăng nhập lại.";
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(string? tenDangNhap, string? matKhau, string? returnUrl)
    {
        var kq = new TaiKhoanBUS(PhienLamViec.ChuaDangNhap).DangNhap(tenDangNhap, matKhau);
        if (!kq.ThanhCong)
        {
            ViewBag.Loi = kq.ThongBao;
            ViewBag.TruongLoi = kq.TruongLoi;
            ViewBag.TenDangNhap = tenDangNhap;   // giữ tên, xóa mật khẩu (Bảng 3.57)
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }
        var phien = (PhienLamViec)kq.DuLieu!;
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            PhienHienTai.TaoNguoiDung(phien, CookieAuthenticationDefaults.AuthenticationScheme));
        return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl) : RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DangXuat()
    {
        new TaiKhoanBUS(User.LayPhien()).DangXuat();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Index));
    }
}
