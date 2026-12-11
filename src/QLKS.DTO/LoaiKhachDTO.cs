namespace QLKS.DTO;

/// <summary>Bảng LOAIKHACH (mục 3.2.4.3).</summary>
public class LoaiKhachDTO
{
    public int MaLoaiKhach { get; set; }
    public string TenLoaiKhach { get; set; } = "";
    public bool ApDungHeSo { get; set; }
    public bool ConApDung { get; set; } = true;
}
