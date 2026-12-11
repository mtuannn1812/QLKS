using System.Data;
using QLKS.DTO;

namespace QLKS.DAL;

/// <summary>
/// Bảng TAIKHOAN. Phần đăng nhập và tạo Quản lý đầu tiên đã làm sẵn.
/// Phần tra cứu, cập nhật, khóa/mở khóa: Trần Đăng Quân (MH13, MH14).
/// </summary>
public class TaiKhoanDAL
{
    private const string CotDoc = @"t.MaTaiKhoan, t.TenDangNhap, t.HoTen, t.MaVaiTro, v.TenVaiTro, t.TrangThai, t.PhienBan";

    private static TaiKhoanDTO DocDong(DataRow r) => new()
    {
        MaTaiKhoan = r.Lay<int>("MaTaiKhoan"),
        TenDangNhap = r.Lay<string>("TenDangNhap"),
        HoTen = r.Lay<string>("HoTen"),
        MaVaiTro = r.Lay<int>("MaVaiTro"),
        TenVaiTro = r.Lay<string>("TenVaiTro"),
        TrangThai = r.Lay<byte>("TrangThai"),
        PhienBan = r.LayBytes("PhienBan"),
    };

    /// <summary>Đọc tài khoản kèm băm và muối, CHỈ dùng cho TaiKhoanBUS.DangNhap (không đưa lên GUI).</summary>
    public (TaiKhoanDTO TaiKhoan, byte[] Hash, byte[] Muoi)? LayThongTinXacThuc(string tenDangNhap)
    {
        var bang = DataProvider.ExecuteQuery(
            $"SELECT {CotDoc}, t.MatKhauHash, t.MuoiMatKhau FROM TAIKHOAN t JOIN VAITRO v ON v.MaVaiTro = t.MaVaiTro WHERE t.TenDangNhap = @ten",
            new { ten = tenDangNhap });
        if (bang.Rows.Count == 0) return null;
        var r = bang.Rows[0];
        return (DocDong(r), (byte[])r["MatKhauHash"], (byte[])r["MuoiMatKhau"]);
    }

    public TaiKhoanDTO? LayTheoMa(int maTaiKhoan, GiaoDich? tx = null)
    {
        var bang = DataProvider.ExecuteQuery(
            $"SELECT {CotDoc} FROM TAIKHOAN t JOIN VAITRO v ON v.MaVaiTro = t.MaVaiTro WHERE t.MaTaiKhoan = @ma",
            new { ma = maTaiKhoan }, tx);
        return bang.Rows.Count == 0 ? null : DocDong(bang.Rows[0]);
    }

    public int DemTatCa(GiaoDich? tx = null)
        => Convert.ToInt32(DataProvider.ExecuteScalar("SELECT COUNT(*) FROM TAIKHOAN WITH (UPDLOCK, HOLDLOCK)", null, tx));

    /// <summary>Thêm tài khoản, trả MaTaiKhoan mới.</summary>
    public int Them(TaiKhoanDTO tk, byte[] hash, byte[] muoi, GiaoDich tx)
    {
        var ma = DataProvider.ExecuteScalar(
            @"INSERT INTO TAIKHOAN (TenDangNhap, HoTen, MatKhauHash, MuoiMatKhau, MaVaiTro, TrangThai)
              OUTPUT INSERTED.MaTaiKhoan
              VALUES (@ten, @hoTen, @hash, @muoi, @vaiTro, 1)",
            new { ten = tk.TenDangNhap, hoTen = tk.HoTen, hash, muoi, vaiTro = tk.MaVaiTro }, tx);
        return Convert.ToInt32(ma);
    }

    /// <summary>TODO [Quân - MH13]: tra cứu theo AND, chuỗi chứa, tiêu chí null thì không lọc (RB48).</summary>
    public List<TaiKhoanDTO> TraCuu(string? ten, string? hoTen, int? maVaiTro, byte? trangThai)
        => throw new NotImplementedException("TODO [Quân - MH13] TaiKhoanDAL.TraCuu");

    /// <summary>TODO [Quân - MH14]: UPDATE HoTen, MaVaiTro WHERE MaTaiKhoan = @ma AND PhienBan = @pb. Trả số dòng.</summary>
    public int CapNhat(TaiKhoanDTO tk, GiaoDich tx)
        => throw new NotImplementedException("TODO [Quân - MH14] TaiKhoanDAL.CapNhat");

    /// <summary>TODO [Quân - MH13]: UPDATE TrangThai = @den WHERE MaTaiKhoan = @ma AND TrangThai = @tu AND PhienBan = @pb.</summary>
    public int CapNhatTrangThai(int ma, byte tu, byte den, byte[] pb, GiaoDich tx)
        => throw new NotImplementedException("TODO [Quân - MH13] TaiKhoanDAL.CapNhatTrangThai");

    /// <summary>TODO [Quân - MH13]: COUNT Quản lý đang hoạt động, đọc WITH (UPDLOCK, HOLDLOCK) (RB04).</summary>
    public int DemQuanLyHoatDong(GiaoDich tx)
        => throw new NotImplementedException("TODO [Quân - MH13] TaiKhoanDAL.DemQuanLyHoatDong");
}
