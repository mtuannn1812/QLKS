using Microsoft.AspNetCore.Mvc;
using QLKS.BUS;
using QLKS.Web.HaTang;

namespace QLKS.Web.Controllers;

/// <summary>Phụ trách: Đặng Quang Vinh. Mẫu: tạo BUS bằng new XxxBUS(User.LayPhien()).</summary>
public class BaoCaoController : Controller
{
    /// <summary>MH09. TODO: thay View("DangXayDung", ...) bằng view thật Views/BaoCao/Thang.cshtml.</summary>
    [HttpGet, CanQuyen("UC05.1")]
    public IActionResult Thang() => View("DangXayDung", DanhMucManHinh.Lay("MH09"));
}
