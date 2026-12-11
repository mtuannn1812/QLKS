using Microsoft.AspNetCore.Mvc;
using QLKS.BUS;
using QLKS.Web.HaTang;

namespace QLKS.Web.Controllers;

/// <summary>Phụ trách: Trần Đăng Quân. Mẫu: tạo BUS bằng new XxxBUS(User.LayPhien()).</summary>
public class TaiKhoanController : Controller
{
    /// <summary>MH13. TODO: thay View("DangXayDung", ...) bằng view thật Views/TaiKhoan/Index.cshtml.</summary>
    [HttpGet, CanQuyen("UC09.1")]
    public IActionResult Index() => View("DangXayDung", DanhMucManHinh.Lay("MH13"));

    /// <summary>MH14. TODO: thay View("DangXayDung", ...) bằng view thật Views/TaiKhoan/ThongTin.cshtml.</summary>
    [HttpGet, CanQuyen("UC09.2")]
    public IActionResult ThongTin() => View("DangXayDung", DanhMucManHinh.Lay("MH14"));
}
