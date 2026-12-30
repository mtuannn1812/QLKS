using System.Globalization;
using System.Data.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using QLKS.BUS;
using QLKS.DTO;
using QLKS.Web.HaTang;
using QLKS.Web.Models;

namespace QLKS.Web.Controllers;

/// <summary>MH05–MH07. Controller chuyển dữ liệu giữa giao diện và tầng nghiệp vụ.</summary>
public class PhieuThueController : Controller
{
    private PhieuThueBUS TaoBUS() => new(User.LayPhien());

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        // Các lỗi định dạng do MVC tạo trước khi vào action dùng cùng ngôn ngữ với form.
        foreach (var (truong, trangThai) in ModelState)
        {
            if (trangThai is null || trangThai.Errors.Count == 0) continue;
            var ten = truong.Split('.').Last().ToLowerInvariant();
            var thongBao = ten switch
            {
                "maphong" => "Vui lòng chọn phòng hợp lệ.",
                "maloaikhach" => "Vui lòng chọn loại khách hợp lệ.",
                "tenkhach" => "Vui lòng nhập họ và tên khách.",
                "cmnd" => "Vui lòng nhập số CMND hoặc hộ chiếu.",
                "diachi" => "Vui lòng nhập địa chỉ.",
                "trangthai" => "Vui lòng chọn trạng thái phiếu hợp lệ.",
                "xacnhan" => "Vui lòng kiểm tra lựa chọn xác nhận.",
                _ => "Dữ liệu nhập chưa hợp lệ. Vui lòng kiểm tra lại."
            };
            trangThai.Errors.Clear();
            trangThai.Errors.Add(thongBao);
        }

