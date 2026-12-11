
using Microsoft.EntityFrameworkCore;

namespace VeriLimani.Panel.Data
{
    // SQL Server bağlantısını kontrol eden sınıf
    public class DatabaseConnectionCheck
    {
        private readonly ApplicationDbContext _context;

        public DatabaseConnectionCheck(ApplicationDbContext context)
        {
            _context = context;
        }

        // Veritabanına bağlantı kurulup kurulamadığını kontrol eder
        public async Task<bool> CheckConnectionAsync()
        {
            return await _context.Database.CanConnectAsync();
        }
    }
}
