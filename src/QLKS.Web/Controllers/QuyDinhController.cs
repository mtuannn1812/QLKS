using Microsoft.AspNetCore.Mvc;
using QLKS.BUS;
using QLKS.Web.HaTang;

namespace QLKS.Web.Controllers;

/// <summary>Phụ trách: Lê Anh Tiến. Mẫu: tạo BUS bằng new XxxBUS(User.LayPhien()).</summary>
public class QuyDinhController : Controller
{
    /// <summary>MH10. TODO: thay View("DangXayDung", ...) bằng view thật Views/QuyDinh/LoaiPhong.cshtml.</summary>
    [HttpGet, CanQuyen("UC06.1")]
    public IActionResult LoaiPhong() => View("DangXayDung", DanhMucManHinh.Lay("MH10"));

    /// <summary>MH11. TODO: thay View("DangXayDung", ...) bằng view thật Views/QuyDinh/Khach.cshtml.</summary>
    [HttpGet, CanQuyen("UC06.2")]
    public IActionResult Khach() => View("DangXayDung", DanhMucManHinh.Lay("MH11"));

    /// <summary>MH12. TODO: thay View("DangXayDung", ...) bằng view thật Views/QuyDinh/PhuThu.cshtml.</summary>
    [HttpGet, CanQuyen("UC06.3")]
    public IActionResult PhuThu() => View("DangXayDung", DanhMucManHinh.Lay("MH12"));
}
