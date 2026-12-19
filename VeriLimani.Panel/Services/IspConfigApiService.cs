using System.Net.Http.Json;
using System.Text.Json;

namespace VeriLimani.Panel.Services
{
    public class IspConfigApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public IspConfigApiService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        // ISPConfig API bağlantısını test eder.
        public async Task<(bool Success, string Message)> TestConnectionAsync()
        {
            try
            {
                var apiUrl = _configuration["IspConfig:ApiUrl"];
                var username = _configuration["IspConfig:Username"];
                var password = _configuration["IspConfig:Password"];

                if (string.IsNullOrWhiteSpace(apiUrl) ||
                    string.IsNullOrWhiteSpace(username) ||
                    string.IsNullOrWhiteSpace(password))
                {
                    return (false, "ISPConfig API ayarları eksik.");
                }

                var requestUrl = $"{apiUrl}?login";

                var requestData = new
                {
                    username,
                    password,
                    client_login = false
                };

                var response = await _httpClient.PostAsJsonAsync(
                    requestUrl,
                    requestData
                );

                var responseContent = await response.Content.ReadAsStringAsync();

                using var json = JsonDocument.Parse(responseContent);

                var code = json.RootElement
                    .GetProperty("code")
                    .GetString();

                if (code == "ok")
                {
                    return (true, "ISPConfig API bağlantısı başarılı.");
                }

                var message = json.RootElement
                    .TryGetProperty("message", out var messageElement)
                    ? messageElement.GetString()
                    : "Bilinmeyen API hatası.";

                return (false, $"ISPConfig API hatası: {message}");
            }
            catch (Exception ex)
            {
                return (false, $"Bağlantı hatası: {ex.Message}");
            }
        }
    }
}
