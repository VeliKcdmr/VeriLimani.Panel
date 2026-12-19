using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeriLimani.Panel.Data;
using VeriLimani.Panel.Infrastructure;
using VeriLimani.Panel.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC servislerini uygulamaya ekliyoruz.
builder.Services.AddControllersWithViews();

// SQL Server veritabanı bağlantısını yapılandırıyoruz.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// ASP.NET Core Identity kullanıcı ve rol sistemini ekliyoruz.
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    // Parola güvenlik kuralları.
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;

    // E-posta adresinin benzersiz olmasını sağlıyoruz.
    options.User.RequireUniqueEmail = true;

    // Hesap kilitleme ayarları.
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Oturum açma ve yetki reddi yönlendirmelerini yapılandırıyoruz.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";

    // Giriş yapmış ancak ilgili role sahip olmayan kullanıcıyı ayrı sayfaya yönlendiriyoruz.
    options.AccessDeniedPath = "/Account/AccessDenied";

    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

// Veritabanı ve entegrasyon servislerini kaydediyoruz.
builder.Services.AddScoped<DatabaseConnectionCheck>();
// ISPConfig isteklerinin sonsuza kadar beklememesi için zaman aşımı belirliyoruz.
builder.Services.AddHttpClient<IspConfigApiService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(20);
});
// SolidCP isteklerinin sonsuza kadar beklememesi için zaman aşımı belirliyoruz.
builder.Services.AddHttpClient<SolidCpApiService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(20);
});
builder.Services.AddScoped<CustomerNumberService>();

// Başlangıç rollerini ve ilk yönetici hesabını hazırlayan servisleri kaydediyoruz.
builder.Services.AddScoped<RoleInitializer>();
builder.Services.AddScoped<AdminInitializer>();

// Yönetici ve rol hazırlığını uygulama gerçekten başladığında çalıştırıyoruz.
// Böylece EF Core migration araçları tasarım zamanında veritabanına erişmeye çalışmaz.
builder.Services.AddHostedService<AdminBootstrapHostedService>();

var app = builder.Build();

// HTTP isteklerinin işlenmesi için gerekli ayarlar.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Statik dosyaları sunuyoruz.
app.UseStaticFiles();

// HTTPS yönlendirmesi.
app.UseHttpsRedirection();

// İstek yönlendirmesi.
app.UseRouting();

// Kimlik doğrulama ve yetkilendirme.
app.UseAuthentication();
app.UseAuthorization();

// MVC varsayılan yönlendirme ayarı.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// Uygulamayı başlatıyoruz.
app.Run();
