namespace QLKS.BUS.TienIch;

/// <summary>
/// Đọc số tiền thành chữ cho hóa đơn: 562.500 → "Năm trăm sáu mươi hai nghìn năm trăm đồng".
/// Đọc từng lớp ba chữ số từ trái sang phải. Lớp trống nằm giữa đọc là "không nghìn", "không triệu"
/// để 2.000.500 không lẫn với 2.500.000.
/// </summary>
public static class SoTienBangChu
{
    private const long MotTy = 1_000_000_000;

    private static readonly string[] ChuSo =
        { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };

    /// <summary>Số tiền là số nguyên không âm, tối đa 18 chữ số như cột decimal(18,0) trong CSDL.</summary>
    public static string Doc(decimal soTien)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(soTien);
        long so = decimal.ToInt64(soTien);

        var tu = new List<string>();
        if (so == 0) tu.Add(ChuSo[0]);
        if (so >= MotTy)
        {
            DocDuoiMotTy((int)(so / MotTy), docDuLop: false, tu);
            tu.Add("tỷ");
        }
        DocDuoiMotTy((int)(so % MotTy), docDuLop: so >= MotTy, tu);
        tu.Add("đồng");

        string chu = string.Join(' ', tu);
        return char.ToUpper(chu[0]) + chu[1..];
    }

    /// <param name="docDuLop">Đã đọc phần lớn hơn ở phía trước, nên lớp trống và hàng trăm trống cũng phải đọc.</param>
    private static void DocDuoiMotTy(int so, bool docDuLop, List<string> tu)
    {
        foreach (var (donVi, tenLop) in new[] { (1_000_000, "triệu"), (1_000, "nghìn"), (1, "") })
        {
            if (so == 0) return;   // các lớp còn lại đều trống thì không đọc nữa
            int lop = so / donVi;
            so %= donVi;
            if (lop == 0 && !docDuLop) continue;

            if (lop == 0) tu.Add(ChuSo[0]);
            else DocBaChuSo(lop, docDuLop, tu);
            if (tenLop.Length > 0) tu.Add(tenLop);
            docDuLop = true;
        }
    }

    private static void DocBaChuSo(int so, bool docHangTram, List<string> tu)
    {
        int tram = so / 100, chuc = so / 10 % 10, donVi = so % 10;

        docHangTram |= tram > 0;
        if (docHangTram) { tu.Add(ChuSo[tram]); tu.Add("trăm"); }

        if (chuc == 1) tu.Add("mười");
        else if (chuc > 1) { tu.Add(ChuSo[chuc]); tu.Add("mươi"); }
        else if (docHangTram && donVi > 0) tu.Add("linh");

        if (donVi == 1 && chuc > 1) tu.Add("mốt");
        else if (donVi == 5 && chuc > 0) tu.Add("lăm");
        else if (donVi > 0) tu.Add(ChuSo[donVi]);
    }
}
