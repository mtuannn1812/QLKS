using System.Data.Common;
using QLKS.BUS.TienIch;
using QLKS.DAL;
using QLKS.DTO;

namespace QLKS.BUS;

/// <summary>Danh mục phòng (UC01) và tra cứu phòng (UC03) - Bảng 3.46. Phụ trách: Đặng Quang Vinh.</summary>
public class PhongBUS
{
    private const string LoiKhongCoQuyen = "Không có quyền thực hiện chức năng.";

    private readonly PhienLamViec _phien;
    private readonly PhanQuyenBUS _quyen;
    private readonly PhongDAL _dal = new();
    private readonly LoaiPhongDAL _loaiPhong = new();

    public PhongBUS(PhienLamViec phien) { _phien = phien; _quyen = new PhanQuyenBUS(phien); }

    /// <summary>Các loại phòng đang áp dụng (ConApDung = 1).</summary>
    public List<LoaiPhongDTO> LayDanhSachLoaiPhongApDung()
    {
        if (!_quyen.KiemTraQuyen("UC01") && !_quyen.KiemTraQuyen("UC03"))
            throw new UnauthorizedAccessException(LoiKhongCoQuyen);
        return _loaiPhong.LayDangApDung();
    }

    /// <summary>Danh mục toàn bộ phòng kèm tên loại phòng và đơn giá hiện hành (BM1 - UC01).</summary>
    public List<PhongDTO> LayDanhMucPhong()
    {
        if (!_quyen.KiemTraQuyen("UC01"))
            throw new UnauthorizedAccessException(LoiKhongCoQuyen);
        return _dal.LayDanhMuc();
    }

    /// <summary>
    /// Lập danh mục phòng (UC01): kiểm tra quyền UC01; tên phòng khác rỗng, tối đa 50 ký tự, không trùng (RB09);
    /// loại phòng còn áp dụng (QĐ1); thêm phòng với TinhTrang = 0.
    /// </summary>
    public KetQua ThemPhong(PhongDTO p)
    {
        if (!_quyen.KiemTraQuyen("UC01"))
            return KetQua.Loi(LoiKhongCoQuyen);

        if (p is null)
            return KetQua.Loi("Thông tin phòng không hợp lệ.");

        string tenPhong = (p.TenPhong ?? "").Trim();
        if (string.IsNullOrEmpty(tenPhong))
            return KetQua.Loi("Tên phòng không được để trống.", nameof(p.TenPhong));
        if (tenPhong.Length > 50)
            return KetQua.Loi("Tên phòng tối đa 50 ký tự.", nameof(p.TenPhong));

        if (p.MaLoaiPhong <= 0)
            return KetQua.Loi("Vui lòng chọn loại phòng.", nameof(p.MaLoaiPhong));

        string? ghiChu = string.IsNullOrWhiteSpace(p.GhiChu) ? null : p.GhiChu.Trim();
        if (ghiChu is { Length: > 255 })
            return KetQua.Loi("Ghi chú tối đa 255 ký tự.", nameof(p.GhiChu));

        try
        {
            var dsLoaiApDung = _loaiPhong.LayDangApDung();
            if (!dsLoaiApDung.Any(lp => lp.MaLoaiPhong == p.MaLoaiPhong))
                return KetQua.Loi("Loại phòng không tồn tại hoặc đã ngừng áp dụng.", nameof(p.MaLoaiPhong));

            var dsPhong = _dal.LayDanhMuc();
            if (dsPhong.Any(x => string.Equals(x.TenPhong.Trim(), tenPhong, StringComparison.OrdinalIgnoreCase)))
                return KetQua.Loi($"Tên phòng '{tenPhong}' đã tồn tại.", nameof(p.TenPhong));

            var phongMoi = new PhongDTO
            {
                TenPhong = tenPhong,
                MaLoaiPhong = p.MaLoaiPhong,
                GhiChu = ghiChu,
                TinhTrang = 0,
            };

            int maMoi = _dal.Them(phongMoi);
            return KetQua.Dung(maMoi, $"Đã thêm phòng {tenPhong}.");
        }
        catch (DbException ex)
        {
            if (ex.Message.Contains("UQ_PHONG_TenPhong", StringComparison.OrdinalIgnoreCase))
                return KetQua.Loi($"Tên phòng '{tenPhong}' đã tồn tại.", nameof(p.TenPhong));
            if (ex.Message.Contains("FK_PHONG_LOAIPHONG", StringComparison.OrdinalIgnoreCase))
                return KetQua.Loi("Loại phòng không hợp lệ.", nameof(p.MaLoaiPhong));
            return KetQua.Loi("Không lưu được phòng, dữ liệu chưa thay đổi.");
        }
    }

    /// <summary>Tra cứu phòng (UC03): AND các tiêu chí, tên chuỗi chứa không phân biệt hoa thường; rỗng khác lỗi (KTBS06).</summary>
    public List<PhongDTO> TraCuu(string? tenPhong, int? maLoaiPhong, byte? tinhTrang)
    {
        if (!_quyen.KiemTraQuyen("UC03"))
            throw new UnauthorizedAccessException(LoiKhongCoQuyen);

        if (maLoaiPhong is <= 0)
            maLoaiPhong = null;

        if (tinhTrang is not null and not 0 and not 1)
            throw new ArgumentOutOfRangeException(nameof(tinhTrang), "Tình trạng phòng không hợp lệ.");

        string? ten = string.IsNullOrWhiteSpace(tenPhong) ? null : tenPhong.Trim();
        return _dal.TraCuu(ten, maLoaiPhong, tinhTrang);
    }
}
