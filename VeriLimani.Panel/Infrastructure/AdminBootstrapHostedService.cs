using VeriLimani.Panel.Services;

namespace VeriLimani.Panel.Infrastructure
{
    // Uygulama başlarken gerekli rollerin ve ilk yönetici hesabının hazırlanmasını sağlar.
    public class AdminBootstrapHostedService : IHostedService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<AdminBootstrapHostedService> _logger;

        public AdminBootstrapHostedService(
            IServiceScopeFactory scopeFactory,
            ILogger<AdminBootstrapHostedService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        // Uygulama trafiği kabul etmeden önce başlangıç hesaplarını hazırlar.
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var initializer = scope.ServiceProvider
                    .GetRequiredService<AdminInitializer>();

                await initializer.InitializeAsync();

                _logger.LogInformation(
                    "Sistem rolleri ve ilk yönetici hesabı kontrol edildi."
                );
            }
            catch (Exception exception)
            {
                // Başlangıç hatasını kaydediyoruz; hassas yapılandırma değerlerini loglamıyoruz.
                _logger.LogCritical(
                    exception,
                    "Sistem rolleri veya ilk yönetici hesabı hazırlanamadı. Migration ve AdminAccount ayarlarını kontrol edin."
                );

                // Hazırlık başarısızsa uygulamanın eksik yetki yapısıyla çalışmasına izin vermiyoruz.
                throw;
            }
        }

        // Bu servis uygulama kapanırken ek bir işlem yapmaz.
        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
