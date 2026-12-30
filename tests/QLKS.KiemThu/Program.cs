// Kiểm thử không cần CSDL cho TinhTienBUS và MatKhauHelper.
// Chạy: dotnet run --project tests/QLKS.KiemThu
using QLKS.BUS;
using QLKS.BUS.TienIch;
using QLKS.DTO;

var thamSo = new Dictionary<string, decimal>
{
    ["TyLePhuThu"] = 0.25m, ["SoKhachBatDauPhuThu"] = 3m, ["HeSoKhachNuocNgoai"] = 1.5m,
};
var tinhTien = new TinhTienBUS(ten => thamSo[ten]);
int dat = 0, truot = 0;

void KiemTra(string ten, object thucTe, object mongDoi)
{
    bool ok = Equals(thucTe, mongDoi);
    Console.WriteLine($"{(ok ? "ĐẠT " : "TRƯỢT")} | {ten} | thực tế = {thucTe}, mong đợi = {mongDoi}");
    if (ok) dat++; else truot++;
}

// TT01: ví dụ trong báo cáo (Bảng 3.49): 150.000 × 2 × 1,25 × 1,5 = 562.500
var ct101 = new CTHoaDonDTO { DonGia = 150000m, SoNgayThue = 2, SoKhach = 3, CoKhachNuocNgoai = true };
KiemTra("TT01 Phòng A, 2 ngày, 3 khách, có khách nước ngoài", tinhTien.TinhThanhTien(ct101), 562500m);
KiemTra("TT01 tỷ lệ phụ thu đã chốt", ct101.TyLePhuThu, 0.25m);
KiemTra("TT01 hệ số đã chốt", ct101.HeSoKhachNuocNgoai, 1.5m);

// TT02: 2 khách nội địa -> không phụ thu, hệ số 1
var ct203 = new CTHoaDonDTO { DonGia = 170000m, SoNgayThue = 1, SoKhach = 2, CoKhachNuocNgoai = false };
KiemTra("TT02 Phòng B, 1 ngày, 2 khách nội địa", tinhTien.TinhThanhTien(ct203), 170000m);

// TT03: trị giá hóa đơn 2 phòng = 732.500 (MH08)
KiemTra("TT03 Trị giá hóa đơn hai phòng", tinhTien.TinhTriGia(new List<CTHoaDonDTO> { ct101, ct203 }), 732500m);

// TT04: số ngày thuê tối thiểu 1 (XN01)
KiemTra("TT04 Trả phòng trong ngày", tinhTien.TinhSoNgayThue(new DateTime(2026, 12, 12, 8, 0, 0), new DateTime(2026, 12, 12, 20, 0, 0)), 1);
KiemTra("TT05 Từ 12/12 đến 15/12", tinhTien.TinhSoNgayThue(new DateTime(2026, 12, 12), new DateTime(2026, 12, 15)), 3);

// TT06: làm tròn nửa đồng ra xa 0 (không làm tròn về số chẵn)
thamSo["TyLePhuThu"] = 0.0003m;
var ctLe = new CTHoaDonDTO { DonGia = 5000m, SoNgayThue = 1, SoKhach = 3, CoKhachNuocNgoai = false }; // 5000 × 1,0003 = 5001,5
KiemTra("TT06 5.001,5 làm tròn thành 5.002", tinhTien.TinhThanhTien(ctLe), 5002m);

// BC01-BC11: đọc số tiền thành chữ trên hóa đơn, đọc từng lớp từ trái sang phải như sách Toán 4
void KiemTraDocTien(string ten, decimal soTien, string mongDoi) => KiemTra(ten, SoTienBangChu.Doc(soTien), mongDoi);
KiemTraDocTien("BC01 Hóa đơn phòng 101 ở TT01", 562500m, "Năm trăm sáu mươi hai nghìn năm trăm đồng");
KiemTraDocTien("BC01 Hóa đơn hai phòng ở TT03", 732500m, "Bảy trăm ba mươi hai nghìn năm trăm đồng");
KiemTraDocTien("BC02 Không đồng", 0m, "Không đồng");
KiemTraDocTien("BC03 Hàng chục là 1", 10000m, "Mười nghìn đồng");
KiemTraDocTien("BC03 Hàng chục là 1, hàng đơn vị là 1", 11000m, "Mười một nghìn đồng");
KiemTraDocTien("BC04 Một đọc là mốt", 21000m, "Hai mươi mốt nghìn đồng");
KiemTraDocTien("BC04 Năm đọc là lăm", 15000m, "Mười lăm nghìn đồng");
KiemTraDocTien("BC04 Năm trước mươi vẫn là năm", 55000m, "Năm mươi lăm nghìn đồng");
KiemTraDocTien("BC05 Hàng chục là 0 đọc linh", 105000m, "Một trăm linh năm nghìn đồng");
KiemTraDocTien("BC05 Hàng chục là 0, hàng đơn vị là 1", 201000m, "Hai trăm linh một nghìn đồng");
KiemTraDocTien("BC06 Lớp sau thiếu hàng trăm", 1005000m, "Một triệu không trăm linh năm nghìn đồng");
KiemTraDocTien("BC06 Lớp sau thiếu hàng trăm, có hàng chục", 1050000m, "Một triệu không trăm năm mươi nghìn đồng");
KiemTraDocTien("BC07 Lớp nghìn trống, không lẫn với 2.500.000", 2000500m, "Hai triệu không nghìn năm trăm đồng");
KiemTraDocTien("BC07 Lớp triệu trống", 1000500000m, "Một tỷ không triệu năm trăm nghìn đồng");
KiemTraDocTien("BC08 Tròn triệu", 1000000m, "Một triệu đồng");
KiemTraDocTien("BC08 Tròn tỷ", 1000000000m, "Một tỷ đồng");
KiemTraDocTien("BC09 Đủ các lớp", 1234567891m,
    "Một tỷ hai trăm ba mươi bốn triệu năm trăm sáu mươi bảy nghìn tám trăm chín mươi mốt đồng");
