using System.Data;
using System.Data.Common;
using System.Reflection;

namespace QLKS.DAL;

/// <summary>
/// Lớp kết nối dùng chung (Bảng 3.54). Mọi câu lệnh SQL đều dùng tham số (RB50).
/// Cách dùng tham số: truyền một đối tượng ẩn danh, tên thuộc tính = tên tham số không có @.
///   DataProvider.ExecuteQuery("SELECT * FROM PHONG WHERE MaLoaiPhong = @ma", new { ma = 1 });
/// Cách dùng giao dịch (chỉ BUS mở giao dịch):
///   using var tx = DataProvider.MoGiaoDich();
///   ... gọi các DAL và truyền tx ...
///   tx.Commit();   // không Commit thì khi ra khỏi using sẽ tự ROLLBACK
/// </summary>
public static class DataProvider
{
    private static string? _chuoiKetNoi;
    private static DbProviderFactory? _factory;

    /// <summary>Gọi một lần khi website khởi động (Program.cs).</summary>
    public static void CauHinh(string chuoiKetNoi, DbProviderFactory factory)
    {
        _chuoiKetNoi = chuoiKetNoi;
        _factory = factory;
    }

    private static DbConnection MoKetNoi()
    {
        if (_factory is null || _chuoiKetNoi is null)
            throw new InvalidOperationException("DataProvider chưa được cấu hình. Gọi DataProvider.CauHinh() trong Program.cs.");
        var conn = _factory.CreateConnection()!;
        conn.ConnectionString = _chuoiKetNoi;
        conn.Open();
        return conn;
    }

    /// <summary>Mở kết nối và bắt đầu giao dịch (mức cô lập mặc định READ COMMITTED).</summary>
    public static GiaoDich MoGiaoDich()
    {
        var conn = MoKetNoi();
        return new GiaoDich(conn, conn.BeginTransaction());
    }

    public static DataTable ExecuteQuery(string sql, object? thamSo = null, GiaoDich? tx = null)
        => Chay(sql, thamSo, tx, cmd =>
        {
            using var reader = cmd.ExecuteReader();
            var bang = new DataTable();
            bang.Load(reader);
            return bang;
        });

    /// <summary>Trả số dòng bị ảnh hưởng. Với UPDATE có điều kiện: 0 nghĩa là dữ liệu đã bị người khác đổi.</summary>
    public static int ExecuteNonQuery(string sql, object? thamSo = null, GiaoDich? tx = null)
        => Chay(sql, thamSo, tx, cmd => cmd.ExecuteNonQuery());

    public static object? ExecuteScalar(string sql, object? thamSo = null, GiaoDich? tx = null)
        => Chay(sql, thamSo, tx, cmd =>
        {
            var kq = cmd.ExecuteScalar();
            return kq is DBNull ? null : kq;
        });

    private static T Chay<T>(string sql, object? thamSo, GiaoDich? tx, Func<DbCommand, T> thucHien)
    {
        DbConnection? connRieng = null;
        try
        {
            var conn = tx?.KetNoi ?? (connRieng = MoKetNoi());
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.Transaction = tx?.Tx;
            ThemThamSo(cmd, thamSo);
            return thucHien(cmd);
        }
        finally
        {
            connRieng?.Dispose();
        }
    }

    private static void ThemThamSo(DbCommand cmd, object? thamSo)
    {
        if (thamSo is null) return;
        foreach (PropertyInfo p in thamSo.GetType().GetProperties())
        {
            var par = cmd.CreateParameter();
            par.ParameterName = "@" + p.Name;
            par.Value = p.GetValue(thamSo) ?? DBNull.Value;
            cmd.Parameters.Add(par);
        }
    }
}

/// <summary>Một giao dịch CSDL. Dispose khi chưa Commit thì tự ROLLBACK (RB46).</summary>
public sealed class GiaoDich : IDisposable
{
    internal DbConnection KetNoi { get; }
    internal DbTransaction Tx { get; }
    private bool _daKetThuc;

    internal GiaoDich(DbConnection ketNoi, DbTransaction tx)
    {
        KetNoi = ketNoi;
        Tx = tx;
    }

    public void Commit() { Tx.Commit(); _daKetThuc = true; }

    public void Rollback() { if (!_daKetThuc) { Tx.Rollback(); _daKetThuc = true; } }

    public void Dispose()
    {
        if (!_daKetThuc) { try { Tx.Rollback(); } catch { /* kết nối đã đóng */ } }
        Tx.Dispose();
        KetNoi.Dispose();
    }
}
