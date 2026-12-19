
using System.Text;
using System.Xml.Linq;
using System.Net.Http.Json;
using System.Text.Json;
using VeriLimani.Panel.Models;

namespace VeriLimani.Panel.Services
{
    public class SolidCpApiService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        // Yapılandırma ve HTTP istemcisini servise aktarır.
        public SolidCpApiService(
            IConfiguration configuration,
            HttpClient httpClient)
        {
            _configuration = configuration;
            _httpClient = httpClient;
        }

        // SolidCP kullanıcı bilgilerini SOAP servisine göndererek doğrular.
        public async Task<(bool Success, string Message)> TestConnectionAsync()
        {
            try
            {
                // SolidCP bağlantı bilgilerini User Secrets üzerinden alır.
                var apiUrl = _configuration["SolidCP:ApiUrl"];
                var username = _configuration["SolidCP:Username"];
                var password = _configuration["SolidCP:Password"];

                if (string.IsNullOrWhiteSpace(apiUrl) ||
                    string.IsNullOrWhiteSpace(username) ||
                    string.IsNullOrWhiteSpace(password))
                {
                    return (false, "SolidCP bağlantı ayarları eksik.");
                }

                // SOAP isteğinin XML gövdesini oluşturur.
                var soapXml = $"""
                    <?xml version="1.0" encoding="utf-8"?>
                    <soap:Envelope xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
                                   xmlns:xsd="http://www.w3.org/2001/XMLSchema"
                                   xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
                      <soap:Body>
                        <AuthenticateUser xmlns="http://smbsaas/solidcp/enterpriseserver">
                          <username>{System.Security.SecurityElement.Escape(username)}</username>
                          <password>{System.Security.SecurityElement.Escape(password)}</password>
                          <ip>10.212.135.200</ip>
                        </AuthenticateUser>
                      </soap:Body>
                    </soap:Envelope>
                    """;

                // SolidCP kimlik doğrulama servisine POST isteği hazırlar.
                using var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    $"{apiUrl.TrimEnd('/')}/esAuthentication.asmx");

                request.Content = new StringContent(
                    soapXml,
                    Encoding.UTF8,
                    "text/xml");

                // SOAP 1.1 işlem adresini gönderir.
                request.Headers.Add(
                    "SOAPAction",
                    "\"http://smbsaas/solidcp/enterpriseserver/AuthenticateUser\"");

                // SOAP isteğini SolidCP sunucusuna gönderir.
                using var response = await _httpClient.SendAsync(request);

                var responseXml = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return (false,
                        $"SolidCP HTTP hatası: {(int)response.StatusCode}\nSunucu yanıtı: {responseXml}");
                }

                // SOAP yanıtını XML olarak okur.
                var document = XDocument.Parse(responseXml);

                var result = document
                    .Descendants()
                    .FirstOrDefault(x => x.Name.LocalName == "AuthenticateUserResult")
                    ?.Value;

                if (result == "0")
                {
                    return (true, "SolidCP kimlik doğrulaması başarılı.");
                }

                if (result == "-110")
                {
                    return (false, "SolidCP kullanıcı adı veya şifresi hatalı.");
                }

                return (false,
                    $"SolidCP yanıt kodu: {result ?? "Yanıt bulunamadı"}");
            }
            catch (Exception ex)
            {
                return (false, $"SolidCP bağlantı hatası: {ex.Message}");
            }
        }

        // SolidCP Bridge üzerinden kullanıcı listesini getirir.
        public async Task<List<SolidCpUser>> GetUsersAsync()
        {
            // Bridge adresini yapılandırmadan okur.
            var bridgeUrl = _configuration["SolidCP:BridgeUrl"];

            if (string.IsNullOrWhiteSpace(bridgeUrl))
            {
                throw new InvalidOperationException(
                    "SolidCP Bridge adresi yapılandırılmamış.");
            }

            // Bridge API adresini oluşturur.
            var requestUrl = $"{bridgeUrl.TrimEnd('/')}/api/solidcp/users";

            // API'den kullanıcı listesini JSON formatında ister.
            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                requestUrl);

            request.Headers.Accept.ParseAdd("application/json");

            using var response = await _httpClient.SendAsync(request);

            // HTTP hatalarını kontrol eder.
            response.EnsureSuccessStatusCode();

            // API yanıtını metin olarak okur.
            var responseContent = await response.Content.ReadAsStringAsync();

            // Bridge şu anda XML döndürdüğü için XML yanıtını işler.
            if (response.Content.Headers.ContentType?.MediaType == "application/xml" ||
                response.Content.Headers.ContentType?.MediaType == "text/xml")
            {
                var document = XDocument.Parse(responseContent);

                // XML içerisindeki kullanıcı düğümlerini modele dönüştürür.
                return document
                    .Descendants()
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
                    })
                    .ToList();
            }

            // JSON yanıtı gelirse doğrudan modele dönüştürür.
            return JsonSerializer.Deserialize<List<SolidCpUser>>(
                responseContent,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<SolidCpUser>();
        }

        // XML alanlarını güvenli şekilde metne dönüştürür.
        private static string ReadString(XElement element, string name)
        {
            return element.Elements()
                .FirstOrDefault(x => x.Name.LocalName == name)?.Value
                ?? string.Empty;
        }

        // XML alanlarını güvenli şekilde tam sayıya dönüştürür.
        private static int ReadInt(XElement element, string name)
        {
            var value = ReadString(element, name);

            return int.TryParse(value, out int result) ? result : 0;
        }
    }
}
