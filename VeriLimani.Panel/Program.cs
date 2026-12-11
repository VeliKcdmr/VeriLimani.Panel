
using Microsoft.EntityFrameworkCore;
using VeriLimani.Panel.Data;

var builder = WebApplication.CreateBuilder(args);

// MVC servislerini uygulamaya ekliyoruz
builder.Services.AddControllersWithViews();

// Veritabanı bağlantı kontrol servisini kaydediyoruz
builder.Services.AddScoped<DatabaseConnectionCheck>();

// SQL Server veritabanı bağlantısını yapılandırıyoruz
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Uygulamayı oluşturuyoruz
var app = builder.Build();

// HTTP isteklerinin işlenmesi için gerekli ayarlar
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// wwwroot klasöründeki CSS, JavaScript ve görselleri sunuyoruz
app.UseStaticFiles();

// HTTPS yönlendirmesini etkinleştiriyoruz
app.UseHttpsRedirection();

// İstek yönlendirme sistemini etkinleştiriyoruz
app.UseRouting();

// Yetkilendirme sistemini etkinleştiriyoruz
app.UseAuthorization();

// MVC varsayılan yönlendirme ayarı
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// Uygulamayı başlatıyoruz
app.Run();
