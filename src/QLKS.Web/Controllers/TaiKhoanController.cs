using System.Data.Common;
using Microsoft.AspNetCore.Mvc;
using QLKS.BUS;
using QLKS.DTO;
using QLKS.Web.HaTang;

namespace QLKS.Web.Controllers;

/// <summary>MH13 - Quản lý tài khoản & MH14 - Thông tin tài khoản (UC09.1–UC09.5, BMBS01). Phụ trách: Trần Đăng Quân.</summary>
public class TaiKhoanController : Controller
{
    private TaiKhoanBUS TaoBus() => new(User.LayPhien());

    private static byte[] GiaiMaPhienBan(string? phienBan)
    {
        if (string.IsNullOrWhiteSpace(phienBan)) return Array.Empty<byte>();
        try { return Convert.FromBase64String(phienBan); }
        catch (FormatException) { return Array.Empty<byte>(); }
    }

    /// <summary>MH13 - Danh sách và tra cứu tài khoản (UC09.1).</summary>
    [HttpGet, CanQuyen("UC09.1")]
    public IActionResult Index(string? tenDangNhap, string? hoTen, int? maVaiTro, byte? trangThai)
    {
        ViewBag.TenDangNhap = tenDangNhap ?? "";
        ViewBag.HoTen = hoTen ?? "";
        ViewBag.MaVaiTro = maVaiTro;
        ViewBag.TrangThai = trangThai;
        ViewBag.MaTaiKhoanHienTai = User.LayPhien().MaTaiKhoan;

        try
        {
            var ds = TaoBus().TraCuu(tenDangNhap, hoTen, maVaiTro, trangThai);
            return View(ds);
        }
        catch (DbException)
        {
            ViewBag.Loi = "Không tải được danh sách tài khoản. Vui lòng thử lại.";
            return View(new List<TaiKhoanDTO>());
        }
    }

    /// <summary>MH14 - Mở form tạo mới tài khoản (UC09.2).</summary>
    [HttpGet, CanQuyen("UC09.2")]
    public IActionResult ThongTin()
    {
        ViewBag.CheDoSua = false;
        return View(new TaiKhoanDTO { MaVaiTro = 2, TrangThai = 1 });
    }

    /// <summary>MH14 - Lưu tài khoản mới (UC09.2).</summary>
    [HttpPost, ValidateAntiForgeryToken, CanQuyen("UC09.2")]
    public IActionResult ThongTin(string? tenDangNhap, string? hoTen, int maVaiTro, string? matKhau, string? xacNhanMatKhau)
    {
        var dto = new TaiKhoanDTO
        {
            TenDangNhap = tenDangNhap ?? "",
            HoTen = hoTen ?? "",
            MaVaiTro = maVaiTro,
            TrangThai = 1,
        };

        if (matKhau != xacNhanMatKhau)
        {
            ViewBag.CheDoSua = false;
            ViewBag.Loi = "Mật khẩu xác nhận không khớp.";
            ViewBag.TruongLoi = "XacNhanMatKhau";
            return View(dto);
        }

        var kq = TaoBus().TaoTaiKhoan(dto, matKhau ?? "");
        if (kq.ThanhCong)
        {
            TempData["ThongBao"] = kq.ThongBao;
            TempData["LoaiThongBao"] = "thanhcong";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.CheDoSua = false;
        ViewBag.Loi = kq.ThongBao;
        ViewBag.TruongLoi = kq.TruongLoi;
        return View(dto);
    }

    /// <summary>MH14 - Mở form cập nhật tài khoản (UC09.3). Không hiển thị mật khẩu.</summary>
    [HttpGet, CanQuyen("UC09.3")]
    public IActionResult Sua(int id)
    {
        try
        {
            var tk = TaoBus().LayTheoMa(id);
            if (tk is null)
            {
                TempData["ThongBao"] = "Không tìm thấy tài khoản cần cập nhật.";
                TempData["LoaiThongBao"] = "loi";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.CheDoSua = true;
            return View("ThongTin", tk);
        }
        catch (DbException)
        {
            TempData["ThongBao"] = "Không tải được thông tin tài khoản. Vui lòng thử lại.";
            TempData["LoaiThongBao"] = "loi";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>MH14 - Lưu cập nhật tài khoản (UC09.3).</summary>
    [HttpPost, ValidateAntiForgeryToken, CanQuyen("UC09.3")]
    public IActionResult Sua(int maTaiKhoan, string? tenDangNhap, string? hoTen, int maVaiTro, byte trangThai, string? phienBan)
    {
        var dto = new TaiKhoanDTO
        {
            MaTaiKhoan = maTaiKhoan,
            TenDangNhap = tenDangNhap ?? "",
            HoTen = hoTen ?? "",
            MaVaiTro = maVaiTro,
            TrangThai = trangThai,
            PhienBan = GiaiMaPhienBan(phienBan),
        };

        var kq = TaoBus().CapNhat(dto);
        if (kq.ThanhCong)
        {
            TempData["ThongBao"] = kq.ThongBao;
            TempData["LoaiThongBao"] = "thanhcong";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.CheDoSua = true;
        ViewBag.Loi = kq.ThongBao;
        ViewBag.TruongLoi = kq.TruongLoi;
        return View("ThongTin", dto);
    }

    /// <summary>UC09.4 - Khóa tài khoản có lý do.</summary>
    [HttpPost, ValidateAntiForgeryToken, CanQuyen("UC09.4")]
    public IActionResult Khoa(int maTaiKhoan, string? lyDo, string? phienBan)
    {
        var kq = TaoBus().Khoa(maTaiKhoan, lyDo ?? "", GiaiMaPhienBan(phienBan));
        TempData["ThongBao"] = kq.ThongBao;
        TempData["LoaiThongBao"] = kq.ThanhCong ? "thanhcong" : "loi";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>UC09.5 - Mở khóa tài khoản có lý do.</summary>
    [HttpPost, ValidateAntiForgeryToken, CanQuyen("UC09.5")]
    public IActionResult MoKhoa(int maTaiKhoan, string? lyDo, string? phienBan)
    {
        var kq = TaoBus().MoKhoa(maTaiKhoan, lyDo ?? "", GiaiMaPhienBan(phienBan));
        TempData["ThongBao"] = kq.ThongBao;
        TempData["LoaiThongBao"] = kq.ThanhCong ? "thanhcong" : "loi";
        return RedirectToAction(nameof(Index));
    }
}