        base.OnActionExecuting(context);
    }

    [HttpGet, CanQuyen("UC02")]
    public IActionResult Lap(int? maPhong)
    {
        var p = new PhieuThueDTO { NgayBatDauThue = DateTime.Today, DanhSachKhach = new() { new() } };
        var model = DuLieuForm(TaoBUS(), p);
        if (maPhong.HasValue)
        {
            if (model.PhongTrong.Any(phong => phong.MaPhong == maPhong))
                p.MaPhong = maPhong.Value;
            else
                ModelState.AddModelError("Phieu.MaPhong", "Phòng đã chọn không còn khả dụng. Vui lòng chọn phòng trống khác.");
        }
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken, CanQuyen("UC02")]
    public IActionResult Lap([Bind("MaPhong", "DanhSachKhach", Prefix = "Phieu")] PhieuThueDTO phieu,
        [FromForm(Name = "Phieu.NgayBatDauThue")] string? ngayBatDau)
    {
        var bus = TaoBUS();
        phieu.NgayBatDauThue = DocNgay(ngayBatDau, "Phieu.NgayBatDauThue", "Ngày bắt đầu", batBuoc: true)
            ?? default;
        if (ModelState.IsValid)
        {
            var kq = bus.LapPhieuThue(phieu);
            if (kq.ThanhCong)
            {
                ThongBao(kq);
                return RedirectToAction(nameof(DanhSach), new { id = kq.DuLieu });
            }
            ThemLoi(kq, "Phieu");
        }
        return View(DuLieuForm(bus, phieu, ngayNhap: ngayBatDau ?? ""));
    }

    [HttpGet, CanQuyen("UC10.1")]
    public IActionResult DanhSach([Bind("SoPhieu", "MaPhong", "TenKhach", "TrangThai")] TieuChiPhieuDTO tieuChi,
        [FromQuery(Name = "TuNgay")] string? tuNgay, [FromQuery(Name = "DenNgay")] string? denNgay,
        int? id, int trang = 1, bool tim = false)
    {
        var bus = TaoBUS();
        if (!string.IsNullOrWhiteSpace(tieuChi.SoPhieu))
        {
            var so = tieuChi.SoPhieu.Trim();
            if (so.StartsWith("PT", StringComparison.OrdinalIgnoreCase)) so = so[2..];
            if (!int.TryParse(so, NumberStyles.None, CultureInfo.InvariantCulture, out var maPhieu) || maPhieu <= 0)
                ModelState.AddModelError(nameof(tieuChi.SoPhieu), "Nhập số phiếu bằng chữ số, có thể thêm PT ở đầu, ví dụ PT000001.");
        }

        if (tieuChi.TrangThai is not (null or 1 or 2 or 3))
            ModelState.AddModelError(nameof(tieuChi.TrangThai), "Vui lòng chọn trạng thái phiếu hợp lệ.");

        tieuChi.TuNgay = DocNgay(tuNgay, nameof(tieuChi.TuNgay), "Từ ngày");
        tieuChi.DenNgay = DocNgay(denNgay, nameof(tieuChi.DenNgay), "Đến ngày");
        if (tieuChi.TuNgay?.Date > tieuChi.DenNgay?.Date)
            ModelState.AddModelError(nameof(tieuChi.DenNgay), "Đến ngày phải sau hoặc bằng từ ngày.");

        var quyen = new PhanQuyenBUS(User.LayPhien());
        try
        {
            var chiTiet = id.HasValue ? bus.LayChiTiet(id.Value) : null;
            if (id.HasValue && chiTiet is null)
                ModelState.AddModelError("", "Không tìm thấy phiếu thuê.");
            return View(new DanhSachPhieuView
            {
                TieuChi = tieuChi,
                TuNgayNhap = NgayNhapView.DinhDang(tieuChi.TuNgay, tuNgay),
                DenNgayNhap = NgayNhapView.DinhDang(tieuChi.DenNgay, denNgay),
                Phong = bus.LayPhongTraCuu(),
                KetQua = ModelState.IsValid ? bus.TraCuu(tieuChi, trang) : TrangPhieu.Rong,
                ChiTiet = chiTiet,
                HoaDon = chiTiet?.TrangThai == 2 ? new HoaDonBUS(User.LayPhien()).LayHoaDonCuaPhieu(chiTiet.MaPhieuThue) : null,
                LichSu = chiTiet is null ? new() : bus.LayLichSuPhieu(chiTiet.MaPhieuThue),
                DaTraCuu = tim,
                DuocSua = quyen.KiemTraQuyen("UC10.2"),
                DuocHuy = quyen.KiemTraQuyen("UC10.3"),
                DuocKhoiPhuc = quyen.KiemTraQuyen("UC10.4"),
                DuocThanhToan = quyen.KiemTraQuyen("UC04")
            });
        }
        catch (DbException)
        {
            ModelState.AddModelError("", "Không tải được danh sách phiếu. Hãy thử lại.");
            return View(new DanhSachPhieuView
            {
                TieuChi = tieuChi,
                TuNgayNhap = NgayNhapView.DinhDang(tieuChi.TuNgay, tuNgay),
                DenNgayNhap = NgayNhapView.DinhDang(tieuChi.DenNgay, denNgay)
            });
        }
    }

    [HttpGet, CanQuyen("UC10.2")]
    public IActionResult CapNhat(int id)
    {
        var bus = TaoBUS();
        var phieu = bus.LayPhieuCapNhat(id);
        if (phieu is null || phieu.TrangThai != 1) return PhieuKhongConPhuHop(id);
        return View(nameof(Lap), DuLieuForm(bus, phieu, phieu, MaHoa(phieu.PhienBan)));
    }

    [HttpPost, ValidateAntiForgeryToken, CanQuyen("UC10.2")]
    public IActionResult CapNhat(int id,
        [Bind("DanhSachKhach", Prefix = "Phieu")] PhieuThueDTO phieu, string? phienBan)
    {
        var bus = TaoBUS();
        var goc = bus.LayPhieuCapNhat(id);
        if (goc is null || goc.TrangThai != 1) return PhieuKhongConPhuHop(id);

        phieu.MaPhieuThue = id;
        phieu.MaPhong = goc.MaPhong;
        phieu.TenPhong = goc.TenPhong;
        phieu.NgayBatDauThue = goc.NgayBatDauThue;
        phieu.PhienBan = GiaiMa(phienBan);
        if (ModelState.IsValid)
        {
            var kq = bus.CapNhatKhach(phieu);
            if (kq.ThanhCong)
            {
                ThongBao(kq);
                return RedirectToAction(nameof(DanhSach), new { id });
            }
            ThemLoi(kq, "Phieu");
        }
        return View(nameof(Lap), DuLieuForm(bus, phieu, goc, phienBan));
    }

    [HttpGet, CanQuyen("UC10.3")]
    public IActionResult XacNhan(int id) => MoXacNhan(id, khoiPhuc: false);

    [HttpPost, ValidateAntiForgeryToken, CanQuyen("UC10.3")]
    public IActionResult XacNhan(int id, string? phienBan, string? lyDo, bool xacNhan)
        => LuuXacNhan(id, phienBan, lyDo, xacNhan, khoiPhuc: false);

    [HttpGet, CanQuyen("UC10.4")]
    public IActionResult XacNhanKhoiPhuc(int id) => MoXacNhan(id, khoiPhuc: true);

    [HttpPost, ValidateAntiForgeryToken, CanQuyen("UC10.4")]
    public IActionResult XacNhanKhoiPhuc(int id, string? phienBan, string? lyDo)
        => LuuXacNhan(id, phienBan, lyDo, xacNhan: false, khoiPhuc: true);

    private IActionResult MoXacNhan(int id, bool khoiPhuc)
    {
        var p = TaoBUS().LayPhieuXacNhan(id, khoiPhuc);
        if (p is null || p.TrangThai != (khoiPhuc ? 3 : 1)) return PhieuKhongConPhuHop(id);
        return View(nameof(XacNhan), new XacNhanPhieuView
        {
            Phieu = p, PhienBan = MaHoa(p.PhienBan), KhoiPhuc = khoiPhuc
        });
    }

    private IActionResult LuuXacNhan(int id, string? phienBan, string? lyDo, bool xacNhan, bool khoiPhuc)
    {
        var bus = TaoBUS();
        var pb = GiaiMa(phienBan) ?? Array.Empty<byte>();
        var kq = !ModelState.IsValid ? KetQua.Loi("Dữ liệu xác nhận chưa hợp lệ.") : khoiPhuc
            ? bus.KhoiPhucPhieu(id, lyDo ?? "", pb)
            : bus.HuyPhieu(id, lyDo ?? "", pb, xacNhan);
        if (kq.ThanhCong)
        {
            ThongBao(kq);
            return RedirectToAction(nameof(DanhSach), new { id });
        }

        var p = bus.LayPhieuXacNhan(id, khoiPhuc);
        if (p is null || p.TrangThai != (khoiPhuc ? 3 : 1)) return PhieuKhongConPhuHop(id);
        if (ModelState.IsValid) ThemLoi(kq);
        return View(nameof(XacNhan), new XacNhanPhieuView
        {
            Phieu = p, PhienBan = phienBan ?? "", LyDo = lyDo, XacNhan = xacNhan, KhoiPhuc = khoiPhuc
        });
    }

    private IActionResult PhieuKhongConPhuHop(int id)
    {
        ThongBao(KetQua.Loi("Không tìm thấy phiếu hoặc trạng thái phiếu không còn phù hợp."));
        return RedirectToAction(nameof(DanhSach), new { id });
    }

    private static PhieuThueForm DuLieuForm(PhieuThueBUS bus, PhieuThueDTO phieu, PhieuThueDTO? goc = null,
        string? phienBan = null, string? ngayNhap = null)
    {
        var capNhat = goc is not null;
        var gioiHan = bus.LayGioiHanKhach(capNhat);
        if (goc is not null && gioiHan.HasValue) gioiHan = Math.Max(gioiHan.Value, goc.DanhSachKhach.Count);
        return new PhieuThueForm
        {
            Phieu = phieu,
            PhongTrong = capNhat ? new() : bus.LayPhongTrong(),
            LoaiKhach = bus.LayLoaiKhachDangApDung(capNhat),
            KhachGoc = goc?.DanhSachKhach.ToDictionary(k => k.STT) ?? new(),
            GioiHan = gioiHan,
            NgayBatDauNhap = NgayNhapView.DinhDang(phieu.NgayBatDauThue == default ? null : phieu.NgayBatDauThue, ngayNhap),
            PhienBan = phienBan ?? ""
        };
    }

    private DateTime? DocNgay(string? giaTri, string truong, string nhan, bool batBuoc = false)
    {
        if (string.IsNullOrWhiteSpace(giaTri))
        {
            if (batBuoc) ModelState.AddModelError(truong, $"{nhan} là trường bắt buộc.");
            return null;
        }

        // Giữ tương thích với liên kết tra cứu đã tạo ở định dạng ISO.
        // Kiểu datetime của SQL Server bắt đầu từ năm 1753, nên năm gõ nhầm như 0226 phải báo lỗi ngay tại đây.
        if (DateTime.TryParseExact(giaTri.Trim(), new[] { "dd/MM/yyyy", "yyyy-MM-dd" },
            CultureInfo.InvariantCulture, DateTimeStyles.None, out var ngay) && ngay.Year >= 1753)
            return ngay;

        ModelState.AddModelError(truong, $"{nhan} phải là ngày hợp lệ theo định dạng dd/MM/yyyy.");
        return null;
    }

    private void ThemLoi(KetQua kq, string? tienTo = null)
    {
        var truong = kq.TruongLoi ?? "";
        ModelState.AddModelError(truong.Length > 0 && tienTo is not null ? $"{tienTo}.{truong}" : truong, kq.ThongBao);
    }

    private void ThongBao(KetQua kq)
    {
        TempData["ThongBao"] = kq.ThongBao;
        TempData["LoaiThongBao"] = kq.ThanhCong ? "thanhcong" : "loi";
    }

    private static string MaHoa(byte[]? pb) => pb is null ? "" : Convert.ToBase64String(pb);

    private static byte[]? GiaiMa(string? phienBan)
    {
        if (phienBan is not { Length: 12 }) return null;
        var bytes = new byte[8];
        return Convert.TryFromBase64String(phienBan, bytes, out var n) && n == bytes.Length ? bytes : null;
    }
}
