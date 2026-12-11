using System.Security.Cryptography;
using System.Text;

namespace QLKS.BUS.TienIch;

/// <summary>Băm mật khẩu PBKDF2-HMAC-SHA256, 100.000 vòng, muối 16 byte, kết quả 32 byte (Bảng 3.6, RB38).</summary>
public static class MatKhauHelper
{
    public const int SoVong = 100_000;
    public const int DoDaiMuoi = 16;
    public const int DoDaiHash = 32;

    public static byte[] TaoMuoi() => RandomNumberGenerator.GetBytes(DoDaiMuoi);

    public static byte[] Bam(string matKhau, byte[] muoi)
        => Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(matKhau), muoi, SoVong, HashAlgorithmName.SHA256, DoDaiHash);

    /// <summary>So sánh với thời gian không đổi để không lộ thông tin qua thời gian phản hồi.</summary>
    public static bool KiemTra(string matKhau, byte[] muoi, byte[] hash)
        => CryptographicOperations.FixedTimeEquals(Bam(matKhau, muoi), hash);
}
