using System.Data.Common;
using QLKS.BUS.TienIch;
using QLKS.DAL;
using QLKS.DTO;

namespace QLKS.BUS;

public class QuyDinhBUS
{
    private readonly PhienLamViec _phien;
    private readonly PhanQuyenBUS _quyen;
    private readonly ThamSoDAL _thamSo = new();
    private readonly LoaiPhongDAL _loaiPhong = new();
    private readonly LoaiKhachDAL _loaiKhach = new();
    private readonly LichSuDAL _lichSu = new();

    public QuyDinhBUS(PhienLamViec phien)
    {
        _phien = phien;
        _quyen = new PhanQuyenBUS(phien);
    }

    public decimal LayThamSo(string ten) => _thamSo.LayGiaTri(ten);

    public int LaySoKhachToiDa() => (int)LayThamSo("SoKhachToiDa");

    public List<LoaiKhachDTO> LayLoaiKhachApDung() => _loaiKhach.LayDangApDung();

    public List<LoaiPhongDTO> LayTatCaLoaiPhong() => _loaiPhong.LayTatCa();

    public List<LoaiKhachDTO> LayTatCaLoaiKhach() => _loaiKhach.LayTatCa();

    public List<ThamSoDTO> LayTatCaThamSo() => _thamSo.LayTatCa();

    public KetQua LuuLoaiPhong(List<LoaiPhongDTO> ds)
    {
        if (!_quyen.KiemTraQuyen("UC06.1"))
            return KetQua.Loi("Không có quyền thực hiện chức năng.");

        if (ds is null || ds.Count == 0)
            return KetQua.Loi("Danh sách loại phòng không được trống.");

        var tenDaCo = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < ds.Count; i++)
        {
            var item = ds[i];
            item.TenLoaiPhong = (item.TenLoaiPhong ?? "").Trim();
            if (string.IsNullOrEmpty(item.TenLoaiPhong))
                return KetQua.Loi($"Tên loại phòng ở dòng {i + 1} không được để trống.");
            if (item.TenLoaiPhong.Length > 50)
                return KetQua.Loi($"Tên loại phòng '{item.TenLoaiPhong}' vượt quá 50 ký tự.");
            if (!tenDaCo.Add(item.TenLoaiPhong))
                return KetQua.Loi($"Tên loại phòng '{item.TenLoaiPhong}' bị trùng.");
            if (item.DonGia <= 0)
                return KetQua.Loi($"Đơn giá của loại phòng '{item.TenLoaiPhong}' phải lớn hơn 0.");
            if (item.DonGia != Math.Truncate(item.DonGia))
                return KetQua.Loi($"Đơn giá của loại phòng '{item.TenLoaiPhong}' phải là số nguyên (đồng).");
        }

        if (!ds.Any(x => x.ConApDung))
            return KetQua.Loi("Phải có ít nhất một loại phòng đang áp dụng.");

