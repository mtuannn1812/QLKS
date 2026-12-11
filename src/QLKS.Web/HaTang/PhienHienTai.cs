using System.Security.Claims;
using QLKS.BUS.TienIch;

namespace QLKS.Web.HaTang;

/// <summary>Đổi cookie đăng nhập thành PhienLamViec để truyền xuống BUS, và ngược lại.</summary>
public static class PhienHienTai
{
    public const string ClaimVaiTro = "MaVaiTro";

    public static PhienLamViec LayPhien(this ClaimsPrincipal user)
    {
        if (user.Identity?.IsAuthenticated != true) return PhienLamViec.ChuaDangNhap;
        int ma = int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        int vaiTro = int.Parse(user.FindFirstValue(ClaimVaiTro) ?? "0");
        return new PhienLamViec(ma, user.Identity.Name ?? "", vaiTro);
    }

    public static ClaimsPrincipal TaoNguoiDung(PhienLamViec phien, string scheme)
        => new(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, phien.MaTaiKhoan.ToString()),
            new Claim(ClaimTypes.Name, phien.HoTen),
            new Claim(ClaimVaiTro, phien.MaVaiTro.ToString()),
        }, scheme));
}
