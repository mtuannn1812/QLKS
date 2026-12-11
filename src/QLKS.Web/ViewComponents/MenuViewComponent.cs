using Microsoft.AspNetCore.Mvc;
using QLKS.BUS;
using QLKS.Web.HaTang;

namespace QLKS.Web.ViewComponents;

/// <summary>Menu chính: chỉ hiện chức năng thuộc quyền (Bảng 3.58 - mnuChinh).</summary>
public class MenuViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var phien = UserClaimsPrincipal.LayPhien();
        List<string> quyen;
        try { quyen = new PhanQuyenBUS(phien).LayDanhSachChucNang(); }
        catch { quyen = new(); }
        var nhom = DanhMucManHinh.ThuTuNhom
            .Select(n => (Nhom: n, Muc: DanhMucManHinh.TatCa
                .Where(m => m.Nhom == n && m.DuongDan != null && m.MaChucNang != null && quyen.Contains(m.MaChucNang))
                .ToList()))
            .Where(x => x.Muc.Count > 0)
            .ToList();
        return View(nhom);
    }
}
