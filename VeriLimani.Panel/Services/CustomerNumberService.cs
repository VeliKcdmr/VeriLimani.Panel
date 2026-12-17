
using System.Data;
using Microsoft.EntityFrameworkCore;
using VeriLimani.Panel.Data;

namespace VeriLimani.Panel.Services
{
    // Bireysel ve kurumsal müşteriler için otomatik numara üretir
    public class CustomerNumberService
    {
        private readonly ApplicationDbContext _context;

        public CustomerNumberService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Müşteri türüne göre yeni müşteri numarası oluşturur
        public async Task<string> GenerateNumberAsync(string customerType)
        {
            // Müşteri türünü kontrol ediyoruz
            string prefix = customerType switch
            {
                "Individual" => "B",
                "Company" => "K",
                _ => throw new ArgumentException("Geçersiz müşteri türü.")
            };

            // Sayaç işlemlerinin aynı anda çakışmasını önlemek için
            // Serializable işlem seviyesi kullanıyoruz
            await using var transaction = await _context.Database
                .BeginTransactionAsync(IsolationLevel.Serializable);

            // İlgili müşteri türünün sayacını buluyoruz
            var counter = await _context.CustomerNumberCounters
                .FirstOrDefaultAsync(c => c.CustomerType == customerType);

            // Sayaç kaydı bulunamazsa hata veriyoruz
            if (counter == null)
            {
                throw new InvalidOperationException(
                    "Müşteri numarası sayacı bulunamadı."
                );
            }

            // Sayaç değerini bir artırıyoruz
            counter.LastNumber++;

            await _context.SaveChangesAsync();

            // İşlemi tamamlıyoruz
            await transaction.CommitAsync();

            // B-000001 veya K-000001 formatında numara üretiyoruz
            return $"{prefix}-{counter.LastNumber:D6}";
        }
    }
}
