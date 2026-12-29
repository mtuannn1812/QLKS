using System.Data.Common;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using QLKS.BUS;
using QLKS.DTO;
using QLKS.Web.HaTang;
using QLKS.Web.Models;

namespace QLKS.Web.Controllers;

/// <summary>MH08 - Lập hóa đơn thanh toán, MH16 - Danh sách hóa đơn, MH17 - Hóa đơn (UC04, BM4). Phụ trách: Trần Đăng Quân.</summary>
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
            return RedirectToAction(nameof(Xem), new { id = kq.DuLieu });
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

    [HttpGet, CanQuyen("UC04")]
    public IActionResult Xem(int id, [FromServices] IConfiguration cauHinh)
    {
        string loi;
        try
        {
            if (TaoBus().LayHoaDon(id) is { } hd)
                return View(new XemHoaDonView
                {
                    HoaDon = hd,
                    KhachSan = cauHinh.GetSection("KhachSan").Get<ThongTinKhachSan>() ?? new(),
                });
            loi = "Không tìm thấy hóa đơn này.";
        }
        catch (DbException)
        {
            loi = "Không tải được hóa đơn. Vui lòng thử lại.";
        }

        TempData["ThongBao"] = loi;
        TempData["LoaiThongBao"] = "loi";
        return RedirectToAction(nameof(DanhSach));
    }

    [HttpGet, CanQuyen("UC04")]
    public IActionResult DanhSach(string? soHoaDon, string? khachHang, string? tuNgay, string? denNgay, int trang = 1)
    {
        ModelState.Remove(nameof(trang));   // số trang gõ sai trên thanh địa chỉ thì về trang đầu, không cần báo lỗi
        var tieuChi = new TieuChiHoaDonDTO
        {
            MaHoaDon = DocSoHoaDon(soHoaDon),
            KhachHang = khachHang,
            TuNgay = DocNgay(tuNgay, nameof(tuNgay), "Từ ngày"),
            DenNgay = DocNgay(denNgay, nameof(denNgay), "Đến ngày"),
        };
        if (tieuChi.TuNgay > tieuChi.DenNgay)
            ModelState.AddModelError(nameof(denNgay), "Đến ngày phải sau hoặc bằng từ ngày.");

        var ketQua = new TrangHoaDonDTO();
        if (ModelState.IsValid)
        {
            try
            {
                ketQua = TaoBus().TraCuu(tieuChi, trang);
            }
            catch (DbException)
            {
                ModelState.AddModelError("", "Không tải được danh sách hóa đơn. Vui lòng thử lại.");
            }
        }

        return View(new DanhSachHoaDonView
        {
            SoHoaDon = soHoaDon?.Trim() ?? "",
            KhachHang = khachHang?.Trim() ?? "",
            TuNgay = NgayNhapView.DinhDang(tieuChi.TuNgay, tuNgay),
            DenNgay = NgayNhapView.DinhDang(tieuChi.DenNgay, denNgay),
            KetQua = ketQua,
        });
    }

    /// <summary>Nhận "HD000001", "hd1" hoặc "1".</summary>
    private int? DocSoHoaDon(string? giaTri)
    {
        if (string.IsNullOrWhiteSpace(giaTri)) return null;
        var so = giaTri.Trim();
        if (so.StartsWith("HD", StringComparison.OrdinalIgnoreCase)) so = so[2..];
        if (int.TryParse(so, NumberStyles.None, CultureInfo.InvariantCulture, out var ma) && ma > 0) return ma;

        ModelState.AddModelError("soHoaDon", "Nhập số hóa đơn bằng chữ số, có thể thêm HD ở đầu, ví dụ HD000001.");
        return null;
    }

    private DateTime? DocNgay(string? giaTri, string truong, string nhan)
    {
        if (string.IsNullOrWhiteSpace(giaTri)) return null;
        // Kiểu datetime của SQL Server bắt đầu từ năm 1753; hết năm 9999 thì không cộng thêm được ngày nào.
        if (DateTime.TryParseExact(giaTri.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var ngay)
            && ngay.Year is >= 1753 and < 9999)
            return ngay;

        ModelState.AddModelError(truong, $"{nhan} phải là ngày hợp lệ theo định dạng dd/MM/yyyy.");
        return null;
    }
}
