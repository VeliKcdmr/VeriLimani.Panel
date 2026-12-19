# VeriLimani.Panel – Ortak Ajan Talimatları

Bu dosya, depoda çalışan tüm yapay zekâ asistanları ve kod ajanları için ortak çalışma sözleşmesidir. Ayrı bir ajan talimatı daha öncelikli veya daha güvenli bir kural getirmiyorsa bu dosyayı esas al.

## Proje özeti
- Proje: VeriLimani.Panel
- Teknoloji: ASP.NET Core MVC, C#, Entity Framework Core, ASP.NET Core Identity, SQL Server
- Hedef framework: Depodaki `VeriLimani.Panel/VeriLimani.Panel.csproj` dosyasında tanımlanan `net11.0`. Bu değeri varsayımla değiştirme.
- Çözüm: `VeriLimani.Panel.slnx`
- Ana proje: `VeriLimani.Panel/`
- Entegrasyonlar: ISPConfig ve SolidCP
- Varsayılan dal: `master`

## Zorunlu çalışma kuralları
1. Göreve başlamadan önce bu dosyayı ve ilgili kaynak kodları oku. Kullanıcının en son isteğini ve mevcut mimariyi esas al.
2. Görev kapsamı dışında dosya değiştirme, çalışan özellikleri yeniden yazma veya mimariyi kendiliğinden değiştirme.
3. `master` dalına doğrudan commit/push yapma. Her iş için `master` üzerinden ayrı bir görev dalı aç ve Pull Request hazırla.
4. Başka ajanların değişikliklerini ezme. Dosyayı değiştirmeden önce güncel dalı ve dosya içeriğini kontrol et.
5. Kimlik bilgilerini, API anahtarlarını, parolaları, bağlantı dizelerini veya kişisel verileri çıktılara, commit'lere, issue'lara ve loglara ekleme. Secret değerlerini isteme veya tahmin etme.
6. Yapılandırma anahtarlarını koru; gerçek secret değerleri yerine User Secrets veya güvenli ortam değişkenleri kullanılmasını tercih et.
7. Veritabanı şemasını etkileyen değişikliklerde EF Core migration oluştur ve migration etkisini açıkla. Mevcut migration'ları silme veya yeniden yazma.
8. Dış servis çağrılarında hata durumlarını, zaman aşımını, HTTP durum kodlarını ve yanıt içerik türünü kontrollü ele al. Hassas yanıtları kullanıcıya/loglara dökme.
9. Controller, servis ve veri erişimi sorumluluklarını mevcut mimariye uygun tut. Asenkron I/O işlemlerinde async/await kullan.
10. Güvenlikte varsayılan olarak en az ayrıcalık ilkesini uygula; yetkilendirme, CSRF koruması, doğrulama ve güvenli hata yönetimini koru.
11. Yeni C# kodlarında ve mevcut kodu anlamlı biçimde değiştirirken Türkçe açıklayıcı yorumlar kullan. Yorumlar kodun ne yaptığını açıklasın; gereksiz yorum ekleme.
12. Mevcut nesne ve servis adlarını kullanıcı istemedikçe değiştirme. Yeni adlarda tamamı büyük harf kullanma.
13. Kullanıcıya sunulan değişikliklerde dosya yollarını, yapılan işi, test sonuçlarını ve bilinen riskleri açıkça belirt.

## Geliştirme ve doğrulama
- Önce çözüm ve proje dosyalarını incele.
- Uygun olduğunda çalıştır:
  - `dotnet restore VeriLimani.Panel.slnx`
  - `dotnet build VeriLimani.Panel.slnx --no-restore`
  - `dotnet test VeriLimani.Panel.slnx --no-build` (test projesi varsa)
- Test çalıştırılamadıysa başarılıymış gibi bildirme; nedenini yaz.
- Değişikliklerin kapsamını mümkün olduğunca küçük tut.
- Pull Request açıklamasında amaç, değişen dosyalar, testler, migration/konfigürasyon etkisi ve geri alma notu bulunsun.

## Ajanlar arası koordinasyon
- Her görev için tek bir sorumlu ajan belirle.
- Aynı dosyalarda eşzamanlı düzenleme yaptırma; çakışma varsa önce koordine et.
- Araştırma/inceleme ajanları kod yazmak yerine bulgularını dosya yolu ve kanıtla raporlasın.
- Kod ajanı yalnızca atanmış kapsamı uygulasın.
- İnceleme ajanı değişikliği bağımsız kontrol etsin.
- Birleştirme kararı test ve inceleme sonuçlarından sonra proje sahibine bırakılır.
- Kullanıcı açıkça onaylamadıkça Pull Request'i `master` dalına birleştirme.

## Görev raporu biçimi
1. Amaç
2. Değiştirilen dosyalar
3. Teknik kararlar
4. Test komutları ve gerçek sonuçları
5. Güvenlik / migration / yapılandırma etkileri
6. Açık kalan işler ve riskler