KiemTraDocTien("BC10 Nghìn tỷ", 1000000000000m, "Một nghìn tỷ đồng");
KiemTraDocTien("BC10 Số lớn nhất cột TriGia chứa được", 999999999999999999m,
    "Chín trăm chín mươi chín triệu chín trăm chín mươi chín nghìn chín trăm chín mươi chín tỷ "
    + "chín trăm chín mươi chín triệu chín trăm chín mươi chín nghìn chín trăm chín mươi chín đồng");
string docSoAm;
try { docSoAm = SoTienBangChu.Doc(-1m); } catch (ArgumentOutOfRangeException) { docSoAm = "từ chối"; }
KiemTra("BC11 Số âm bị từ chối", docSoAm, "từ chối");

// PT01-PT02: số giấy tờ của khách; P1234567 là hộ chiếu của khách nước ngoài trong database/03_demo_data.sql
KetQua KiemTraGiayTo(string so) => new PhieuThueBUS(PhienLamViec.ChuaDangNhap).KiemTraPhieu(new PhieuThueDTO
{
    MaPhong = 1,
    NgayBatDauThue = DateTime.Today,
    DanhSachKhach = new() { new() { TenKhach = "John Smith", MaLoaiKhach = 2, CMND = so, DiaChi = "London" } }
});
KiemTra("PT01 Hộ chiếu có chữ cái", KiemTraGiayTo("P1234567").ThanhCong, true);
KiemTra("PT01 CMND 12 chữ số", KiemTraGiayTo("079201000123").ThanhCong, true);
KiemTra("PT02 Ký tự khác chữ và số bị từ chối", KiemTraGiayTo("P123-4567").ThanhCong, false);

// PT03-PT05: chia trang danh sách phiếu thuê, mỗi trang 50 phiếu; kết quả là (trang đang xem, tổng số trang)
KiemTra("PT03 50 phiếu vừa đủ một trang", PhieuThueBUS.ChiaTrang(50, 1), (1, 1));
KiemTra("PT03 51 phiếu sang trang thứ hai", PhieuThueBUS.ChiaTrang(51, 2), (2, 2));
KiemTra("PT03 100.000 phiếu chia thành 2.000 trang", PhieuThueBUS.ChiaTrang(100000, 1000), (1000, 2000));
KiemTra("PT04 Không có phiếu nào vẫn là trang 1/1", PhieuThueBUS.ChiaTrang(0, 1), (1, 1));
KiemTra("PT05 Số trang quá lớn được đưa về trang cuối", PhieuThueBUS.ChiaTrang(120, 99), (3, 3));
KiemTra("PT05 Số trang bằng 0 được đưa về trang đầu", PhieuThueBUS.ChiaTrang(120, 0), (1, 3));

// PT06: ngày bắt đầu gõ nhầm năm; SQL Server chỉ nhận ngày từ năm 1753
string? LoiNgayBatDau(DateTime ngay) => new PhieuThueBUS(PhienLamViec.ChuaDangNhap).KiemTraPhieu(new PhieuThueDTO
{
    MaPhong = 1,
    NgayBatDauThue = ngay,
    DanhSachKhach = new() { new() { TenKhach = "Nguyễn Văn An", MaLoaiKhach = 1, CMND = "079201000123", DiaChi = "TP.HCM" } }
}).TruongLoi;
KiemTra("PT06 Gõ nhầm 2026 thành 0226 bị báo lỗi ở ô ngày", LoiNgayBatDau(new DateTime(226, 12, 29)) ?? "", "NgayBatDauThue");
KiemTra("PT06 Ngày cuối năm 1752 bị báo lỗi ở ô ngày", LoiNgayBatDau(new DateTime(1752, 12, 31)) ?? "", "NgayBatDauThue");
KiemTra("PT06 Ngày đầu năm 1753 lưu được", LoiNgayBatDau(new DateTime(1753, 1, 1)) ?? "", "");

// MK01-MK02: băm mật khẩu
var muoi = MatKhauHelper.TaoMuoi();
var hash = MatKhauHelper.Bam("matkhau123", muoi);
KiemTra("MK01 Độ dài muối/băm", (muoi.Length, hash.Length), (16, 32));
KiemTra("MK02 Đúng mật khẩu", MatKhauHelper.KiemTra("matkhau123", muoi, hash), true);
KiemTra("MK03 Sai mật khẩu", MatKhauHelper.KiemTra("matkhau124", muoi, hash), false);

// MK04: tài khoản demo le_tan / letan123 trong database/03_demo_data.sql
var muoiDemo = Enumerable.Range(1, 16).Select(i => (byte)i).ToArray();
KiemTra("MK04 Băm của tài khoản demo le_tan", Convert.ToHexString(MatKhauHelper.Bam("letan123", muoiDemo)),
    "48B91A946F71AAD89136C049BC3ADAAF6C0B840F2C2CDDD2C4A510211ED2F990");

Console.WriteLine($"\nTổng: {dat} đạt, {truot} trượt.");
return truot == 0 ? 0 : 1;
