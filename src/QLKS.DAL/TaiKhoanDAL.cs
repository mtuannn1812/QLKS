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

    /// <summary>Tra cứu tài khoản theo điều kiện AND, chuỗi chứa, tiêu chí null không lọc (RB48). Không trả mật khẩu.</summary>
    public List<TaiKhoanDTO> TraCuu(string? ten, string? hoTen, int? maVaiTro, byte? trangThai)
    {
        var tenLoc = string.IsNullOrWhiteSpace(ten) ? null : ten.Trim();
        var hoTenLoc = string.IsNullOrWhiteSpace(hoTen) ? null : hoTen.Trim();

        // Vietnamese_CI_AS coi Th, Tr, Ng... là một chữ nên gõ "Quản lý t" không ra "Quản lý thử".
        // Latin1_General_100_CI_AI tìm được từng chữ cái và cả khi gõ không dấu.
        var bang = DataProvider.ExecuteQuery(
            $@"SELECT {CotDoc}
               FROM TAIKHOAN t
               JOIN VAITRO v ON v.MaVaiTro = t.MaVaiTro
               WHERE (@ten IS NULL OR CHARINDEX(@ten, t.TenDangNhap COLLATE Latin1_General_100_CI_AI) > 0)
                 AND (@hoTen IS NULL OR CHARINDEX(@hoTen, t.HoTen COLLATE Latin1_General_100_CI_AI) > 0)
                 AND (@maVaiTro IS NULL OR t.MaVaiTro = @maVaiTro)
                 AND (@trangThai IS NULL OR t.TrangThai = @trangThai)
               ORDER BY t.MaTaiKhoan",
            new { ten = tenLoc, hoTen = hoTenLoc, maVaiTro, trangThai });

        var ketQua = new List<TaiKhoanDTO>(bang.Rows.Count);
        foreach (DataRow r in bang.Rows)
            ketQua.Add(DocDong(r));
        return ketQua;
    }

    /// <summary>Cập nhật họ tên và vai trò có kiểm tra PhienBan. Trả số dòng đổi được.</summary>
    public int CapNhat(TaiKhoanDTO tk, GiaoDich tx)
        => DataProvider.ExecuteNonQuery(
            @"UPDATE TAIKHOAN
              SET HoTen = @hoTen, MaVaiTro = @maVaiTro
              WHERE MaTaiKhoan = @ma AND PhienBan = @pb",
            new { hoTen = tk.HoTen, maVaiTro = tk.MaVaiTro, ma = tk.MaTaiKhoan, pb = tk.PhienBan }, tx);

    /// <summary>Chuyển trạng thái tài khoản có điều kiện trạng thái cũ và PhienBan. Trả số dòng đổi được.</summary>
    public int CapNhatTrangThai(int ma, byte tu, byte den, byte[] pb, GiaoDich tx)
        => DataProvider.ExecuteNonQuery(
            @"UPDATE TAIKHOAN
              SET TrangThai = @den
              WHERE MaTaiKhoan = @ma AND TrangThai = @tu AND PhienBan = @pb",
            new { ma, tu, den, pb }, tx);

    /// <summary>Đếm số Quản lý đang hoạt động trong giao dịch (UPDLOCK, HOLDLOCK) để bảo vệ RB04.</summary>
    public int DemQuanLyHoatDong(GiaoDich tx)
        => Convert.ToInt32(DataProvider.ExecuteScalar(
            "SELECT COUNT(*) FROM TAIKHOAN WITH (UPDLOCK, HOLDLOCK) WHERE MaVaiTro = 1 AND TrangThai = 1",
            null, tx));
}
