using System.Data.Common;
using Microsoft.AspNetCore.Mvc;
using QLKS.BUS;
using QLKS.BUS.TienIch;

namespace QLKS.Web.Controllers;

/// <summary>
/// Công cụ cài đặt (mục 3.2.5 c): tạo tài khoản Quản lý đầu tiên. Chỉ mở được khi CSDL chưa có tài khoản nào.
/// </summary>
public class CaiDatController : Controller
{
    private static TaiKhoanBUS Bus => new(PhienLamViec.ChuaDangNhap);

    [HttpGet]
    public IActionResult Index()
    {
        try
        {
            return Bus.CanCaiDat() ? View() : RedirectToAction("Index", "DangNhap");
        }
        catch (Exception ex) when (ex is DbException or InvalidOperationException)
        {
            return RedirectToAction("Index", "DangNhap");   // trang đăng nhập hiện lỗi kết nối
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Index(string? tenDangNhap, string? hoTen, string? matKhau, string? xacNhanMatKhau)
    {
        if (matKhau != xacNhanMatKhau)
        {
            ViewBag.Loi = "Mật khẩu xác nhận không khớp.";
            ViewBag.TruongLoi = "XacNhanMatKhau";
        }
        else
        {
            var kq = Bus.TaoQuanLyDauTien(tenDangNhap, hoTen, matKhau);
            if (kq.ThanhCong)
            {
                TempData["ThongBao"] = kq.ThongBao;
                TempData["LoaiThongBao"] = "thanhcong";
                return RedirectToAction("Index", "DangNhap");
            }
            ViewBag.Loi = kq.ThongBao;
            ViewBag.TruongLoi = kq.TruongLoi;
        }
        ViewBag.TenDangNhap = tenDangNhap;
        ViewBag.HoTen = hoTen;
        return View();
    }
}
