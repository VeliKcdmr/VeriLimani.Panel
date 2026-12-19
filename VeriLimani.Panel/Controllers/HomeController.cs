using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeriLimani.Panel.Data;
using VeriLimani.Panel.Models;

namespace VeriLimani.Panel.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly DatabaseConnectionCheck _connectionCheck;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            DatabaseConnectionCheck connectionCheck,
            ILogger<HomeController> logger)
        {
            _connectionCheck = connectionCheck;
            _logger = logger;
        }

        // Ana dashboard sayfasını açar.
        public IActionResult Index()
        {
            return View();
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
