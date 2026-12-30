using System.Data.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLKS.BUS;
using QLKS.BUS.TienIch;
using QLKS.DTO;
using QLKS.Web.HaTang;
using QLKS.Web.Models;

namespace QLKS.Web.Controllers;

/// <summary>MH02 - Màn hình chính: sơ đồ phòng, lập phiếu và thanh toán ngay trên từng ô phòng.</summary>
[Authorize]
public class HomeController : Controller
{
    public IActionResult Index()
    {
        try
        {
            return View(LaySoDoPhong(User.LayPhien()));
        }
        catch (UnauthorizedAccessException)
        {
            return View();   // không có quyền tra cứu phòng: chỉ còn lời chào và menu
        }
        catch (DbException)
        {
            ViewBag.Loi = "Không tải được sơ đồ phòng. Vui lòng thử lại.";
            return View();
        }
    }

    public IActionResult KhongCoQuyen() => View();

    [AllowAnonymous]
    public IActionResult Loi() => View();

    /// <summary>Mỗi hàm BUS dưới đây đọc cả danh sách trong một lần, không truy vấn riêng từng phòng.</summary>
    private static SoDoPhongView LaySoDoPhong(PhienLamViec phien)
    {
        var quyen = new PhanQuyenBUS(phien).LayDanhSachChucNang();
        bool duocThanhToan = quyen.Contains("UC04"), duocXemPhieu = quyen.Contains("UC10.1");
        var phieuBus = new PhieuThueBUS(phien);
        var hoaDonBus = new HoaDonBUS(phien);

        var dsPhong = new PhongBUS(phien).TraCuu(null, null, null);
        var dsLoai = new QuyDinhBUS(phien).LayTatCaLoaiPhong();
        // Nút "Lập phiếu" chỉ bật cho đúng các phòng mà MH05 cho chọn (đang Trống, loại phòng còn áp dụng).
        var phongLapDuoc = phieuBus.LayPhongTrong().Select(p => p.MaPhong).ToHashSet();

        // Không có quyền thanh toán thì vẫn cần số phiếu cho nút "Xem phiếu", nhưng không có tên khách và tiền.
        var dsPhieu = duocThanhToan ? hoaDonBus.LayPhieuDangThue()
            : duocXemPhieu ? phieuBus.TraCuu(new TieuChiPhieuDTO { TrangThai = 1 })
            : new List<PhieuThueDTO>();
        var phieuTheoPhong = dsPhieu.ToDictionary(p => p.MaPhong);
        var tamTinh = hoaDonBus.TinhTamTinh(dsPhieu.Select(p => p.MaPhieuThue).ToList()).ChiTiet
            .Where(ct => ct.SoNgayThue > 0).ToDictionary(ct => ct.MaPhieuThue);

        OPhong TaoO(PhongDTO phong)
        {
            var phieu = phong.TinhTrang == 1 ? phieuTheoPhong.GetValueOrDefault(phong.MaPhong) : null;
            return new OPhong(phong, phongLapDuoc.Contains(phong.MaPhong), phieu,
                phieu is null ? null : tamTinh.GetValueOrDefault(phieu.MaPhieuThue));
        }

        var phongTheoLoai = dsPhong.ToLookup(p => p.MaLoaiPhong);
        return new SoDoPhongView
        {
            CacLoai = dsLoai.Where(l => phongTheoLoai.Contains(l.MaLoaiPhong))
                .Select(l => new LoaiPhongTrenSoDo(l, phongTheoLoai[l.MaLoaiPhong].Select(TaoO).ToList())).ToList(),
            DuocThemPhong = quyen.Contains("UC01"),
            DuocLapPhieu = quyen.Contains("UC02"),
            DuocThanhToan = duocThanhToan,
            DuocXemPhieu = duocXemPhieu
        };
    }
}
