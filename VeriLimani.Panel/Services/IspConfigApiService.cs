using System.Net.Http.Json;
using System.Text.Json;

namespace VeriLimani.Panel.Services
{
    // ISPConfig API bağlantısını güvenli ve kontrollü şekilde yönetir.
    public class IspConfigApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<IspConfigApiService> _logger;

        public IspConfigApiService(HttpClient httpClient, IConfiguration configuration, ILogger<IspConfigApiService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        // ISPConfig API bağlantısını test eder; teknik ayrıntıları kullanıcıya döndürmez.
        public async Task<(bool Success, string Message)> TestConnectionAsync()
        {
            try
            {
                // API erişim bilgilerini güvenli yapılandırmadan alıyoruz.
                var apiUrl = _configuration["IspConfig:ApiUrl"];
                var username = _configuration["IspConfig:Username"];
                var password = _configuration["IspConfig:Password"];

                if (string.IsNullOrWhiteSpace(apiUrl) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                    return (false, "ISPConfig API ayarları eksik.");

                // Login uç noktasına gönderilecek JSON verisini hazırlıyoruz.
                var requestData = new { username, password, client_login = false };
                using var response = await _httpClient.PostAsJsonAsync($"{apiUrl.TrimEnd('/')}/?login", requestData);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("ISPConfig bağlantı testi HTTP {StatusCode} koduyla başarısız oldu.", (int)response.StatusCode);
                    return (false, "ISPConfig sunucusuna erişilemedi veya sunucu isteği reddetti.");
                }

                // Yanıt gövdesini JSON olarak okuyoruz.
                await using var stream = await response.Content.ReadAsStreamAsync();
                using var json = await JsonDocument.ParseAsync(stream);

                if (!json.RootElement.TryGetProperty("code", out var code) || code.ValueKind != JsonValueKind.String)
                {
                    _logger.LogWarning("ISPConfig API beklenen yanıt biçimini döndürmedi.");
                    return (false, "ISPConfig API beklenmeyen bir yanıt döndürdü.");
                }

                if (string.Equals(code.GetString(), "ok", StringComparison.OrdinalIgnoreCase))
                    return (true, "ISPConfig API bağlantısı başarılı.");

                // API iç hata mesajını kullanıcıya göstermiyoruz.
                _logger.LogWarning("ISPConfig API kimlik doğrulama isteğini başarısız olarak yanıtladı.");
                return (false, "ISPConfig API kimlik doğrulaması başarısız oldu.");
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "ISPConfig bağlantı testi zaman aşımına uğradı.");
                return (false, "ISPConfig bağlantı isteği zaman aşımına uğradı.");
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "ISPConfig sunucusuna bağlantı kurulamadı.");
                return (false, "ISPConfig sunucusuna bağlantı kurulamadı.");
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "ISPConfig API geçersiz JSON yanıtı döndürdü.");
                return (false, "ISPConfig API geçersiz bir yanıt döndürdü.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ISPConfig bağlantı testi sırasında beklenmeyen hata oluştu.");
                return (false, "ISPConfig bağlantı testi tamamlanamadı.");
            }
        }
    }
}