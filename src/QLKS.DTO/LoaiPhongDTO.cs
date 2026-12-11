namespace QLKS.DTO;

/// <summary>Bảng LOAIPHONG (mục 3.2.4.1).</summary>
public class LoaiPhongDTO
{
    public int MaLoaiPhong { get; set; }
    public string TenLoaiPhong { get; set; } = "";
    public decimal DonGia { get; set; }
    public bool ConApDung { get; set; } = true;
}
