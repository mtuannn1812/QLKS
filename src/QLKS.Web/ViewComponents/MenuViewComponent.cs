using Microsoft.AspNetCore.Mvc;
using QLKS.BUS;
using QLKS.Web.HaTang;

namespace QLKS.Web.ViewComponents;

/// <summary>Menu chính: chỉ hiện chức năng thuộc quyền (Bảng 3.58 - mnuChinh), tô mục đang mở.</summary>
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

        // Trang con (cập nhật phiếu, tính tiền...) không có mục riêng thì chỉ tô nhóm cùng controller.
        var trang = ViewContext.ActionDescriptor.RouteValues;
        var coTrenMenu = DanhMucManHinh.TatCa.Where(m => m.DuongDan != null).ToList();
        var dangMo = coTrenMenu.FirstOrDefault(m => TachDuongDan(m.DuongDan!) == (trang["controller"], trang["action"]));
        ViewBag.MucDangMo = dangMo;
        ViewBag.NhomDangMo = dangMo?.Nhom
            ?? coTrenMenu.FirstOrDefault(m => m.DuongDan != "/" && TachDuongDan(m.DuongDan!).Controller == trang["controller"])?.Nhom;
        return View(nhom);
    }

    /// <summary>Tách theo route mặc định {controller=Home}/{action=Index}.</summary>
    private static (string? Controller, string? Action) TachDuongDan(string duongDan)
    {
        var phan = duongDan.Split('/', StringSplitOptions.RemoveEmptyEntries);
        return (phan.ElementAtOrDefault(0) ?? "Home", phan.ElementAtOrDefault(1) ?? "Index");
    }
}
