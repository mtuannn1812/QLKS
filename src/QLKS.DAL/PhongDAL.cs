using QLKS.DTO;

namespace QLKS.DAL;

/// <summary>Bảng PHONG. Phụ trách: Đặng Quang Vinh (MH03, MH04).</summary>
public class PhongDAL
{
    /// <summary>TODO [Vinh - MH03]: PHONG JOIN LOAIPHONG, kèm tên loại và đơn giá hiện hành.</summary>
    public List<PhongDTO> LayDanhMuc()
        => throw new NotImplementedException("TODO [Vinh - MH03] PhongDAL.LayDanhMuc");

    /// <summary>TODO [Vinh]: các phòng TinhTrang = 0 (Phương dùng cho MH05).</summary>
    public List<PhongDTO> LayPhongTrong()
        => throw new NotImplementedException("TODO [Vinh] PhongDAL.LayPhongTrong");

    /// <summary>TODO [Vinh - MH04]: AND các tiêu chí; tên dùng LIKE '%' + @ten + '%'; null thì không lọc (RB48).</summary>
    public List<PhongDTO> TraCuu(string? tenPhong, int? maLoaiPhong, byte? tinhTrang)
        => throw new NotImplementedException("TODO [Vinh - MH04] PhongDAL.TraCuu");

    /// <summary>TODO [Vinh - MH03]: INSERT PHONG với TinhTrang = 0, trả MaPhong.</summary>
    public int Them(PhongDTO p)
        => throw new NotImplementedException("TODO [Vinh - MH03] PhongDAL.Them");

    /// <summary>
    /// TODO [Vinh]: UPDATE PHONG SET TinhTrang = @den WHERE MaPhong IN (...) AND TinhTrang = @tu. Trả số dòng.
    /// Phương (lập phiếu) và Quân (hóa đơn) đều gọi hàm này, nên làm xong trong ngày 3.
    /// </summary>
    public int CapNhatTinhTrang(List<int> dsMaPhong, byte tu, byte den, GiaoDich tx)
        => throw new NotImplementedException("TODO [Vinh] PhongDAL.CapNhatTinhTrang");
}
