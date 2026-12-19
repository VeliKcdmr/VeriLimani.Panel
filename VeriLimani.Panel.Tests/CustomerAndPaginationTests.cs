using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;
using VeriLimani.Panel.Data;
using VeriLimani.Panel.Models;
using VeriLimani.Panel.Services;
using VeriLimani.Panel.ViewModels;

namespace VeriLimani.Panel.Tests
{
    // Müşteri numarası üretimi ve liste sayfalama hesaplamalarını doğrular.
    public class CustomerAndPaginationTests
    {
        // Her test için birbirinden bağımsız bir bellek veritabanı oluşturur.
        private static ApplicationDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase($"VeriLimaniTests_{Guid.NewGuid()}")
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task GenerateNumberAsync_IndividualCustomer_ReturnsIndividualPrefixAndIncrementsCounter()
        {
            // Arrange: Bireysel müşteri sayacını sıfırdan başlatır.
            await using var context = CreateDbContext();
            context.CustomerNumberCounters.Add(new CustomerNumberCounter
            {
                CustomerType = "Individual",
                LastNumber = 0
            });
            await context.SaveChangesAsync();

            var service = new CustomerNumberService(context);

            // Act: Bireysel müşteri numarasını üretir.
            var customerNumber = await service.GenerateNumberAsync("Individual");

            // Assert: Numara biçimini ve sayaç artışını doğrular.
            Assert.Equal("B-000001", customerNumber);
            var counter = await context.CustomerNumberCounters
                .SingleAsync(item => item.CustomerType == "Individual");
            Assert.Equal(1, counter.LastNumber);
        }

        [Fact]
        public async Task GenerateNumberAsync_CompanyCustomer_ReturnsCompanyPrefix()
        {
            // Arrange: Kurumsal müşteri sayacını sıfırdan başlatır.
            await using var context = CreateDbContext();
            context.CustomerNumberCounters.Add(new CustomerNumberCounter
            {
                CustomerType = "Company",
                LastNumber = 0
            });
            await context.SaveChangesAsync();

            var service = new CustomerNumberService(context);

            // Act: Kurumsal müşteri numarasını üretir.
            var customerNumber = await service.GenerateNumberAsync("Company");

            // Assert: Kurumsal numara ön ekini doğrular.
            Assert.Equal("K-000001", customerNumber);
        }

        [Fact]
        public async Task GenerateNumberAsync_InvalidCustomerType_ThrowsArgumentException()
        {
            // Arrange: Servisi boş bir veritabanı ile hazırlar.
            await using var context = CreateDbContext();
            var service = new CustomerNumberService(context);

            // Act ve Assert: Geçersiz türün reddedildiğini doğrular.
            await Assert.ThrowsAsync<ArgumentException>(
                () => service.GenerateNumberAsync("Invalid")
            );
        }

        [Fact]
        public async Task GenerateNumberAsync_WhenOuterTransactionRollsBack_DoesNotConsumeNumber()
        {
            // Arrange: Gerçek ilişkisel işlem davranışını SQLite bellek veritabanında hazırlar.
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            await using (var context = new ApplicationDbContext(options))
            {
                // Identity tabloları ve sayaç başlangıç verileri dahil şemayı oluşturur.
                await context.Database.EnsureCreatedAsync();

                var service = new CustomerNumberService(context);

                // Act: Sayaç değerini dış transaction içinde artırıp işlemi geri alır.
                await using var transaction = await context.Database.BeginTransactionAsync();
                var generatedNumber = await service.GenerateNumberAsync("Individual");
                await transaction.RollbackAsync();

                // Assert: Üretilen numara beklenen biçimdedir.
                Assert.Equal("B-000001", generatedNumber);
            }

            // Geri alma sonrasındaki değeri yeni DbContext üzerinden kontrol ederiz.
            await using var verificationContext = new ApplicationDbContext(options);
            var counter = await verificationContext.CustomerNumberCounters
                .SingleAsync(item => item.CustomerType == "Individual");

            // Transaction geri alındığı için sayaç başlangıç değerinde kalmalıdır.
            Assert.Equal(0, counter.LastNumber);
        }

        [Fact]
        public void CustomerListViewModel_TotalPages_CalculatesLastPartialPage()
        {
            // Arrange: 21 kayıt ve sayfa başına 10 kayıt tanımlar.
            var model = new CustomerListViewModel
            {
                TotalCount = 21,
                PageSize = 10
            };

            // Assert: Son sayfanın kısmi olmasına rağmen 3 sayfa hesaplanır.
            Assert.Equal(3, model.TotalPages);
        }

        [Fact]
        public void CustomerListViewModel_TotalPages_NoRecords_ReturnsZero()
        {
            // Arrange: Hiç müşteri kaydı bulunmayan listeyi hazırlar.
            var model = new CustomerListViewModel
            {
                TotalCount = 0,
                PageSize = 10
            };

            // Assert: Boş liste için sayfa sayısı sıfır olmalıdır.
            Assert.Equal(0, model.TotalPages);
        }
    }
}