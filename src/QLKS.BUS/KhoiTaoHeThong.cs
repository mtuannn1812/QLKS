using System.Data.Common;
using QLKS.DAL;

namespace QLKS.BUS;

/// <summary>Cấu hình kết nối khi website khởi động, để tầng Web không phải tham chiếu trực tiếp DAL.</summary>
public static class KhoiTaoHeThong
{
    public static void CauHinhKetNoi(string chuoiKetNoi, DbProviderFactory factory)
        => DataProvider.CauHinh(chuoiKetNoi, factory);
}