        try
        {
            using var tx = DataProvider.MoGiaoDich();
            var cu = _loaiPhong.LayTatCa(tx).ToDictionary(x => x.MaLoaiPhong);

            foreach (int maCu in cu.Keys)
            {
                if (!ds.Any(x => x.MaLoaiPhong == maCu))
                    return KetQua.Loi("Không được xóa loại phòng đã có, chỉ được bỏ chọn đang áp dụng.");
            }

            bool coThayDoi = false;
            foreach (var item in ds)
            {
                if (item.MaLoaiPhong == 0)
                {
                    int maMoi = _loaiPhong.Them(item, tx);
                    _lichSu.GhiLichSuQuyDinh(
                        "LOAIPHONG",
                        $"Loại phòng #{maMoi} ({item.TenLoaiPhong})",
                        null,
                        $"Ten={item.TenLoaiPhong}; DonGia={item.DonGia:0}; ConApDung={item.ConApDung}",
                        _phien.MaTaiKhoan,
                        tx);
                    coThayDoi = true;
                }
                else if (cu.TryGetValue(item.MaLoaiPhong, out var old))
                {
                    if (old.TenLoaiPhong != item.TenLoaiPhong || old.DonGia != item.DonGia || old.ConApDung != item.ConApDung)
                    {
                        _loaiPhong.CapNhat(item, tx);
                        _lichSu.GhiLichSuQuyDinh(
                            "LOAIPHONG",
                            $"Loại phòng #{item.MaLoaiPhong} ({item.TenLoaiPhong})",
                            $"Ten={old.TenLoaiPhong}; DonGia={old.DonGia:0}; ConApDung={old.ConApDung}",
                            $"Ten={item.TenLoaiPhong}; DonGia={item.DonGia:0}; ConApDung={item.ConApDung}",
                            _phien.MaTaiKhoan,
                            tx);
                        coThayDoi = true;
                    }
                }
                else
                {
                    return KetQua.Loi("Dữ liệu loại phòng không hợp lệ, vui lòng tải lại trang.");
                }
            }

            tx.Commit();
            return KetQua.Dung(null, coThayDoi ? "Đã lưu quy định loại phòng." : "Không có thay đổi nào.");
        }
        catch (DbException)
        {
            return KetQua.Loi("Không lưu được quy định loại phòng, dữ liệu chưa thay đổi.");
        }
    }

    public KetQua LuuQuyDinhKhach(List<LoaiKhachDTO> ds, int soKhachToiDa)
    {
        if (!_quyen.KiemTraQuyen("UC06.2"))
            return KetQua.Loi("Không có quyền thực hiện chức năng.");

        if (soKhachToiDa < 1 || soKhachToiDa > 3)
            return KetQua.Loi("Số khách tối đa trong phòng phải là số nguyên từ 1 đến 3.", "SoKhachToiDa");

        if (ds is null || ds.Count == 0)
            return KetQua.Loi("Danh sách loại khách không được trống.");

        var tenDaCo = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < ds.Count; i++)
        {
            var item = ds[i];
            item.TenLoaiKhach = (item.TenLoaiKhach ?? "").Trim();
            if (string.IsNullOrEmpty(item.TenLoaiKhach))
                return KetQua.Loi($"Tên loại khách ở dòng {i + 1} không được để trống.");
            if (item.TenLoaiKhach.Length > 50)
                return KetQua.Loi($"Tên loại khách '{item.TenLoaiKhach}' vượt quá 50 ký tự.");
            if (!tenDaCo.Add(item.TenLoaiKhach))
                return KetQua.Loi($"Tên loại khách '{item.TenLoaiKhach}' bị trùng.");
        }

        if (!ds.Any(x => x.ConApDung))
            return KetQua.Loi("Phải có ít nhất một loại khách đang áp dụng.");

        try
        {
            using var tx = DataProvider.MoGiaoDich();
            var cu = _loaiKhach.LayTatCa(tx).ToDictionary(x => x.MaLoaiKhach);

            foreach (int maCu in cu.Keys)
            {
                if (!ds.Any(x => x.MaLoaiKhach == maCu))
                    return KetQua.Loi("Không được xóa loại khách đã có, chỉ được bỏ chọn đang áp dụng.");
            }

            bool coThayDoi = false;
            foreach (var item in ds)
            {
                if (item.MaLoaiKhach == 0)
                {
                    int maMoi = _loaiKhach.Them(item, tx);
                    _lichSu.GhiLichSuQuyDinh(
                        "LOAIKHACH",
                        $"Loại khách #{maMoi} ({item.TenLoaiKhach})",
                        null,
                        $"Ten={item.TenLoaiKhach}; ApDungHeSo={item.ApDungHeSo}; ConApDung={item.ConApDung}",
                        _phien.MaTaiKhoan,
                        tx);
                    coThayDoi = true;
                }
                else if (cu.TryGetValue(item.MaLoaiKhach, out var old))
                {
                    if (old.TenLoaiKhach != item.TenLoaiKhach || old.ApDungHeSo != item.ApDungHeSo || old.ConApDung != item.ConApDung)
                    {
                        _loaiKhach.CapNhat(item, tx);
                        _lichSu.GhiLichSuQuyDinh(
                            "LOAIKHACH",
                            $"Loại khách #{item.MaLoaiKhach} ({item.TenLoaiKhach})",
                            $"Ten={old.TenLoaiKhach}; ApDungHeSo={old.ApDungHeSo}; ConApDung={old.ConApDung}",
                            $"Ten={item.TenLoaiKhach}; ApDungHeSo={item.ApDungHeSo}; ConApDung={item.ConApDung}",
                            _phien.MaTaiKhoan,
                            tx);
                        coThayDoi = true;
                    }
                }
                else
                {
                    return KetQua.Loi("Dữ liệu loại khách không hợp lệ, vui lòng tải lại trang.");
                }
            }

            int soKhachCu = (int)_thamSo.LayGiaTri("SoKhachToiDa", tx);
            if (soKhachCu != soKhachToiDa)
            {
                int n = _thamSo.CapNhatGiaTri("SoKhachToiDa", soKhachToiDa, tx);
                if (n == 0)
                    return KetQua.Loi("Tham số SoKhachToiDa không được phép thay đổi.");
                _lichSu.GhiLichSuQuyDinh(
                    "THAMSO",
                    "SoKhachToiDa",
                    soKhachCu.ToString(),
                    soKhachToiDa.ToString(),
                    _phien.MaTaiKhoan,
                    tx);
                coThayDoi = true;
            }

            tx.Commit();
            return KetQua.Dung(null, coThayDoi ? "Đã lưu quy định khách." : "Không có thay đổi nào.");
        }
        catch (DbException)
        {
            return KetQua.Loi("Không lưu được quy định khách, dữ liệu chưa thay đổi.");
        }
    }

    public KetQua LuuTyLePhuThu(decimal tyLe)
    {
        if (!_quyen.KiemTraQuyen("UC06.3"))
            return KetQua.Loi("Không có quyền thực hiện chức năng.");

        if (tyLe < 0 || tyLe > 9.9999m)
            return KetQua.Loi("Tỷ lệ phụ thu không được âm và không vượt quá 9,9999 (999,99%).", "TyLePhuThu");

        try
        {
            using var tx = DataProvider.MoGiaoDich();
            decimal tyLeCu = _thamSo.LayGiaTri("TyLePhuThu", tx);
            if (tyLeCu == tyLe)
            {
                tx.Commit();
                return KetQua.Dung(null, "Không có thay đổi nào.");
            }

            int n = _thamSo.CapNhatGiaTri("TyLePhuThu", tyLe, tx);
            if (n == 0)
                return KetQua.Loi("Tham số TyLePhuThu không được phép thay đổi.");

            _lichSu.GhiLichSuQuyDinh(
                "THAMSO",
                "TyLePhuThu",
                tyLeCu.ToString("0.####"),
                tyLe.ToString("0.####"),
                _phien.MaTaiKhoan,
                tx);

            tx.Commit();
            return KetQua.Dung(null, "Đã lưu tỷ lệ phụ thu.");
        }
        catch (DbException)
        {
            return KetQua.Loi("Không lưu được tỷ lệ phụ thu, dữ liệu chưa thay đổi.");
        }
    }
}
