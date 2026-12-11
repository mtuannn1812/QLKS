# QLKS – Website quản lý khách sạn (SE104 – Nhóm 14)

Khung dự án cho bản demo web, dựng đúng theo **Chương 3 – Thiết kế hệ thống** của báo cáo Stage 2.
Tên bảng, tên lớp, tên phương thức giữ nguyên như báo cáo. **Không tự đổi tên.**

## 1. Đã có sẵn gì

| Phần | Trạng thái |
|---|---|
| `database/01_schema.sql` | Đủ 15 bảng, 17 khóa ngoại, UNIQUE, CHECK, chỉ mục có điều kiện `UX_PHIEUTHUE_PhongDangThue`, 4 chỉ mục (mục 3.2.4–3.2.5) |
| `database/02_seed.sql` | 3 loại phòng, 2 loại khách, 4 tham số, 2 vai trò, 20 chức năng, 30 dòng phân quyền (Bảng 3.41–3.43) |
| `database/03_demo_data.sql` | Dữ liệu mẫu cho buổi demo: 7 phòng, 1 phiếu phòng 101 để ra hóa đơn 562.500 đồng, tài khoản Lễ tân `le_tan` / `letan123` |
| `QLKS.DTO` | Đủ 11 lớp DTO và `KetQua` |
| `QLKS.DAL` | `DataProvider` + phần đăng nhập, phân quyền, tham số. Các hàm còn lại có sẵn chữ ký, đang `throw NotImplementedException("TODO [tên người] ...")` |
| `QLKS.BUS` | Làm xong: `PhanQuyenBUS`, `TinhTienBUS` (đã kiểm thử 562.500 / 732.500), `MatKhauHelper`, `TaiKhoanBUS.DangNhap`. Các lớp khác có sẵn chữ ký theo Bảng 3.46–3.53 |
| `QLKS.Web` | MH01 Đăng nhập, MH02 Màn hình chính, menu theo quyền, trang cài đặt lần đầu, `[CanQuyen("UCxx")]`. 13 màn hình còn lại đang hiện trang "Đang xây dựng" có ghi người phụ trách |
| `tests/QLKS.KiemThu` | 12 ca kiểm thử tính tiền và mật khẩu, chạy không cần CSDL |

## 2. Cài đặt lần đầu (mỗi người làm một lần)

1. Cài **Visual Studio 2022** (chọn workload *ASP.NET and web development*), **SQL Server Express** và **SSMS**.
2. Clone repo, mở `QLKS.sln`. Visual Studio tự tải gói `Microsoft.Data.SqlClient`.
3. Trong SSMS, mở và chạy lần lượt `database/01_schema.sql` rồi `database/02_seed.sql`.
4. Nếu SQL Server không tên là `localhost\SQLEXPRESS`, sửa `ConnectionStrings:QLKS` trong `src/QLKS.Web/appsettings.json`.
5. Chọn `QLKS.Web` làm Startup Project, nhấn **F5**. Lần đầu website mở trang **Cài đặt lần đầu** để tạo tài khoản Quản lý.
6. (Chỉ khi chuẩn bị demo) chạy `database/03_demo_data.sql`.

Kiểm thử tính tiền: `dotnet run --project tests/QLKS.KiemThu` → phải ra `12 đạt, 0 trượt`.

## 3. Cấu trúc thư mục

```
QLKS.sln
database/              01_schema.sql, 02_seed.sql, 03_demo_data.sql  (chỉ Tiến sửa)
src/QLKS.DTO/          11 lớp DTO + KetQua
src/QLKS.DAL/          DataProvider + 10 lớp XxxDAL (SQL có tham số)
src/QLKS.BUS/          8 lớp XxxBUS + TienIch/ (PhienLamViec, MatKhauHelper, ExcelExporter)
src/QLKS.Web/          Controllers/, Views/, HaTang/ (phân quyền, danh mục màn hình), wwwroot/css/site.css
tests/QLKS.KiemThu/    kiểm thử không cần CSDL
```

Quy tắc "thang máy": `Views → Controllers → BUS → DAL → SQL Server`. Controller **không** gọi DAL, View **không** chứa xử lý.

## 4. Ai làm file nào

Tìm việc của mình: trong Visual Studio mở **View → Task List**, hoặc tìm chuỗi `TODO [Tên]`.

