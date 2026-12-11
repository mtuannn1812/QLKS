using Microsoft.AspNetCore.Mvc;
using QLKS.BUS;
using QLKS.Web.HaTang;

namespace QLKS.Web.Controllers;

/// <summary>Phụ trách: Lê Huỳnh Thanh Phương. Mẫu: tạo BUS bằng new XxxBUS(User.LayPhien()).</summary>
public class PhieuThueController : Controller
{
    /// <summary>MH05. TODO: thay View("DangXayDung", ...) bằng view thật Views/PhieuThue/Lap.cshtml.</summary>
    [HttpGet, CanQuyen("UC02")]
    public IActionResult Lap() => View("DangXayDung", DanhMucManHinh.Lay("MH05"));

    /// <summary>MH06. TODO: thay View("DangXayDung", ...) bằng view thật Views/PhieuThue/DanhSach.cshtml.</summary>
    [HttpGet, CanQuyen("UC10.1")]
    public IActionResult DanhSach() => View("DangXayDung", DanhMucManHinh.Lay("MH06"));

    /// <summary>MH07. TODO: thay View("DangXayDung", ...) bằng view thật Views/PhieuThue/XacNhan.cshtml.</summary>
    [HttpGet, CanQuyen("UC10.3")]
    public IActionResult XacNhan() => View("DangXayDung", DanhMucManHinh.Lay("MH07"));
}
