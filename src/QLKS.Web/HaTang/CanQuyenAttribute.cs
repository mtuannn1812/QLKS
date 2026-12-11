using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using QLKS.BUS;

namespace QLKS.Web.HaTang;

/// <summary>
/// Gắn lên action: [CanQuyen("UC04")]. Chưa đăng nhập thì về MH01; tài khoản bị khóa thì đăng xuất;
/// không có quyền thì báo "Không có quyền". Đây chỉ là chặn sớm ở giao diện:
/// BUS VẪN PHẢI gọi PhanQuyenBUS.KiemTraQuyen() trước khi ghi dữ liệu (RB41).
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public sealed class CanQuyenAttribute : Attribute, IAsyncAuthorizationFilter
{
    public string MaChucNang { get; }
    public CanQuyenAttribute(string maChucNang) => MaChucNang = maChucNang;

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var phien = context.HttpContext.User.LayPhien();
        if (!phien.DaDangNhap())
        {
            context.Result = new RedirectToActionResult("Index", "DangNhap", new { returnUrl = context.HttpContext.Request.Path });
            return;
        }
        var quyen = new PhanQuyenBUS(phien);
        if (quyen.KiemTraQuyen(MaChucNang)) return;

        if (quyen.LayDanhSachChucNang().Count == 0)   // tài khoản đã bị khóa
        {
            await context.HttpContext.SignOutAsync();
            context.Result = new RedirectToActionResult("Index", "DangNhap", new { biKhoa = true });
            return;
        }
        context.Result = new RedirectToActionResult("KhongCoQuyen", "Home", null);
    }
}
