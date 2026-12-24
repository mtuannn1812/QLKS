using System.Data;
using QLKS.DTO;

namespace QLKS.DAL;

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

    public int CapNhatGiaTri(string ten, decimal giaTri, GiaoDich tx)
        => DataProvider.ExecuteNonQuery(
            "UPDATE THAMSO SET GiaTri = @giaTri WHERE TenThamSo = @ten AND ChoPhepThayDoi = 1",
            new { ten, giaTri },
            tx);
}