| Người | Gói | Màn hình | File cần làm |
|---|---|---|---|
| Ngô Minh Tuấn | A | MH01, MH02 (xong), ghép nhánh | Rà PR, hỗ trợ `DataProvider`, `TinhTienBUS` |
| Đặng Quang Vinh | B | MH03, MH04, MH09 | `PhongDAL`, `PhongBUS`, `HoaDonDAL.TongHopDoanhThu`, `BaoCaoBUS`, `PhongController`, `BaoCaoController` + Views |
| Lê Anh Tiến | C | MH10–MH12 | `database/*.sql`, `LoaiPhongDAL`, `LoaiKhachDAL`, `ThamSoDAL.CapNhatGiaTri`, `LichSuDAL.GhiLichSuQuyDinh`, `QuyDinhBUS`, `QuyDinhController` + Views |
| Lê Huỳnh Thanh Phương | D | MH05, MH06, MH07 | `PhieuThueDAL` (4 hàm đầu), `KhachLuuTruDAL`, `LichSuDAL.GhiLichSuPhieu/LayLichSuPhieu`, `PhieuThueBUS`, `PhieuThueController` + Views |
| Trần Đăng Quân | E | MH08, MH13–MH15 | `PhieuThueDAL.CapNhatTrangThaiNhieu/LayDuLieuTinhTien`, `HoaDonDAL.Them/ThemChiTiet`, `HoaDonBUS`, `TaiKhoanDAL/BUS` (phần TODO), `HoaDonController`, `TaiKhoanController`, `_ThongBao.cshtml` + Views |

Các hàm người khác cần gọi sớm, **làm xong trong ngày 2–3**: `LoaiPhongDAL.LayDangApDung`, `LoaiKhachDAL.LayDangApDung` (Tiến), `PhongDAL.LayPhongTrong`, `PhongDAL.CapNhatTinhTrang` (Vinh).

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
    var kq = new PhongBUS(User.LayPhien()).ThemPhong(p);
    TempData["ThongBao"] = kq.ThongBao;                         // MH15 hiển thị
    TempData["LoaiThongBao"] = kq.ThanhCong ? "thanhcong" : "loi";
    return RedirectToAction(nameof(DanhMuc));
}
```

Lớp CSS dùng chung (theo quy ước 3.4.3): `btn btn-chinh`, `btn btn-phu`, `bat-buoc` cho dấu (\*), `table bang-du-lieu`, `so` cho cột tiền canh phải, `cot-stt`, `tt-trong`, `tt-dathue`. Số tiền: `@x.ToString("N0") đồng` → 562.500 đồng.

## 7. Quy tắc Git (bản đầy đủ: tài liệu "Phân công & quy ước teamwork" của nhóm)

- `main` chỉ nhận code qua Pull Request. Một người rà chéo duyệt, Tuấn bấm Merge.
- Nhánh theo màn hình: `feature/mh05-phieu-thue`. Sửa lỗi: `fix/mh08-lam-tron`.
- Commit: `[MH05] Them kiem tra so khach toi da`. Mỗi commit là một việc nhỏ, build được.
- Sáng nào cũng `git pull origin main` trước khi code, rồi `git merge main` vào nhánh của mình.
- **File chung** (`DataProvider`, DTO, `_Layout.cshtml`, `site.css`, `database/*.sql`): báo nhóm trước khi sửa, để chủ file sửa giúp.
- Trước khi tạo PR: build không lỗi, chạy thử trang của mình với dữ liệu mẫu, xoá hết `TODO [Tên]` của phần đã làm.
- Sau 21:00 ngày 6: chỉ sửa lỗi, không thêm chức năng.

## 8. Khác biệt so với báo cáo (do chuyển từ WinForms sang web)

| Báo cáo (WinForms) | Bản web | Lý do |
|---|---|---|
| Form `frmXxx` | Controller + View | GUI chuyển sang web, BUS/DAL/DTO giữ nguyên |
| `PhienLamViec` là lớp tĩnh | Tạo mỗi yêu cầu từ cookie đăng nhập, truyền vào constructor BUS | Web có nhiều người dùng cùng lúc |
| `DataProvider.MoGiaoDich(): SqlTransaction` | Trả `GiaoDich` (bọc `DbTransaction`, tự ROLLBACK nếu chưa Commit) | Đơn giản hóa và an toàn hơn khi quên ROLLBACK |
| Công cụ cài đặt tạo Quản lý đầu tiên | Trang `/CaiDat`, chỉ mở khi chưa có tài khoản | Cùng quy tắc: không có mật khẩu mặc định |
| `ExcelExporter` ghi ra đường dẫn | Trả mảng byte để trình duyệt tải xuống | Web không chọn thư mục trên máy người dùng |

Khi viết Chương 4, ghi rõ: kiến trúc 3 lớp giữ nguyên, tầng GUI được hiện thực bằng ASP.NET Core MVC.
