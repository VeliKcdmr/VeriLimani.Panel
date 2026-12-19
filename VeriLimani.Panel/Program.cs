using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeriLimani.Panel.Data;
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
    options.AccessDeniedPath = "/Account/Login";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

// Veritabanı ve entegrasyon servislerini kaydediyoruz.
builder.Services.AddScoped<DatabaseConnectionCheck>();
builder.Services.AddHttpClient<IspConfigApiService>();
builder.Services.AddHttpClient<SolidCpApiService>();
builder.Services.AddScoped<CustomerNumberService>();

// Başlangıç rollerini ve ilk yönetici hesabını hazırlayan servisi kaydediyoruz.
builder.Services.AddScoped<RoleInitializer>();
builder.Services.AddScoped<AdminInitializer>();

var app = builder.Build();

// Her ortamda rollerin ve yapılandırılmış ilk yönetici hesabının hazır olmasını sağlıyoruz.
// Veritabanı migration'ları dağıtım sırasında önceden uygulanmış olmalıdır.
try
{
    using var scope = app.Services.CreateScope();

    var adminInitializer = scope.ServiceProvider
        .GetRequiredService<AdminInitializer>();

    await adminInitializer.InitializeAsync();
}
catch (Exception exception)
{
    // Başlangıç hatasını sunucu günlüklerine yazıyoruz; yapılandırma değerlerini yazdırmıyoruz.
    app.Logger.LogCritical(
        exception,
        "Uygulama başlangıç hazırlığı tamamlanamadı. Veritabanı migration'larını ve AdminAccount yapılandırmasını kontrol edin."
    );

    throw;
}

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
