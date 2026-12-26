using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using QLKS.BUS;

namespace QLKS.Web.HaTang;

/// <summary>
/// Chọn "Lưu" trong hộp hỏi khi đăng xuất (MH15): form được gửi kèm ô ẩn dangXuatSauKhiLuu.
/// Lưu thành công thì đăng xuất luôn; lưu lỗi thì giữ nguyên kết quả để người dùng ở lại sửa (Bảng 3.59, 3.85).
/// </summary>
public sealed class DangXuatSauKhiLuuFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var ketQua = await next();
        var http = context.HttpContext;
        if (!http.Request.HasFormContentType || http.Request.Form["dangXuatSauKhiLuu"] != "true") return;

        // Lưu thành công ở mọi màn hình đều chuyển trang kèm thông báo "thanhcong".
        // Dùng Peek để trang đăng nhập vẫn hiện được thông báo đó.
        bool daLuu = ketQua.Result is RedirectToActionResult
            && context.Controller is Controller c && c.TempData.Peek("LoaiThongBao") is "thanhcong";
        if (!daLuu) return;

        new TaiKhoanBUS(http.User.LayPhien()).DangXuat();
        await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        ketQua.Result = new RedirectToActionResult("Index", "DangNhap", null);
    }
}
