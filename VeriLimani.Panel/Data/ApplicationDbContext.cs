
using Microsoft.EntityFrameworkCore;

namespace VeriLimani.Panel.Data
{
    // Uygulamanın veritabanı bağlantısını ve tablolarını yöneten sınıf
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
    }
}
