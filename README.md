# QLKS – Website quản lý khách sạn (SE104 – Nhóm 14)

Website làm bằng ASP.NET Core MVC (.NET 8) và SQL Server, theo **Chương 3 – Thiết kế hệ thống** của báo cáo Stage 2. Các điểm khác chính so với báo cáo ghi ở mục 8.
Tên bảng, tên lớp, tên phương thức giữ nguyên như báo cáo. **Không tự đổi tên.**

## 1. Hiện trạng

| Phần | Trạng thái |
|---|---|
| `database/01_schema.sql` | Đủ 15 bảng, 17 khóa ngoại, UNIQUE, CHECK, chỉ mục có điều kiện `UX_PHIEUTHUE_PhongDangThue`, 4 chỉ mục (mục 3.2.4–3.2.5) |
| `database/02_seed.sql` | 3 loại phòng, 2 loại khách, 4 tham số, 2 vai trò, 20 chức năng, 30 dòng phân quyền (Bảng 3.41–3.43) |
| `database/03_demo_data.sql` | Dữ liệu mẫu cho buổi demo: 7 phòng, 1 phiếu phòng 101 (lập hóa đơn ngay trong ngày chạy script thì ra 562.500 đồng), tài khoản Lễ tân `le_tan` / `letan123` |
| `QLKS.DTO` | Đủ 12 file DTO và `KetQua` |
| `QLKS.DAL` | `DataProvider` và đủ 10 lớp `XxxDAL`, các hàm đều đã viết xong |
| `QLKS.BUS` | Đủ 8 lớp `XxxBUS` theo Bảng 3.46–3.53 (`TinhTienBUS` đã kiểm thử 562.500 / 732.500), thêm `MatKhauHelper`, `ExcelExporter` và `SoTienBangChu` (đọc số tiền bằng chữ trên hóa đơn) |
| `QLKS.Web` | Đủ 15 màn hình MH01–MH15 của báo cáo, thêm MH16 Danh sách hóa đơn và MH17 Hóa đơn (xem lại, in). Trang chủ là sơ đồ phòng. Có menu theo quyền, trang cài đặt lần đầu, `[CanQuyen("UCxx")]` |
| `tests/QLKS.KiemThu` | 44 ca kiểm thử tính tiền, đọc số tiền bằng chữ, số giấy tờ của khách, ngày thuê, chia trang và mật khẩu, chạy không cần CSDL |

## 2. Cài đặt lần đầu (mỗi người làm một lần)

1. Cài **Visual Studio 2022** (chọn workload *ASP.NET and web development*), **SQL Server Express** và **SSMS**.
2. Clone repo, mở `QLKS.sln`. Visual Studio tự tải hai gói `Microsoft.Data.SqlClient` và `ClosedXML`.
3. Trong SSMS, mở và chạy lần lượt `database/01_schema.sql` rồi `database/02_seed.sql`.
4. Nếu SQL Server không tên là `localhost\SQLEXPRESS`, sửa `ConnectionStrings:QLKS` trong `src/QLKS.Web/appsettings.json`.
5. Chọn `QLKS.Web` làm Startup Project, nhấn **F5**. Lần đầu website mở trang **Cài đặt lần đầu** để tạo tài khoản Quản lý.
6. (Chỉ khi chuẩn bị demo) chạy `database/03_demo_data.sql`.
7. Muốn hóa đơn in tên, địa chỉ, điện thoại khách sạn thì điền mục `KhachSan` trong `src/QLKS.Web/appsettings.json`. Dòng nào để trống thì hóa đơn không in dòng đó.

Kiểm thử không cần CSDL: `dotnet run --project tests/QLKS.KiemThu` → phải ra `44 đạt, 0 trượt`.

## 3. Cấu trúc thư mục

```
QLKS.sln
database/              01_schema.sql, 02_seed.sql, 03_demo_data.sql  (chỉ Tiến sửa)
src/QLKS.DTO/          12 file DTO + KetQua
src/QLKS.DAL/          DataProvider + 10 lớp XxxDAL (SQL có tham số)
src/QLKS.BUS/          8 lớp XxxBUS + TienIch/ (PhienLamViec, MatKhauHelper, ExcelExporter, SoTienBangChu)
src/QLKS.Web/          Controllers/, Views/, Models/, ViewComponents/ (menu),
                       HaTang/ (phân quyền, phiên đăng nhập, danh mục màn hình, lưu rồi đăng xuất),
                       wwwroot/ (css/site.css, js/)
tests/QLKS.KiemThu/    kiểm thử không cần CSDL
```

Quy tắc "thang máy": `Views → Controllers → BUS → DAL → SQL Server`. Controller **không** gọi DAL, View **không** chứa xử lý.

