using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeriLimani.Panel.Models;
using VeriLimani.Panel.Services;

namespace VeriLimani.Panel.Controllers
{
    // Bu controller yalnızca yönetici tarafından kullanılabilir.
    [Authorize(Roles = "Admin")]
    public class IntegrationsController : Controller
    {
        private readonly IspConfigApiService _ispConfigService;
        private readonly SolidCpApiService _solidCpApiService;
        private readonly ILogger<IntegrationsController> _logger;

        public IntegrationsController(
            IspConfigApiService ispConfigService,
            SolidCpApiService solidCpApiService,
            ILogger<IntegrationsController> logger)
        {
            _ispConfigService = ispConfigService;
            _solidCpApiService = solidCpApiService;
            _logger = logger;
        }

        // ISPConfig bağlantı testini gerçekleştirir.
        [HttpGet]
        public async Task<IActionResult> TestIspConfig()
        {
            var result = await _ispConfigService.TestConnectionAsync();
            ViewBag.Success = result.Success;
            ViewBag.Message = result.Message;
            return View();
        }

        // SolidCP bağlantı testini gerçekleştirir.
        [HttpGet]
        public async Task<IActionResult> TestSolidCp()
        {
            var result = await _solidCpApiService.TestConnectionAsync();
            ViewBag.Success = result.Success;
            ViewBag.Message = result.Message;
            return View();
        }

        // SolidCP üzerindeki kullanıcıları listeler.
        [HttpGet]
        public async Task<IActionResult> SolidCpUsers()
        {
            try
            {
                var users = await _solidCpApiService.GetUsersAsync();
                return View(users);
            }
            catch (Exception exception)
            {
                // Teknik ayrıntıyı yalnızca sunucu loguna yazıyoruz.
                _logger.LogError(exception, "SolidCP kullanıcı listesi sayfası yüklenemedi.");

                // Kullanıcıya servis iç hata ayrıntılarını göstermiyoruz.
                ViewBag.ErrorMessage = "SolidCP kullanıcı listesi şu anda alınamıyor.";
                return View(new List<SolidCpUser>());
            }
        }
    }
}