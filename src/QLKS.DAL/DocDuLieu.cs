using System.Data;

namespace QLKS.DAL;

/// <summary>Hàm đọc giá trị từ DataRow, xử lý DBNull.</summary>
internal static class DocDuLieu
{
    public static T Lay<T>(this DataRow r, string cot)
    {
        var v = r[cot];
        if (v is DBNull) return default!;
        var kieu = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
        return (T)Convert.ChangeType(v, kieu);
    }

    public static byte[]? LayBytes(this DataRow r, string cot) => r[cot] is DBNull ? null : (byte[])r[cot];
}
