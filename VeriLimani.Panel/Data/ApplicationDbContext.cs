
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeriLimani.Panel.Models;

namespace VeriLimani.Panel.Data
{
    // Uygulamanın veritabanı bağlantısını ve tablolarını yönetir
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Müşteri tablosu
        public DbSet<Customer> Customers { get; set; }

        // Müşteri numarası sayaç tablosu
        public DbSet<CustomerNumberCounter> CustomerNumberCounters { get; set; }

        // Veritabanı tabloları arasındaki ilişkileri ve kuralları tanımlar
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Müşteri numarası benzersiz olmalı
            builder.Entity<Customer>()
                .HasIndex(c => c.CustomerNumber)
                .IsUnique();

            // Bir kullanıcıya yalnızca bir müşteri kaydı bağlanabilir
            builder.Entity<Customer>()
                .HasIndex(c => c.UserId)
                .IsUnique();

            // SolidCP kullanıcı kimliği yalnızca bir yerel müşteriye bağlanabilir.
            // NULL değerler filtreli indeks sayesinde birden fazla müşteride bulunabilir.
            builder.Entity<Customer>()
                .HasIndex(c => c.SolidCpUserId)
                .IsUnique()
                .HasFilter("[SolidCpUserId] IS NOT NULL");

            // Müşteri ile kullanıcı arasında bire bir ilişki
            builder.Entity<Customer>()
                .HasOne(c => c.User)
                .WithOne()
                .HasForeignKey<Customer>(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Sayaç tablosunda müşteri türü birincil anahtar olacak
            builder.Entity<CustomerNumberCounter>()
                .HasKey(c => c.CustomerType);

            // Müşteri türü alanının uzunluğunu sınırlandırıyoruz
            builder.Entity<CustomerNumberCounter>()
                .Property(c => c.CustomerType)
                .HasMaxLength(20);

            // Bireysel ve kurumsal müşteri sayaçlarının başlangıç kayıtları
            builder.Entity<CustomerNumberCounter>().HasData(
                new CustomerNumberCounter
                {
                    CustomerType = "Individual",
                    LastNumber = 0
                },
                new CustomerNumberCounter
                {
                    CustomerType = "Company",
                    LastNumber = 0
                }
            );

        }

    }
}
