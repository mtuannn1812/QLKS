using System.Data.Common;
using QLKS.BUS.TienIch;
using QLKS.DAL;
using QLKS.DTO;

namespace QLKS.BUS;

/// <summary>Lập hóa đơn UC04 (Bảng 3.48, mã giả Bảng 3.50). Phụ trách: Trần Đăng Quân. Tính tiền dùng TinhTienBUS (đã có).</summary>
public class HoaDonBUS
{
    private const int SoHoaDonMoiTrang = 20;

    private readonly PhienLamViec _phien;
    private readonly PhanQuyenBUS _quyen;
    private readonly TinhTienBUS _tinhTien;
    private readonly HoaDonDAL _hoaDonDal = new();
    private readonly PhieuThueDAL _phieuDal = new();
    private readonly PhongDAL _phongDal = new();
    private readonly LichSuDAL _lichSuDal = new();

    public HoaDonBUS(PhienLamViec phien)
    {
        _phien = phien;
        _quyen = new PhanQuyenBUS(phien);
        _tinhTien = new TinhTienBUS(new QuyDinhBUS(phien));
    }

    /// <summary>Lấy các phiếu thuê đang thuê (TrangThai = 1) chưa lập hóa đơn (MH08).</summary>
    public List<PhieuThueDTO> LayPhieuDangThue()
    {
        if (!_quyen.KiemTraQuyen("UC04")) return new List<PhieuThueDTO>();
        return _hoaDonDal.LayPhieuDangThue();
    }

    /// <summary>
    /// Đọc lại hóa đơn đã lập (MH17). Đơn giá, phụ thu, hệ số là giá trị lưu lúc thanh toán,
    /// không tính lại, nên đổi quy định không làm đổi hóa đơn cũ (XN02). Không có thì trả null.
    /// </summary>
    public HoaDonDTO? LayHoaDon(int maHoaDon)
        => _quyen.KiemTraQuyen("UC04") ? _hoaDonDal.LayTheoMa(maHoaDon) : null;

    /// <summary>Hóa đơn đã thanh toán một phiếu thuê, để MH06 mở lại. Phiếu chưa thanh toán thì trả null.</summary>
    public HoaDonDTO? LayHoaDonCuaPhieu(int maPhieuThue)
        => _quyen.KiemTraQuyen("UC04") ? _hoaDonDal.LayTheoPhieu(maPhieuThue) : null;

    /// <summary>Tìm lại hóa đơn cũ, chia trang (MH16). Số trang ngoài khoảng được đưa về trang gần nhất.</summary>
    public TrangHoaDonDTO TraCuu(TieuChiHoaDonDTO tc, int trang)
    {
        if (!_quyen.KiemTraQuyen("UC04")) return new TrangHoaDonDTO();

        int tongSo = _hoaDonDal.DemTraCuu(tc);
        int soTrang = Math.Max(1, (tongSo + SoHoaDonMoiTrang - 1) / SoHoaDonMoiTrang);
        trang = Math.Clamp(trang, 1, soTrang);
        return new TrangHoaDonDTO
        {
            DanhSach = tongSo == 0 ? new() : _hoaDonDal.TraCuu(tc, (trang - 1) * SoHoaDonMoiTrang, SoHoaDonMoiTrang),
            TongSo = tongSo,
            Trang = trang,
            SoTrang = soTrang,
        };
    }

    /// <summary>
    /// Tính tạm tính tiền phòng theo công thức (1.1), (1.2) bằng TinhTienBUS. Không ghi dữ liệu.
    /// </summary>
    public HoaDonDTO TinhTamTinh(List<int> dsMaPhieu)
    {
        if (!_quyen.KiemTraQuyen("UC04")) return new HoaDonDTO { NgayLap = DateTime.Today };

        var danhSachMa = dsMaPhieu?.Where(m => m > 0).Distinct().ToList() ?? new List<int>();
        if (danhSachMa.Count == 0) return new HoaDonDTO { NgayLap = DateTime.Today };

        var ngayLap = DateTime.Today;
        // Đọc tham số một lần cho cả danh sách: sơ đồ phòng tạm tính hàng trăm phiếu trong một lần mở trang.
        var thamSo = new QuyDinhBUS(_phien).LayTatCaThamSo().ToDictionary(t => t.TenThamSo, t => t.GiaTri);
        var tinhTien = new TinhTienBUS(ten => thamSo[ten]);
        var chiTiet = _phieuDal.LayDuLieuTinhTien(danhSachMa);
        foreach (var ct in chiTiet)
        {
            if (ct.NgayBatDauThue.Date > ngayLap)
                continue;
            ct.SoNgayThue = tinhTien.TinhSoNgayThue(ct.NgayBatDauThue, ngayLap);
            tinhTien.TinhThanhTien(ct);
        }

        return new HoaDonDTO
        {
            NgayLap = ngayLap,
            ChiTiet = chiTiet,
            TriGia = tinhTien.TinhTriGia(chiTiet),
        };
    }

