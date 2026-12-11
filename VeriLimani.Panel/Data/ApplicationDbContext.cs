
using Microsoft.EntityFrameworkCore;

namespace VeriLimani.Panel.Data
{
    // Uygulamanın veritabanı bağlantısını ve tablolarını yöneten sınıf
    public class ApplicationDbContext : DbContext
    {
        // Veritabanı bağlantı ayarlarını üst sınıfa iletiyoruz
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
    }
}
