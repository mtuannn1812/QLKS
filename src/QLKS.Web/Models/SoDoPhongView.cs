using QLKS.DTO;

namespace QLKS.Web.Models;

/// <summary>Sơ đồ phòng trên màn hình chính (MH02): các ô phòng xếp theo loại phòng.</summary>
public sealed class SoDoPhongView
{
    public List<LoaiPhongTrenSoDo> CacLoai { get; init; } = new();
    public bool DuocThemPhong { get; init; }
    public bool DuocLapPhieu { get; init; }
    public bool DuocThanhToan { get; init; }
    public bool DuocXemPhieu { get; init; }

    public int SoPhong => CacLoai.Sum(l => l.CacPhong.Count);
    public int SoPhongTrong => CacLoai.Sum(l => l.SoPhongTrong);
}

public sealed record LoaiPhongTrenSoDo(LoaiPhongDTO Loai, List<OPhong> CacPhong)
{
    public int SoPhongTrong => CacPhong.Count(o => !o.DaThue);
}

/// <summary>
/// Một ô phòng. LapDuoc: phòng trống mà phiếu thuê cho chọn. Phieu: phiếu đang thuê, null khi phòng trống
/// hoặc không có quyền xem. TamTinh: số ngày và tiền tính đến hôm nay, null khi không có quyền thanh toán.
/// </summary>
public sealed record OPhong(PhongDTO Phong, bool LapDuoc, PhieuThueDTO? Phieu, CTHoaDonDTO? TamTinh)
{
    public bool DaThue => Phong.TinhTrang == 1;
}
