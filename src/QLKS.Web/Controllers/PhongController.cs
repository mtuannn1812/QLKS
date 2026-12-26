using System.Data.Common;
using Microsoft.AspNetCore.Mvc;
using QLKS.BUS;
using QLKS.DTO;
using QLKS.Web.HaTang;

namespace QLKS.Web.Controllers;

/// <summary>MH03 (Danh mục phòng - UC01) và MH04 (Tra cứu phòng - UC03). Phụ trách: Đặng Quang Vinh.</summary>
public class PhongController : Controller
{
    /// <summary>MH03 - Hiển thị form thêm phòng và danh mục phòng hiện có (BM1).</summary>
    [HttpGet, CanQuyen("UC01")]
    public IActionResult DanhMuc()
    {
        var bus = new PhongBUS(User.LayPhien());
        ViewBag.PhongMoi = new PhongDTO();
        try
        {
            ViewBag.LoaiPhong = bus.LayDanhSachLoaiPhongApDung();
            return View(bus.LayDanhMucPhong());
        }
        catch (UnauthorizedAccessException)
        {
            return RedirectToAction("KhongCoQuyen", "Home");
        }
        catch (DbException)
        {
            ViewBag.Loi = "Không kết nối được cơ sở dữ liệu. Vui lòng thử lại.";
            ViewBag.LoaiPhong = new List<LoaiPhongDTO>();
            return View(new List<PhongDTO>());
        }
    }

    /// <summary>MH03 - Thêm phòng mới theo QĐ1 (UC01).</summary>
    [HttpPost, ValidateAntiForgeryToken, CanQuyen("UC01")]
    public IActionResult DanhMuc(PhongDTO p)
    {
        var bus = new PhongBUS(User.LayPhien());
        var kq = bus.ThemPhong(p);
        if (kq.ThanhCong)
        {
            TempData["ThongBao"] = kq.ThongBao;
            TempData["LoaiThongBao"] = "thanhcong";
            return RedirectToAction(nameof(DanhMuc));
        }

        ViewBag.Loi = kq.ThongBao;
        ViewBag.TruongLoi = kq.TruongLoi;
        ViewBag.PhongMoi = p ?? new PhongDTO();
        try
        {
            ViewBag.LoaiPhong = bus.LayDanhSachLoaiPhongApDung();
            return View(bus.LayDanhMucPhong());
        }
        catch (UnauthorizedAccessException)
        {
            return RedirectToAction("KhongCoQuyen", "Home");
        }
        catch (DbException)
        {
            ViewBag.LoaiPhong = new List<LoaiPhongDTO>();
            return View(new List<PhongDTO>());
        }
    }

    /// <summary>MH04 - Tra cứu phòng theo AND các tiêu chí (UC03, RB48, KTBS06).</summary>
    [HttpGet, CanQuyen("UC03")]
    public IActionResult TraCuu(string? tenPhong, int? maLoaiPhong, byte? tinhTrang)
    {
        var phien = User.LayPhien();
        var bus = new PhongBUS(phien);
        var quyDinhBus = new QuyDinhBUS(phien);

        ViewBag.TenPhong = tenPhong;
        ViewBag.MaLoaiPhong = maLoaiPhong;
        ViewBag.TinhTrang = tinhTrang;
        ViewBag.DaLoc = !string.IsNullOrWhiteSpace(tenPhong) || maLoaiPhong.HasValue || tinhTrang.HasValue;

        try
        {
            ViewBag.LoaiPhong = quyDinhBus.LayTatCaLoaiPhong();
            var ketQua = bus.TraCuu(tenPhong, maLoaiPhong, tinhTrang);
            // Nút "Lập phiếu" chỉ bật cho đúng các phòng mà MH05 cho chọn (đang Trống, loại phòng còn áp dụng).
            if (new PhanQuyenBUS(phien).KiemTraQuyen("UC02"))
                ViewBag.PhongLapDuoc = new PhieuThueBUS(phien).LayPhongTrong().Select(p => p.MaPhong).ToHashSet();
            ViewBag.CoLoi = false;
            return View(ketQua);
        }
        catch (UnauthorizedAccessException)
        {
            return RedirectToAction("KhongCoQuyen", "Home");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            ViewBag.CoLoi = true;
            ViewBag.Loi = LayThongBaoSach(ex.Message);
            try { ViewBag.LoaiPhong = quyDinhBus.LayTatCaLoaiPhong(); }
            catch (DbException) { ViewBag.LoaiPhong = new List<LoaiPhongDTO>(); }
            return View(new List<PhongDTO>());
        }
        catch (DbException)
        {
            ViewBag.CoLoi = true;
            ViewBag.Loi = "Không kết nối được cơ sở dữ liệu. Không thể tra cứu phòng lúc này.";
            ViewBag.LoaiPhong = new List<LoaiPhongDTO>();
            return View(new List<PhongDTO>());
        }
    }

    private static string LayThongBaoSach(string thongBao)
    {
        int viTri = thongBao.IndexOf(" (Parameter '", StringComparison.Ordinal);
        return viTri > 0 ? thongBao[..viTri] : thongBao;
    }
}
