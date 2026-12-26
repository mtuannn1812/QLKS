using System.Data.Common;
using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.Authentication.Cookies;
using QLKS.BUS;
using QLKS.Web.HaTang;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(o => o.Filters.Add<DangXuatSauKhiLuuFilter>());
// Giữ nguyên chữ tiếng Việt trong HTML thay vì đổi thành &#x...;
builder.Services.AddSingleton(HtmlEncoder.Create(UnicodeRanges.All));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/DangNhap";
        o.AccessDeniedPath = "/Home/KhongCoQuyen";
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
        o.SlidingExpiration = true;
    });

// Định dạng Việt Nam: 562.500 đồng, 25,00%, dd/MM/yyyy (quy ước giao diện mục 3.4.3)
var vi = new CultureInfo("vi-VN");
CultureInfo.DefaultThreadCurrentCulture = vi;
CultureInfo.DefaultThreadCurrentUICulture = vi;

var app = builder.Build();

// Kết nối CSDL qua ADO.NET (Microsoft.Data.SqlClient). Chuỗi kết nối nằm trong appsettings.json.
try
{
    DbProviderFactories.RegisterFactory("Microsoft.Data.SqlClient",
        "Microsoft.Data.SqlClient.SqlClientFactory, Microsoft.Data.SqlClient");
    KhoiTaoHeThong.CauHinhKetNoi(
        builder.Configuration.GetConnectionString("QLKS") ?? throw new InvalidOperationException("Thiếu ConnectionStrings:QLKS"),
        DbProviderFactories.GetFactory("Microsoft.Data.SqlClient"));
}
catch (Exception ex)
{
    app.Logger.LogError(ex, "Không cấu hình được kết nối CSDL. Kiểm tra gói Microsoft.Data.SqlClient và appsettings.json.");
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Loi");
}
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
