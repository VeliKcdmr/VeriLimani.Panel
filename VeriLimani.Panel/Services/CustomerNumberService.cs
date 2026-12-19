using Microsoft.EntityFrameworkCore;
using VeriLimani.Panel.Data;

namespace VeriLimani.Panel.Services
{
    // Bireysel ve kurumsal müşteriler için otomatik numara üretir.
    public class CustomerNumberService
    {
        private readonly ApplicationDbContext _context;

        public CustomerNumberService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Müşteri türüne göre yeni müşteri numarası oluşturur.
        // Sayaç artışının müşteri kaydıyla birlikte kalıcı olması için
        // bu metot çağrılırken dışarıdan açılmış bir veritabanı işlemi bulunmalıdır.
        public async Task<string> GenerateNumberAsync(string customerType)
        {
            // Müşteri türünü kontrol ediyoruz.
            string prefix = customerType switch
            {
                "Individual" => "B",
                "Company" => "K",
                _ => throw new ArgumentException("Geçersiz müşteri türü.", nameof(customerType))
            };

            // İç içe veritabanı işlemi açmak yerine controller işlemini kullanıyoruz.
            if (_context.Database.CurrentTransaction == null)
            {
                throw new InvalidOperationException(
                    "Müşteri numarası üretimi açık bir veritabanı işlemi içinde yapılmalıdır."
                );
            }

            // İlgili müşteri türünün sayacını buluyoruz.
            var counter = await _context.CustomerNumberCounters
                .FirstOrDefaultAsync(c => c.CustomerType == customerType);

            // Sayaç kaydı bulunamazsa işlemin tamamını geri aldırmak için hata veriyoruz.
            if (counter == null)
            {
                throw new InvalidOperationException("Müşteri numarası sayacı bulunamadı.");
            }

            // Sayaç değerini bir artırıyoruz.
            counter.LastNumber++;
            await _context.SaveChangesAsync();

            // B-000001 veya K-000001 formatında numara üretiyoruz.
            return $"{prefix}-{counter.LastNumber:D6}";
        }
    }
}