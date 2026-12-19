using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using VeriLimani.Panel.Models;

namespace VeriLimani.Panel.Services
{
    // SolidCP SOAP ve Bridge API çağrılarını yönetir.
    public class SolidCpApiService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        private readonly ILogger<SolidCpApiService> _logger;

        public SolidCpApiService(IConfiguration configuration, HttpClient httpClient, ILogger<SolidCpApiService> logger)
        {
            _configuration = configuration;
            _httpClient = httpClient;
            _logger = logger;
        }

        // SolidCP kimlik doğrulama servisine bağlantıyı test eder.
        public async Task<(bool Success, string Message)> TestConnectionAsync()
        {
            try
            {
                // SolidCP erişim bilgilerini güvenli yapılandırmadan alıyoruz.
                var apiUrl = _configuration["SolidCP:ApiUrl"];
                var username = _configuration["SolidCP:Username"];
                var password = _configuration["SolidCP:Password"];

                if (string.IsNullOrWhiteSpace(apiUrl) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                    return (false, "SolidCP bağlantı ayarları eksik.");

                // SOAP isteğinin XML gövdesini oluşturuyoruz.
                var soapXml = "<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
                    "<soap:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" " +
                    "xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" " +
                    "xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\">" +
                    "<soap:Body><AuthenticateUser xmlns=\"http://smbsaas/solidcp/enterpriseserver\">" +
                    "<username>" + System.Security.SecurityElement.Escape(username) + "</username>" +
                    "<password>" + System.Security.SecurityElement.Escape(password) + "</password>" +
                    "<ip>10.212.135.200</ip>" +
                    "</AuthenticateUser></soap:Body></soap:Envelope>";

                // SOAP 1.1 isteğini oluşturuyoruz.
                using var request = new HttpRequestMessage(HttpMethod.Post, $"{apiUrl.TrimEnd('/')}/esAuthentication.asmx");
                request.Content = new StringContent(soapXml, Encoding.UTF8, "text/xml");
                request.Headers.Add("SOAPAction", "\"http://smbsaas/solidcp/enterpriseserver/AuthenticateUser\"");

                using var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("SolidCP bağlantı testi HTTP {StatusCode} koduyla başarısız oldu.", (int)response.StatusCode);
                    return (false, "SolidCP sunucusu isteği reddetti.");
                }

                // SOAP yanıtındaki kimlik doğrulama sonucunu okuyoruz.
                var responseXml = await response.Content.ReadAsStringAsync();
                var document = XDocument.Parse(responseXml);
                var result = document.Descendants()
                    .FirstOrDefault(x => x.Name.LocalName == "AuthenticateUserResult")?.Value;

                if (result == "0")
                    return (true, "SolidCP kimlik doğrulaması başarılı.");

                if (result == "-110")
                    return (false, "SolidCP kullanıcı adı veya şifresi hatalı.");

                _logger.LogWarning("SolidCP beklenmeyen kimlik doğrulama sonucu döndürdü: {ResultCode}", result ?? "null");
                return (false, "SolidCP beklenmeyen bir yanıt döndürdü.");
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "SolidCP bağlantı testi zaman aşımına uğradı.");
                return (false, "SolidCP bağlantı isteği zaman aşımına uğradı.");
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "SolidCP sunucusuna bağlantı kurulamadı.");
                return (false, "SolidCP sunucusuna bağlantı kurulamadı.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SolidCP bağlantı testi sırasında beklenmeyen hata oluştu.");
                return (false, "SolidCP bağlantı testi tamamlanamadı.");
            }
        }

        // SolidCP Bridge üzerinden API anahtarı doğrulanmış kullanıcı listesini getirir.
        public async Task<List<SolidCpUser>> GetUsersAsync()
        {
            try
            {
                // Bridge adresini ve gizli API anahtarını güvenli yapılandırmadan okuyoruz.
                var bridgeUrl = _configuration["SolidCP:BridgeUrl"];
                var bridgeApiKey = _configuration["SolidCP:BridgeApiKey"];

                if (string.IsNullOrWhiteSpace(bridgeUrl))
                    throw new InvalidOperationException("SolidCP Bridge adresi yapılandırılmamış.");

                // Anahtar yoksa kimlik doğrulamasız istek göndermeyiz.
                if (string.IsNullOrWhiteSpace(bridgeApiKey))
                    throw new InvalidOperationException("SolidCP Bridge API anahtarı yapılandırılmamış.");

                // Bridge API adresini oluşturup gerekli kimlik doğrulama başlığını ekliyoruz.
                var requestUrl = $"{bridgeUrl.TrimEnd('/')}/api/solidcp/users";
                using var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
                request.Headers.Accept.ParseAdd("application/json");
                request.Headers.Add("X-Bridge-Api-Key", bridgeApiKey);

                using var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    // API anahtarını veya Bridge'in döndürdüğü gövdeyi loglamıyoruz.
                    _logger.LogWarning("SolidCP Bridge HTTP {StatusCode} koduyla yanıt verdi.", (int)response.StatusCode);
                    throw new InvalidOperationException("SolidCP kullanıcı listesi şu anda alınamıyor.");
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                var mediaType = response.Content.Headers.ContentType?.MediaType;

                // Bridge XML döndürüyorsa kullanıcı düğümlerini modele dönüştürüyoruz.
                if (mediaType == "application/xml" || mediaType == "text/xml")
                {
                    var document = XDocument.Parse(responseContent);
                    return document.Descendants()
                        .Where(x => x.Name.LocalName == "SolidCpUser")
                        .Select(x => new SolidCpUser
                        {
                            UserId = ReadInt(x, "UserId"),
                            Username = ReadString(x, "Username"),
                            FirstName = ReadString(x, "FirstName"),
                            LastName = ReadString(x, "LastName"),
                            Email = ReadString(x, "Email"),
                            RoleId = ReadInt(x, "RoleId"),
                            StatusId = ReadInt(x, "StatusId"),
                            OwnerUsername = ReadString(x, "OwnerUsername"),
                            PackagesNumber = ReadInt(x, "PackagesNumber")
                        }).ToList();
                }

                // JSON yanıtını da destekliyoruz.
                if (mediaType == "application/json")
                {
                    return JsonSerializer.Deserialize<List<SolidCpUser>>(responseContent,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<SolidCpUser>();
                }

                _logger.LogWarning("SolidCP Bridge desteklenmeyen içerik türü döndürdü: {MediaType}", mediaType ?? "belirtilmemiş");
                throw new InvalidOperationException("SolidCP Bridge beklenmeyen bir yanıt biçimi döndürdü.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SolidCP kullanıcı listesi alınırken hata oluştu.");
                throw new InvalidOperationException("SolidCP kullanıcı listesi alınamadı. Lütfen daha sonra tekrar deneyin.", ex);
            }
        }

        // XML alanlarını güvenli şekilde metne dönüştürür.
        private static string ReadString(XElement element, string name)
        {
            return element.Elements().FirstOrDefault(x => x.Name.LocalName == name)?.Value ?? string.Empty;
        }

        // XML alanlarını güvenli şekilde tam sayıya dönüştürür.
        private static int ReadInt(XElement element, string name)
        {
            var value = ReadString(element, name);
            return int.TryParse(value, out int result) ? result : 0;
        }
    }
}