## 4. Ai làm file nào

Cả 17 màn hình đã làm xong. Bảng dưới ghi phần nào của ai, để khi cần sửa hoặc hỏi thì tìm đúng người.

| Người | Gói | Màn hình | File phụ trách |
|---|---|---|---|
| Ngô Minh Tuấn | A | MH01, MH02, ghép nhánh | Rà PR, `DataProvider`, `TinhTienBUS`, `HomeController` + Views (sơ đồ phòng), phần đăng nhập, phân quyền và cài đặt lần đầu |
| Đặng Quang Vinh | B | MH03, MH04, MH09 | `PhongDAL`, `PhongBUS`, `HoaDonDAL.TongHopDoanhThu`, `BaoCaoBUS`, `ExcelExporter`, `PhongController`, `BaoCaoController` + Views |
| Lê Anh Tiến | C | MH10–MH12 | `database/*.sql`, `LoaiPhongDAL`, `LoaiKhachDAL`, `ThamSoDAL.CapNhatGiaTri`, `LichSuDAL.GhiLichSuQuyDinh`, `QuyDinhBUS`, `QuyDinhController` + Views |
| Lê Huỳnh Thanh Phương | D | MH05, MH06, MH07 | `PhieuThueDAL` (trừ hai hàm của Quân ở dòng dưới), `KhachLuuTruDAL`, `LichSuDAL.GhiLichSuPhieu/LayLichSuPhieu`, `PhieuThueBUS`, `PhieuThueController` + Views |
| Trần Đăng Quân | E | MH08, MH13–MH17 | `PhieuThueDAL.CapNhatTrangThaiNhieu/LayDuLieuTinhTien`, `HoaDonDAL` (trừ `TongHopDoanhThu` của Vinh), `HoaDonBUS`, `SoTienBangChu`, `TaiKhoanDAL/BUS` (phần quản lý tài khoản), `HoaDonController`, `TaiKhoanController`, `_ThongBao.cshtml` + Views |

## 5. Mẫu viết một phương thức ghi ở BUS (trình tự 7 bước, mục 3.1.5)

```csharp
public KetQua TenPhuongThuc(XxxDTO dto)
{
    if (!_quyen.KiemTraQuyen("UCxx")) return KetQua.Loi("Không có quyền thực hiện chức năng.");   // (1)
    if (string.IsNullOrWhiteSpace(dto.Ten)) return KetQua.Loi("Tên không được để trống.", "Ten");   // (2)
    try
    {
        using var tx = DataProvider.MoGiaoDich();                                                     // (3)
        int n = _dal.CapNhatCoDieuKien(..., tx);                                                      // (4)
        if (n == 0) return KetQua.Loi("Dữ liệu vừa bị người khác thay đổi, vui lòng tải lại.");       //     tự ROLLBACK
        _lichSu.Ghi...(..., _phien.MaTaiKhoan, tx);                                                   // (5)
        tx.Commit();                                                                                  // (6)
        return KetQua.Dung(maMoi);                                                                    // (7)
    }
    catch (System.Data.Common.DbException)
    {
        return KetQua.Loi("Không lưu được, dữ liệu chưa thay đổi.");
    }
}
```

Tham số SQL truyền bằng đối tượng ẩn danh, **không bao giờ cộng chuỗi**:

```csharp
DataProvider.ExecuteQuery("SELECT * FROM PHONG WHERE TenPhong LIKE '%' + @ten + '%'", new { ten });
```

## 6. Mẫu một màn hình (controller + view)

Rút gọn từ `PhongController`, code thật có thêm phần bắt lỗi, dữ liệu cho bộ lọc và nút Lập phiếu.

```csharp
[HttpGet, CanQuyen("UC03")]
public IActionResult TraCuu(string? tenPhong, int? maLoaiPhong, byte? tinhTrang)
{
    var bus = new PhongBUS(User.LayPhien());
    return View(bus.TraCuu(tenPhong, maLoaiPhong, tinhTrang));   // Views/Phong/TraCuu.cshtml
}

[HttpPost, ValidateAntiForgeryToken, CanQuyen("UC01")]
public IActionResult DanhMuc(PhongDTO p)
{
    var bus = new PhongBUS(User.LayPhien());
    var kq = bus.ThemPhong(p);
    if (kq.ThanhCong)
    {
        TempData["ThongBao"] = kq.ThongBao;                     // MH15 hiển thị
        TempData["LoaiThongBao"] = "thanhcong";
        return RedirectToAction(nameof(DanhMuc));
    }
    ViewBag.Loi = kq.ThongBao;                                  // lỗi thì ở lại trang, giữ dữ liệu đã nhập
    ViewBag.TruongLoi = kq.TruongLoi;
    ViewBag.PhongMoi = p;
    ViewBag.LoaiPhong = bus.LayDanhSachLoaiPhongApDung();
    return View(bus.LayDanhMucPhong());                         // Views/Phong/DanhMuc.cshtml
}
```

