namespace QLKS.DTO;

/// <summary>Kết quả báo cáo doanh thu tháng (BM5). Không phải bảng CSDL.</summary>
public class BaoCaoDTO
{
    public int Thang { get; set; }
    public int Nam { get; set; }
    public decimal TongDoanhThu { get; set; }
    public List<DongBaoCaoDTO> DanhSachDong { get; set; } = new();
}

/// <summary>Một dòng của BM5.</summary>
public class DongBaoCaoDTO
{
    public int MaLoaiPhong { get; set; }
    public string TenLoaiPhong { get; set; } = "";
    public decimal DoanhThu { get; set; }
    /// <summary>Tỷ lệ phần trăm, làm tròn 2 chữ số (công thức 1.3).</summary>
    public decimal TyLe { get; set; }
}
