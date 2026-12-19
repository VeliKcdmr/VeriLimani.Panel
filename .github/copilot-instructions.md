# GitHub Copilot – VeriLimani.Panel

Bu depoda kod önerisi veya düzenleme yapmadan önce kök dizindeki `AGENTS.md` dosyasını oku ve ortak ajan kurallarına uy.

Özellikle:
- Projenin hedef framework sürümünü csproj dosyasından doğrula; kendiliğinden değiştirme.
- Görev kapsamı dışında dosya değiştirme.
- Secret, parola, bağlantı dizesi veya kişisel verileri commit etme.
- Veritabanı değişikliklerinde EF Core migration etkisini açıkla.
- Yeni/değişen C# kodlarında Türkçe açıklayıcı yorumlar kullan.
- Testleri çalıştır ve gerçek sonuçları bildir.
- `master` dalına doğrudan commit/push yapma; ayrı dal ve Pull Request kullan.
