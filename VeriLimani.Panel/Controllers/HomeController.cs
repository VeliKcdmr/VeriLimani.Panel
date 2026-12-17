
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeriLimani.Panel.Data;

namespace VeriLimani.Panel.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly DatabaseConnectionCheck _connectionCheck;

        public HomeController(DatabaseConnectionCheck connectionCheck)
        {
            _connectionCheck = connectionCheck;
        }

        // Ana dashboard sayfasını açar
        public IActionResult Index()
        {
            return View();
        }

        // SQL Server bağlantısını kontrol eder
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
            catch (Exception ex)
            {
                return Content($"Bağlantı hatası: {ex.Message}");
            }
        }
    }
}
