namespace QLKS.Web.Models;

/// <summary>
/// Thanh chuyển trang dùng chung cho các danh sách dài (Views/Shared/_PhanTrang.cshtml).
/// DuongDan trả địa chỉ của một trang và phải giữ nguyên điều kiện tra cứu đang dùng.
/// </summary>
public sealed record PhanTrangView(int Trang, int SoTrang, Func<int, string?> DuongDan)
{
    /// <summary>
    /// Các số trang cần hiện: trang đầu, trang cuối và hai trang mỗi bên trang đang xem.
    /// Số 0 là chỗ lược bớt, hiện thành dấu ba chấm.
    /// </summary>
    public IEnumerable<int> CacSoTrang()
    {
        var canHien = new SortedSet<int> { 1, SoTrang };
        for (int t = Math.Max(1, Trang - 2); t <= Math.Min(SoTrang, Trang + 2); t++) canHien.Add(t);

        int truoc = 0;
        foreach (int t in canHien)
        {
            if (t == truoc + 2) yield return truoc + 1;   // chỉ khuyết đúng một trang thì hiện luôn trang đó
            else if (t > truoc + 2) yield return 0;
            yield return t;
            truoc = t;
        }
    }
}
