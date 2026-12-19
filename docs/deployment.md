# VeriLimani.Panel dağıtım ve ilk kurulum

Bu belge, uygulamanın veritabanı migration'larını, ilk sistem rollerini ve ilk yönetici hesabını hazırlamak için izlenecek yolu açıklar.

## Ön koşullar

- Sunucuda hedef framework ile uyumlu .NET 11 Runtime bulunmalıdır.
- SQL Server veritabanı oluşturulmuş ve uygulamanın kullanacağı hesaba gerekli yetkiler verilmiş olmalıdır.
- Gerçek bağlantı ve yönetici parolaları kaynak koduna veya Git deposuna yazılmamalıdır.
- Production ortamında ASPNETCORE_ENVIRONMENT=Production kullanılmalıdır.
- Proje dosyasında UserSecretsId zaten tanımlıdır; yeniden başlatmaya gerek yoktur.

## Yapılandırma

Aşağıdaki anahtarlar güvenli ortam değişkenleri veya Secret Manager üzerinden sağlanmalıdır:

| Yapılandırma anahtarı | Amaç |
|---|---|
| ConnectionStrings:DefaultConnection | SQL Server bağlantısı |
| AdminAccount:Email | İlk yönetici hesabının e-posta adresi |
| AdminAccount:Password | İlk yönetici hesabının başlangıç parolası |

Ortam değişkenlerinde çift alt çizgi kullanılır:

- ConnectionStrings__DefaultConnection
- AdminAccount__Email
- AdminAccount__Password

Development ortamında proje klasöründe aşağıdaki komutlar kullanılabilir. Gerçek değerleri terminale yazarken ekran paylaşımına veya kayda girmediğinden emin olun:

~~~powershell
# SQL Server bağlantısını güvenli yerel Secret Manager'a kaydeder.
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<SQL_SERVER_CONNECTION_STRING>"

# İlk yönetici e-posta adresini kaydeder.
dotnet user-secrets set "AdminAccount:Email" "<ADMIN_EMAIL>"

# İlk yönetici parolasını kaydeder.
dotnet user-secrets set "AdminAccount:Password" "<STRONG_INITIAL_PASSWORD>"
~~~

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
7. Diğer uygulama örneklerini devreye alın.

> Not: Bu süreç migration'ları otomatik uygulamaz. İlk yönetici hesabı oluşturulduktan sonra başlangıç parolasının güvenli bir parola ile değiştirilmesi gerekir. Parola sıfırlama/davet akışı ayrı bir geliştirme kapsamıdır.
