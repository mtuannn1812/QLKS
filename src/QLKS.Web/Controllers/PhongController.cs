using Microsoft.AspNetCore.Mvc;
using QLKS.BUS;
using QLKS.Web.HaTang;

namespace QLKS.Web.Controllers;

/// <summary>Phụ trách: Đặng Quang Vinh. Mẫu: tạo BUS bằng new XxxBUS(User.LayPhien()).</summary>
public class PhongController : Controller
{
    /// <summary>MH03. TODO: thay View("DangXayDung", ...) bằng view thật Views/Phong/DanhMuc.cshtml.</summary>
    [HttpGet, CanQuyen("UC01")]
    public IActionResult DanhMuc() => View("DangXayDung", DanhMucManHinh.Lay("MH03"));

    /// <summary>MH04. TODO: thay View("DangXayDung", ...) bằng view thật Views/Phong/TraCuu.cshtml.</summary>
    [HttpGet, CanQuyen("UC03")]
    public IActionResult TraCuu() => View("DangXayDung", DanhMucManHinh.Lay("MH04"));
}
