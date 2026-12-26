using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using QLKS.BUS;
using QLKS.DTO;
using QLKS.Web.HaTang;

namespace QLKS.Web.Controllers;

public class QuyDinhController : Controller
{
    [HttpGet, CanQuyen("UC06.1")]
    public IActionResult LoaiPhong()
    {
        var bus = new QuyDinhBUS(User.LayPhien());
        return View(bus.LayTatCaLoaiPhong());
    }

    [HttpPost, ValidateAntiForgeryToken, CanQuyen("UC06.1")]
    public IActionResult LoaiPhong(List<LoaiPhongDTO> ds)
    {
        var bus = new QuyDinhBUS(User.LayPhien());
        var kq = bus.LuuLoaiPhong(ds);
        TempData["ThongBao"] = kq.ThongBao;
        TempData["LoaiThongBao"] = kq.ThanhCong ? "thanhcong" : "loi";
        if (kq.ThanhCong) return RedirectToAction(nameof(LoaiPhong));
        return View(ds ?? new List<LoaiPhongDTO>());
    }

    [HttpGet, CanQuyen("UC06.2")]
    public IActionResult Khach()
    {
        var bus = new QuyDinhBUS(User.LayPhien());
        ViewBag.SoKhachToiDa = bus.LaySoKhachToiDa();
        return View(bus.LayTatCaLoaiKhach());
    }

    [HttpPost, ValidateAntiForgeryToken, CanQuyen("UC06.2")]
    public IActionResult Khach(List<LoaiKhachDTO> ds, int soKhachToiDa)
    {
        var bus = new QuyDinhBUS(User.LayPhien());
        var kq = bus.LuuQuyDinhKhach(ds, soKhachToiDa);
        TempData["ThongBao"] = kq.ThongBao;
        TempData["LoaiThongBao"] = kq.ThanhCong ? "thanhcong" : "loi";
        if (kq.ThanhCong) return RedirectToAction(nameof(Khach));
        ViewBag.SoKhachToiDa = soKhachToiDa;
        ViewBag.TruongLoi = kq.TruongLoi;
        return View(ds ?? new List<LoaiKhachDTO>());
    }

    [HttpGet, CanQuyen("UC06.3")]
    public IActionResult PhuThu()
    {
        var bus = new QuyDinhBUS(User.LayPhien());
        decimal tyLeHienHanh = bus.LayThamSo("TyLePhuThu") * 100m;
        ViewBag.TyLeHienHanh = tyLeHienHanh;
        ViewBag.TyLePhanTram = tyLeHienHanh;
        ViewBag.SoKhachBatDauPhuThu = (int)bus.LayThamSo("SoKhachBatDauPhuThu");
        ViewBag.HeSoKhachNuocNgoai = bus.LayThamSo("HeSoKhachNuocNgoai");
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken, CanQuyen("UC06.3")]
    public IActionResult PhuThu(string? tyLePhanTram)
    {
        var bus = new QuyDinhBUS(User.LayPhien());
        // Ô type="number" luôn gửi dấu chấm thập phân (25.5). Nếu để MVC tự đọc theo vi-VN, dấu chấm
        // bị hiểu là phân cách hàng nghìn và 25.5 thành 255, nên phải đọc theo InvariantCulture.
        bool laSo = decimal.TryParse(tyLePhanTram, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture, out decimal phanTram);
        var kq = laSo
            ? bus.LuuTyLePhuThu(Math.Round(phanTram / 100m, 4, MidpointRounding.AwayFromZero))
            : KetQua.Loi("Nhập tỉ lệ phụ thu bằng số, tối đa hai chữ số thập phân.", "TyLePhuThu");
        TempData["ThongBao"] = kq.ThongBao;
        TempData["LoaiThongBao"] = kq.ThanhCong ? "thanhcong" : "loi";
        if (kq.ThanhCong) return RedirectToAction(nameof(PhuThu));
        decimal tyLeHienHanh = bus.LayThamSo("TyLePhuThu") * 100m;   // lưu lỗi thì tỉ lệ đang áp dụng không đổi
        ViewBag.TyLeHienHanh = tyLeHienHanh;
        ViewBag.TyLePhanTram = laSo ? phanTram : tyLeHienHanh;
        ViewBag.SoKhachBatDauPhuThu = (int)bus.LayThamSo("SoKhachBatDauPhuThu");
        ViewBag.HeSoKhachNuocNgoai = bus.LayThamSo("HeSoKhachNuocNgoai");
        ViewBag.TruongLoi = kq.TruongLoi;
        return View();
    }
}
