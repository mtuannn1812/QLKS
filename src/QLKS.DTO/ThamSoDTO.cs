namespace QLKS.DTO;

/// <summary>Bảng THAMSO (mục 3.2.4.8).</summary>
public class ThamSoDTO
{
    public string TenThamSo { get; set; } = "";
    public decimal GiaTri { get; set; }
    public bool ChoPhepThayDoi { get; set; }
}
