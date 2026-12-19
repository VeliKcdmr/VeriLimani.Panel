# VeriLimani.Panel dağıtım ve ilk kurulum

Bu belge, uygulamanın veritabanı migration'larını, ilk sistem rollerini, ilk yönetici hesabını ve dış servis bağlantılarını hazırlamak için izlenecek yolu açıklar.

## Ön koşullar

- Sunucuda hedef framework ile uyumlu .NET 11 Runtime bulunmalıdır.
- SQL Server veritabanı oluşturulmuş ve uygulamanın kullanacağı hesaba gerekli yetkiler verilmiş olmalıdır.
- Gerçek bağlantı, API anahtarı ve yönetici parolaları kaynak koduna veya Git deposuna yazılmamalıdır.
- Production ortamında ASPNETCORE_ENVIRONMENT=Production kullanılmalıdır.
- Proje dosyasında UserSecretsId zaten tanımlıdır; yeniden başlatmaya gerek yoktur.

## Yapılandırma

Aşağıdaki anahtarlar güvenli ortam değişkenleri veya Secret Manager üzerinden sağlanmalıdır:

| Yapılandırma anahtarı | Amaç |
|---|---|
| ConnectionStrings:DefaultConnection | SQL Server bağlantısı |
| AdminAccount:Email | İlk yönetici hesabının e-posta adresi |
| AdminAccount:Password | İlk yönetici hesabının başlangıç parolası |
| SolidCP:BridgeUrl | SolidCP Bridge'in HTTPS adresi |
| SolidCP:BridgeApiKey | Bridge API'si için paylaşılan gizli anahtar |
| SolidCP:ApiUrl | SolidCP Enterprise Server SOAP adresi |
| SolidCP:Username | SolidCP API kullanıcı adı |
| SolidCP:Password | SolidCP API parolası |

Ortam değişkenlerinde çift alt çizgi kullanılır:

- ConnectionStrings__DefaultConnection
- AdminAccount__Email
- AdminAccount__Password
- SolidCP__BridgeUrl
- SolidCP__BridgeApiKey
- SolidCP__ApiUrl
- SolidCP__Username
- SolidCP__Password

Development ortamında proje klasöründe aşağıdaki komutlar kullanılabilir. Gerçek değerleri terminale yazarken ekran paylaşımına veya kayda girmediğinden emin olun:

~~~powershell
# SQL Server bağlantısını güvenli yerel Secret Manager'a kaydeder.
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<SQL_SERVER_CONNECTION_STRING>"

# İlk yönetici e-posta adresini kaydeder.
dotnet user-secrets set "AdminAccount:Email" "<ADMIN_EMAIL>"

# İlk yönetici parolasını kaydeder.
dotnet user-secrets set "AdminAccount:Password" "<STRONG_INITIAL_PASSWORD>"

# Bridge'in HTTPS adresini kaydeder.
dotnet user-secrets set "SolidCP:BridgeUrl" "<BRIDGE_HTTPS_URL>"

# Bridge ile Panel arasında kullanılacak aynı gizli anahtarı kaydeder.
dotnet user-secrets set "SolidCP:BridgeApiKey" "<LONG_RANDOM_SECRET>"

# SolidCP SOAP bağlantı bilgilerini kaydeder.
dotnet user-secrets set "SolidCP:ApiUrl" "<SOLIDCP_ENTERPRISE_SERVER_URL>"
dotnet user-secrets set "SolidCP:Username" "<SOLIDCP_API_USERNAME>"
dotnet user-secrets set "SolidCP:Password" "<SOLIDCP_API_PASSWORD>"
~~~

Bridge tarafında aynı API anahtarı IIS sunucusunun `SOLIDCP_BRIDGE_API_KEY`, SolidCP parolası ise `SOLIDCP_API_PASSWORD` ortam değişkenlerinde tanımlanmalıdır. Ayrıntılar için [SolidCP Bridge güvenli kurulum belgesine](https://github.com/VeliKcdmr/SolidCpBridge/blob/master/docs/security-deployment.md) bakın.

## Veritabanı migration dağıtımı

Uygulama başlangıcında veritabanı şeması otomatik değiştirilmez. Production dağıtımında kontrollü migration uygulanmalıdır.

Solution kök dizininden:

~~~powershell
# Migration listesini kontrol eder.
dotnet ef migrations list --project VeriLimani.Panel/VeriLimani.Panel.csproj --startup-project VeriLimani.Panel/VeriLimani.Panel.csproj

# Veritabanı yedeği alındıktan ve hedef bağlantı doğrulandıktan sonra migration'ları uygular.
dotnet ef database update --project VeriLimani.Panel/VeriLimani.Panel.csproj --startup-project VeriLimani.Panel/VeriLimani.Panel.csproj
~~~

Production dağıtımında aynı komut, güvenli deployment ortamında tanımlanmış bağlantı değişkenleriyle çalıştırılmalıdır. Migration komutunu uygulamanın normal çalışma hesabından ayrı, kontrollü bir dağıtım adımı olarak yürütün.

## İlk yönetici ve roller

- Uygulama gerçekten başlatıldığında AdminBootstrapHostedService, tanımlı sistem rollerini ve ilk yönetici hesabını kontrol eder.
- Bu işlem Development ve Production ortamlarında çalışır.
- İlk yönetici hesabı AdminAccount:Email ve AdminAccount:Password ayarlarıyla oluşturulur.
- Aynı e-posta adresine sahip yönetici hesabı zaten varsa yeniden oluşturulmaz; başlangıç parolası mevcut hesabın parolasını değiştirmez.
- Yapılandırma eksikse veya rol/yönetici oluşturma başarısız olursa uygulama başlangıcı başarısız olur. Böylece yönetim erişimi eksik bir sistem sessizce hizmete alınmaz.
- Birden fazla uygulama örneği aynı veritabanına bağlanıyorsa ilk kurulum sırasında yalnızca tek örneği başlatın. Diğer örnekleri, ilk örneğin başlangıç hazırlığı başarıyla tamamlandıktan sonra devreye alın.

## Dağıtım kontrol listesi

1. SQL Server veritabanının ve uygulama bağlantı hesabının hazır olduğunu doğrulayın.
2. Production secret değerlerini güvenli ortam değişkenlerine tanımlayın.
3. Veritabanının yedeğini alın.
4. Migration listesini kontrol edin ve migration'ları uygulayın.
5. Uygulamayı tek örnek olarak başlatın; başlangıç loglarında rol/yönetici hazırlığının tamamlandığını doğrulayın.
6. İlk yönetici hesabıyla giriş yapın ve erişimi kontrol edin.
7. SolidCP Bridge üzerinde API anahtarı ve SolidCP parola ortam değişkenlerini tanımlayın; IIS uygulama havuzunu yeniden başlatın.
8. Panel ile Bridge arasındaki HTTPS bağlantısını ve API anahtarı doğrulamasını test edin.
9. Diğer uygulama örneklerini devreye alın.

> Not: Bu süreç migration'ları otomatik uygulamaz. İlk yönetici hesabı oluşturulduktan sonra başlangıç parolasının güvenli bir parola ile değiştirilmesi gerekir. Parola sıfırlama/davet akışı ayrı bir geliştirme kapsamıdır.
