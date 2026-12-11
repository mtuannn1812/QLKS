using Microsoft.AspNetCore.Mvc;
using QLKS.BUS;
using QLKS.Web.HaTang;

namespace QLKS.Web.Controllers;

/// <summary>Phụ trách: Trần Đăng Quân. Mẫu: tạo BUS bằng new XxxBUS(User.LayPhien()).</summary>
public class HoaDonController : Controller
{
    /// <summary>MH08. TODO: thay View("DangXayDung", ...) bằng view thật Views/HoaDon/Lap.cshtml.</summary>
    [HttpGet, CanQuyen("UC04")]
    public IActionResult Lap() => View("DangXayDung", DanhMucManHinh.Lay("MH08"));
}