Lớp CSS dùng chung (theo quy ước 3.4.3): `btn btn-chinh`, `btn btn-phu`, `bat-buoc` cho dấu (\*), `table bang-du-lieu`, `so` cho cột tiền canh phải, `cot-stt`, `tt-trong`, `tt-dathue`. Số tiền: `@x.ToString("N0") đồng` → 562.500 đồng.

## 7. Quy tắc Git (bản đầy đủ: tài liệu "Phân công & quy ước teamwork" của nhóm)

- `main` chỉ nhận code qua Pull Request. Một người rà chéo duyệt, Tuấn bấm Merge.
- Nhánh theo màn hình: `feature/mh05-phieu-thue`. Sửa lỗi: `fix/mh08-lam-tron`.
- Commit: `[MH05] Them kiem tra so khach toi da`. Mỗi commit là một việc nhỏ, build được.
- Sáng nào cũng `git pull origin main` trước khi code, rồi `git merge main` vào nhánh của mình.
- **File chung** (`DataProvider`, DTO, `_Layout.cshtml`, `site.css`, `database/*.sql`): báo nhóm trước khi sửa, để chủ file sửa giúp.
- Trước khi tạo PR: build không lỗi, chạy thử trang của mình với dữ liệu mẫu, không để lại `TODO`.
- Sau 21:00 ngày 6: chỉ sửa lỗi, không thêm chức năng.

## 8. Khác biệt so với báo cáo

Ba dòng cuối bảng là phần làm thêm, các dòng còn lại do chuyển từ WinForms sang web.

| Báo cáo (WinForms) | Bản web | Lý do |
|---|---|---|
| Form `frmXxx` | Controller + View | GUI chuyển sang web, BUS/DAL/DTO giữ nguyên |
| `PhienLamViec` là lớp tĩnh | Tạo mỗi yêu cầu từ cookie đăng nhập, truyền vào constructor BUS | Web có nhiều người dùng cùng lúc |
| `DataProvider.MoGiaoDich(): SqlTransaction` | Trả `GiaoDich` (bọc `DbTransaction`, tự ROLLBACK nếu chưa Commit) | Đơn giản hóa và an toàn hơn khi quên ROLLBACK |
| Công cụ cài đặt tạo Quản lý đầu tiên | Trang `/CaiDat`, chỉ mở khi chưa có tài khoản | Cùng quy tắc: không có mật khẩu mặc định |
| `ExcelExporter` ghi ra đường dẫn | Trả mảng byte để trình duyệt tải xuống | Web không chọn thư mục trên máy người dùng |
| Chọn Thoát hoặc đóng ứng dụng thì kiểm tra dữ liệu chưa lưu (Bảng 3.59) | Không có nút Thoát. Bấm Đăng xuất khi còn dữ liệu chưa lưu thì hỏi Lưu / Bỏ thay đổi / Hủy; đóng thẻ trình duyệt thì không hỏi | Khi đóng thẻ, trình duyệt chỉ cho hiện câu hỏi có sẵn của nó, không hiện được hộp ba nút này |
| Một nút Lập phiếu cho phòng đang chọn trên lưới (Bảng 3.62) | Mỗi dòng phòng có nút Lập phiếu riêng | Bảng trên web không có sẵn dòng đang chọn như `DataGridView` |
| Màn hình chính có menu và bốn nút lối tắt (Bảng 3.58) | Trang chủ là sơ đồ phòng, vẫn giữ menu; lập phiếu, thanh toán và xem phiếu ngay trên ô phòng | Bốn nút cũ trùng với menu, sơ đồ cho thấy ngay phòng nào trống, phòng nào có khách |
| 15 màn hình (Bảng 3.55), lập hóa đơn xong chỉ hiện số hóa đơn (Bảng 3.71) | 17 màn hình, thêm MH16 Danh sách hóa đơn và MH17 Hóa đơn. Lập xong thì mở luôn hóa đơn | Cần chỗ tìm, xem lại và in hóa đơn đã lập |
| Danh sách phiếu thuê chưa có phần chia trang (Bảng 3.66) | Mỗi trang 50 phiếu | Có nhiều phiếu thì trang vẫn mở nhanh |

Khi viết Chương 4, ghi rõ: kiến trúc 3 lớp giữ nguyên, tầng GUI được hiện thực bằng ASP.NET Core MVC.
