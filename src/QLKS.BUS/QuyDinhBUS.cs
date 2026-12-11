using QLKS.BUS.TienIch;
using QLKS.DAL;
using QLKS.DTO;

namespace QLKS.BUS;

/// <summary>Quy định (Bảng 3.52). Đã làm sẵn: LayThamSo, LaySoKhachToiDa. Phần còn lại: Lê Anh Tiến (MH10-MH12).</summary>
public class QuyDinhBUS
{
    private readonly PhienLamViec _phien;
    private readonly ThamSoDAL _thamSo = new();

    public QuyDinhBUS(PhienLamViec phien) => _phien = phien;

    /// <summary>Đọc giá trị hiện hành trong THAMSO. Dùng chung, không cần kiểm tra quyền.</summary>
    public decimal LayThamSo(string ten) => _thamSo.LayGiaTri(ten);

    public int LaySoKhachToiDa() => (int)LayThamSo("SoKhachToiDa");

    /// <summary>TODO [Tiến]: trả các loại khách ConApDung = 1 (Phương dùng cho MH05).</summary>
    public List<LoaiKhachDTO> LayLoaiKhachApDung()
        => new LoaiKhachDAL().LayDangApDung();

    /// <summary>TODO [Tiến - MH10] UC06.1: tên không trùng, đơn giá &gt; 0, còn ít nhất một loại áp dụng; không xóa; ghi LICHSUQUYDINH.</summary>
    public KetQua LuuLoaiPhong(List<LoaiPhongDTO> ds)
        => throw new NotImplementedException("TODO [Tiến - MH10] QuyDinhBUS.LuuLoaiPhong");

    /// <summary>TODO [Tiến - MH11] UC06.2: còn ít nhất một loại khách áp dụng; số khách tối đa nguyên từ 1 đến 3 (XN03).</summary>
    public KetQua LuuQuyDinhKhach(List<LoaiKhachDTO> ds, int soKhachToiDa)
        => throw new NotImplementedException("TODO [Tiến - MH11] QuyDinhBUS.LuuQuyDinhKhach");

    /// <summary>TODO [Tiến - MH12] UC06.3: tỷ lệ không âm; chỉ đổi tham số ChoPhepThayDoi = 1; ghi LICHSUQUYDINH.</summary>
    public KetQua LuuTyLePhuThu(decimal tyLe)
        => throw new NotImplementedException("TODO [Tiến - MH12] QuyDinhBUS.LuuTyLePhuThu");
}
