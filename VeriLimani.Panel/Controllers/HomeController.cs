using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeriLimani.Panel.Data;
using VeriLimani.Panel.Models;
using VeriLimani.Panel.ViewModels;

namespace VeriLimani.Panel.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly DatabaseConnectionCheck _connectionCheck;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            ApplicationDbContext context,
            DatabaseConnectionCheck connectionCheck,
            ILogger<HomeController> logger)
        {
            _context = context;
            _connectionCheck = connectionCheck;
            _logger = logger;
        }

        // Ana dashboard sayfasını veritabanındaki güncel müşteri bilgileriyle açar.
        public async Task<IActionResult> Index()
        {
            // Ay başlangıcını UTC olarak hesaplıyoruz; CreatedAt alanı UTC tutuluyor.
            var now = DateTime.UtcNow;
            var monthStart = new DateTime(
                now.Year,
                now.Month,
                1,
                0,
                0,
                0,
                DateTimeKind.Utc
            );

            // Dashboard kartlarında yalnızca veritabanında gerçekten bulunan müşteri verilerini gösteriyoruz.
            var viewModel = new DashboardViewModel
            {
                TotalCustomers = await _context.Customers
                    .AsNoTracking()
                    .CountAsync(),

                ActiveCustomers = await _context.Customers
                    .AsNoTracking()
                    .CountAsync(customer => customer.IsActive),

                InactiveCustomers = await _context.Customers
                    .AsNoTracking()
                    .CountAsync(customer => !customer.IsActive),

                CustomersThisMonth = await _context.Customers
                    .AsNoTracking()
                    .CountAsync(customer => customer.CreatedAt >= monthStart)
            };

            return View(viewModel);
        }

        // SQL Server bağlantısını kontrol eder.
        public async Task<IActionResult> DatabaseTest()
        {
            try
            {
                bool connected = await _connectionCheck.CheckConnectionAsync();

                if (connected)
                {
                    return Content("SQL Server bağlantısı başarılı.");
                }

                return Content("SQL Server bağlantısı kurulamadı.");
            }
            catch (Exception exception)
            {
                // Teknik ayrıntıları yalnızca sunucu günlüklerine kaydediyoruz.
                _logger.LogError(exception, "SQL Server bağlantı testi başarısız oldu.");

                // İç sistem bilgilerini HTTP yanıtında göstermiyoruz.
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Veritabanı bağlantısı kontrol edilirken bir hata oluştu."
                );
            }
        }

        // Production hata yönlendirmesinin giriş gerektirmeden açılmasını sağlar.
        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            // İstek kimliği, hata ayrıntılarını açığa çıkarmadan destek ekibinin iz sürmesini sağlar.
            var model = new ErrorViewModel
            {
                RequestId = HttpContext.TraceIdentifier
            };

            return View(model);
        }
    }
}