using System.Data;
using QLKS.DTO;

namespace QLKS.DAL;

/// <summary>Bảng THAMSO. Phần đọc đã làm sẵn; phần ghi: Lê Anh Tiến (MH12).</summary>
public class ThamSoDAL
{
    public decimal LayGiaTri(string ten, GiaoDich? tx = null)
    {
        var v = DataProvider.ExecuteScalar("SELECT GiaTri FROM THAMSO WHERE TenThamSo = @ten", new { ten }, tx)
                ?? throw new InvalidOperationException($"Thiếu tham số {ten} trong bảng THAMSO.");
        return Convert.ToDecimal(v);
    }

    public List<ThamSoDTO> LayTatCa()
    {
        var bang = DataProvider.ExecuteQuery("SELECT TenThamSo, GiaTri, ChoPhepThayDoi FROM THAMSO ORDER BY TenThamSo");
        return bang.Rows.Cast<DataRow>().Select(r => new ThamSoDTO
        {
            TenThamSo = r.Lay<string>("TenThamSo"),
            GiaTri = r.Lay<decimal>("GiaTri"),
            ChoPhepThayDoi = r.Lay<bool>("ChoPhepThayDoi"),
        }).ToList();
    }

    /// <summary>TODO [Tiến - MH12]: UPDATE THAMSO SET GiaTri = @giaTri WHERE TenThamSo = @ten AND ChoPhepThayDoi = 1. Trả số dòng.</summary>
    public int CapNhatGiaTri(string ten, decimal giaTri, GiaoDich tx)
        => throw new NotImplementedException("TODO [Tiến - MH12] ThamSoDAL.CapNhatGiaTri");
}