    /// <summary>UC04: lập hóa đơn thanh toán trong một giao dịch, tính lại tiền và so khớp với trị giá đã xem (XN02).</summary>
    public KetQua LapHoaDon(HoaDonDTO hd)
    {
        // (1) Kiểm tra quyền
        if (!_quyen.KiemTraQuyen("UC04"))
            return KetQua.Loi("Không có quyền lập hóa đơn thanh toán.");

        // (2) Kiểm tra dữ liệu đầu vào
        if (hd is null)
            return KetQua.Loi("Dữ liệu hóa đơn không hợp lệ.");

        var khachHang = hd.KhachHangCoQuan?.Trim() ?? "";
        var diaChi = hd.DiaChi?.Trim() ?? "";
        if (string.IsNullOrEmpty(khachHang))
            return KetQua.Loi("Vui lòng nhập khách hàng hoặc cơ quan thanh toán.", "KhachHangCoQuan");
        if (khachHang.Length > 200)
            return KetQua.Loi("Tên khách hàng/cơ quan tối đa 200 ký tự.", "KhachHangCoQuan");
        if (string.IsNullOrEmpty(diaChi))
            return KetQua.Loi("Vui lòng nhập địa chỉ thanh toán.", "DiaChi");
        if (diaChi.Length > 255)
            return KetQua.Loi("Địa chỉ thanh toán tối đa 255 ký tự.", "DiaChi");

        var dsMa = hd.ChiTiet?.Select(c => c.MaPhieuThue).Where(m => m > 0).Distinct().ToList() ?? new List<int>();
        if (dsMa.Count == 0)
            return KetQua.Loi("Vui lòng chọn ít nhất một phiếu thuê và bấm Tính tiền trước khi xác nhận.", "DsMaPhieu");

        try
        {
            var ngayLap = DateTime.Today;

            // (3) Mở giao dịch
            using var tx = DataProvider.MoGiaoDich();

            // (4) Đổi trạng thái phiếu thuê 1 -> 2 có điều kiện (chống thanh toán trùng UC04-6b)
            int soPhieuCapNhat = _phieuDal.CapNhatTrangThaiNhieu(dsMa, 1, 2, tx);
            if (soPhieuCapNhat != dsMa.Count)
                return KetQua.Loi("Một hoặc nhiều phiếu thuê đã được thanh toán hoặc hủy bởi thao tác khác. Vui lòng tải lại danh sách.");

            // (5) Đọc lại dữ liệu và tính lại tiền theo quy định hiện hành trong giao dịch
            var chiTietMoi = _phieuDal.LayDuLieuTinhTien(dsMa, tx);
            if (chiTietMoi.Count != dsMa.Count)
                return KetQua.Loi("Không đọc được đầy đủ thông tin phiếu thuê để lập hóa đơn. Vui lòng thử lại.");

            foreach (var ct in chiTietMoi)
            {
                if (ct.NgayBatDauThue.Date > ngayLap)
                    return KetQua.Loi($"Ngày lập hóa đơn không được trước ngày bắt đầu thuê của phòng {ct.TenPhong} ({ct.NgayBatDauThue:dd/MM/yyyy}).");
                if (ct.SoKhach < 1)
                    return KetQua.Loi($"Phiếu thuê phòng {ct.TenPhong} chưa có khách lưu trú, không thể lập hóa đơn.");

                ct.SoNgayThue = _tinhTien.TinhSoNgayThue(ct.NgayBatDauThue, ngayLap);
                _tinhTien.TinhThanhTien(ct);
            }

            decimal triGiaMoi = _tinhTien.TinhTriGia(chiTietMoi);
            if (triGiaMoi != hd.TriGia)
                return KetQua.Loi("Đơn giá hoặc tỉ lệ phụ thu vừa thay đổi nên trị giá đã khác mức dự kiến. Vui lòng bấm Tính tiền lại trước khi xác nhận.");

            // (6) Lưu HOADON, CTHOADON, trả phòng về Trống và ghi lịch sử
            var hoaDonLuu = new HoaDonDTO
            {
                KhachHangCoQuan = khachHang,
                DiaChi = diaChi,
                NgayLap = ngayLap,
                TriGia = triGiaMoi,
                MaNguoiLap = _phien.MaTaiKhoan,
                ChiTiet = chiTietMoi,
            };

            int maHoaDon = _hoaDonDal.Them(hoaDonLuu, tx);
            var dsMaPhong = chiTietMoi.Select(c => c.MaPhong).Distinct().ToList();
            int soPhongCapNhat = _phongDal.CapNhatTinhTrang(dsMaPhong, 1, 0, tx);
            if (soPhongCapNhat != dsMaPhong.Count)
                return KetQua.Loi("Tình trạng một số phòng vừa thay đổi. Giao dịch đã được hủy, vui lòng tải lại danh sách.");

            var soHoaDon = $"HD{maHoaDon:D6}";
            foreach (var ct in chiTietMoi)
            {
                _hoaDonDal.ThemChiTiet(maHoaDon, ct, tx);
                _lichSuDal.GhiLichSuPhieu(
                    ct.MaPhieuThue,
                    "THANHTOAN",
                    null,
                    $"Thanh toán theo hóa đơn {soHoaDon}, thành tiền {ct.ThanhTien:N0} đồng",
                    _phien.MaTaiKhoan,
                    tx);
            }

            // (7) Commit và trả kết quả
            tx.Commit();
            return KetQua.Dung(maHoaDon, $"Lập hóa đơn {soHoaDon} thành công ({triGiaMoi:N0} đồng). Các phòng đã chuyển về Trống.");
        }
        catch (DbException)
        {
            return KetQua.Loi("Không lưu được hóa đơn, dữ liệu chưa thay đổi.");
        }
    }
}
