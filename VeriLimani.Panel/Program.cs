
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeriLimani.Panel.Data;
using VeriLimani.Panel.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC servislerini uygulamaya ekliyoruz
builder.Services.AddControllersWithViews();

// SQL Server veritabanı bağlantısını yapılandırıyoruz
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// ASP.NET Core Identity kullanıcı ve rol sistemini ekliyoruz
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    // Parola güvenlik kuralları
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;

    // E-posta adresinin benzersiz olmasını sağlıyoruz
    options.User.RequireUniqueEmail = true;

    // Hesap kilitleme ayarları
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();
// Oturum açma ve yetki reddi yönlendirmelerini yapılandırıyoruz
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

// Veritabanı bağlantı kontrol servisini kaydediyoruz
builder.Services.AddScoped<DatabaseConnectionCheck>();
// ISPConfig API servisini HttpClient ile sisteme kaydeder.
builder.Services.AddHttpClient<IspConfigApiService>();
// SolidCP servisini de HttpClient ile uygulamaya kaydeder.
builder.Services.AddHttpClient<SolidCpApiService>();
// Otomatik müşteri numarası üretim servisini kaydediyoruz
builder.Services.AddScoped<CustomerNumberService>();
// Başlangıç rollerini oluşturacak servisi kaydediyoruz
builder.Services.AddScoped<RoleInitializer>();
// İlk yönetici hesabını oluşturacak servisi kaydediyoruz
builder.Services.AddScoped<AdminInitializer>();

// Uygulamayı oluşturuyoruz
var app = builder.Build();
// Geliştirme ortamında ilk yönetici hesabını oluşturuyoruz
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var adminInitializer = scope.ServiceProvider
            .GetRequiredService<AdminInitializer>();

        await adminInitializer.InitializeAsync();
    }
}

// HTTP isteklerinin işlenmesi için gerekli ayarlar
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Statik dosyaları sunuyoruz
app.UseStaticFiles();

// HTTPS yönlendirmesi
app.UseHttpsRedirection();

// İstek yönlendirmesi
app.UseRouting();

// Kimlik doğrulama ve yetkilendirme
app.UseAuthentication();
app.UseAuthorization();

// MVC varsayılan yönlendirme ayarı
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// Uygulamayı başlatıyoruz
app.Run();
