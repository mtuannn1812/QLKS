using System.Data.Common;
using Microsoft.AspNetCore.Mvc;
using QLKS.BUS;
using QLKS.DTO;
using QLKS.Web.HaTang;

namespace QLKS.Web.Controllers;

/// <summary>MH08 - Lập hóa đơn thanh toán (UC04, BM4). Phụ trách: Trần Đăng Quân.</summary>
public class HoaDonController : Controller
{
    private HoaDonBUS TaoBus() => new(User.LayPhien());

    private void NapDuLieuChung(
        List<int>? dsMaPhieu,
        string? khachHangCoQuan,
        string? diaChi,
        HoaDonDTO? tamTinh = null,
        string? loi = null,
        string? truongLoi = null)
    {
        ViewBag.DsMaPhieuChon = dsMaPhieu?.Where(m => m > 0).Distinct().ToList() ?? new List<int>();
        ViewBag.KhachHangCoQuan = khachHangCoQuan ?? "";
        ViewBag.DiaChi = diaChi ?? "";
        ViewBag.TamTinh = tamTinh;
        ViewBag.NgayLap = DateTime.Today;
        ViewBag.Loi = loi;
        ViewBag.TruongLoi = truongLoi;
    }

    [HttpGet, CanQuyen("UC04")]
    public IActionResult Lap(int? maPhieu)
    {
        var chonSan = maPhieu.HasValue && maPhieu.Value > 0 ? new List<int> { maPhieu.Value } : new List<int>();
        try
        {
            var dsPhieu = TaoBus().LayPhieuDangThue();
            NapDuLieuChung(chonSan, null, null);
            return View(dsPhieu);
        }
        catch (DbException)
        {
            NapDuLieuChung(chonSan, null, null, loi: "Không tải được danh sách phiếu thuê. Vui lòng thử lại.");
            return View(new List<PhieuThueDTO>());
        }
    }

    [HttpPost, ValidateAntiForgeryToken, CanQuyen("UC04")]
    public IActionResult TinhTien(List<int>? dsMaPhieu, string? khachHangCoQuan, string? diaChi)
    {
        var dsChon = dsMaPhieu?.Where(m => m > 0).Distinct().ToList() ?? new List<int>();
        var bus = TaoBus();
        try
        {
            var dsPhieu = bus.LayPhieuDangThue();
            if (dsChon.Count == 0)
            {
                NapDuLieuChung(dsChon, khachHangCoQuan, diaChi, loi: "Vui lòng chọn ít nhất một phiếu thuê cần thanh toán.", truongLoi: "DsMaPhieu");
                return View(nameof(Lap), dsPhieu);
            }

            var tamTinh = bus.TinhTamTinh(dsChon);
            if (tamTinh.ChiTiet.Count != dsChon.Count)
            {
                NapDuLieuChung(dsChon, khachHangCoQuan, diaChi, loi: "Một hoặc nhiều phiếu thuê không còn ở trạng thái Đang thuê. Vui lòng chọn lại.");
                return View(nameof(Lap), dsPhieu);
            }

            var phieuNgayAm = tamTinh.ChiTiet.FirstOrDefault(ct => ct.NgayBatDauThue.Date > DateTime.Today);
            if (phieuNgayAm is not null)
            {
                NapDuLieuChung(dsChon, khachHangCoQuan, diaChi,
                    loi: $"Ngày lập hóa đơn không được trước ngày bắt đầu thuê của phòng {phieuNgayAm.TenPhong} ({phieuNgayAm.NgayBatDauThue:dd/MM/yyyy}).");
                return View(nameof(Lap), dsPhieu);
            }

            var phieuKhongKhach = tamTinh.ChiTiet.FirstOrDefault(ct => ct.SoKhach < 1);
            if (phieuKhongKhach is not null)
            {
                NapDuLieuChung(dsChon, khachHangCoQuan, diaChi,
                    loi: $"Phiếu thuê phòng {phieuKhongKhach.TenPhong} chưa có khách lưu trú, không thể tính tiền.");
                return View(nameof(Lap), dsPhieu);
            }

            NapDuLieuChung(dsChon, khachHangCoQuan, diaChi, tamTinh: tamTinh);
            return View(nameof(Lap), dsPhieu);
        }
        catch (DbException)
        {
            NapDuLieuChung(dsChon, khachHangCoQuan, diaChi, loi: "Không kết nối được cơ sở dữ liệu khi tính tiền. Vui lòng thử lại.");
            return View(nameof(Lap), new List<PhieuThueDTO>());
        }
    }

    [HttpPost, ValidateAntiForgeryToken, CanQuyen("UC04")]
    public IActionResult XacNhan(List<int>? dsMaPhieu, string? khachHangCoQuan, string? diaChi, decimal triGiaDuKien)
    {
        var dsChon = dsMaPhieu?.Where(m => m > 0).Distinct().ToList() ?? new List<int>();
        var bus = TaoBus();
        var hd = new HoaDonDTO
        {
            KhachHangCoQuan = khachHangCoQuan ?? "",
            DiaChi = diaChi ?? "",
            TriGia = triGiaDuKien,
            ChiTiet = dsChon.Select(ma => new CTHoaDonDTO { MaPhieuThue = ma }).ToList(),
        };

        var kq = bus.LapHoaDon(hd);
        if (kq.ThanhCong)
        {
            TempData["ThongBao"] = kq.ThongBao;
            TempData["LoaiThongBao"] = "thanhcong";
            return RedirectToAction(nameof(Lap));
        }

        try
        {
            var dsPhieu = bus.LayPhieuDangThue();
            var tamTinh = (kq.TruongLoi is "KhachHangCoQuan" or "DiaChi") && dsChon.Count > 0
                ? bus.TinhTamTinh(dsChon)
                : null;
            NapDuLieuChung(dsChon, khachHangCoQuan, diaChi, tamTinh: tamTinh, loi: kq.ThongBao, truongLoi: kq.TruongLoi);
            return View(nameof(Lap), dsPhieu);
        }
        catch (DbException)
        {
            NapDuLieuChung(dsChon, khachHangCoQuan, diaChi, loi: kq.ThongBao, truongLoi: kq.TruongLoi);
            return View(nameof(Lap), new List<PhieuThueDTO>());
        }
    }
}
