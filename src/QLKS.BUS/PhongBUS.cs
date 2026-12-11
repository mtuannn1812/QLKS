using QLKS.BUS.TienIch;
using QLKS.DAL;
using QLKS.DTO;

namespace QLKS.BUS;

/// <summary>Danh mục phòng (UC01) và tra cứu phòng (UC03) - Bảng 3.46. Phụ trách: Đặng Quang Vinh.</summary>
public class PhongBUS
{
    private readonly PhienLamViec _phien;
    private readonly PhanQuyenBUS _quyen;
    private readonly PhongDAL _dal = new();

    public PhongBUS(PhienLamViec phien) { _phien = phien; _quyen = new PhanQuyenBUS(phien); }

    /// <summary>TODO [Vinh - MH03]: các loại phòng ConApDung = 1.</summary>
    public List<LoaiPhongDTO> LayDanhSachLoaiPhongApDung()
        => throw new NotImplementedException("TODO [Vinh - MH03] PhongBUS.LayDanhSachLoaiPhongApDung");

    /// <summary>TODO [Vinh - MH03]: danh mục phòng kèm tên loại và đơn giá hiện hành (BM1).</summary>
    public List<PhongDTO> LayDanhMucPhong()
        => throw new NotImplementedException("TODO [Vinh - MH03] PhongBUS.LayDanhMucPhong");

    /// <summary>
    /// TODO [Vinh - MH03] UC01: KiemTraQuyen("UC01"); tên phòng khác rỗng, không trùng; loại phòng còn áp dụng (QĐ1).
    /// Thêm phòng với TinhTrang = 0.
    /// </summary>
    public KetQua ThemPhong(PhongDTO p)
        => throw new NotImplementedException("TODO [Vinh - MH03] PhongBUS.ThemPhong");

    /// <summary>TODO [Vinh - MH04] UC03: AND các tiêu chí, tên chuỗi chứa, không phân biệt hoa thường; rỗng khác lỗi (KTBS06).</summary>
    public List<PhongDTO> TraCuu(string? tenPhong, int? maLoaiPhong, byte? tinhTrang)
        => throw new NotImplementedException("TODO [Vinh - MH04] PhongBUS.TraCuu");
}
