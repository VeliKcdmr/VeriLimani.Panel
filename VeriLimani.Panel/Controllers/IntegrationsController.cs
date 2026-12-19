
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeriLimani.Panel.Services;

namespace VeriLimani.Panel.Controllers
{
    // Bu controller yalnızca yönetici tarafından kullanılabilir.
    [Authorize(Roles = "Admin")]
    public class IntegrationsController : Controller
    {
        private readonly IspConfigApiService _ispConfigService;
        private readonly SolidCpApiService _solidCpApiService;

        // ISPConfig ve SolidCP servislerini controller içerisine alır.
        public IntegrationsController(
            IspConfigApiService ispConfigService,
            SolidCpApiService solidCpApiService)
        {
            _ispConfigService = ispConfigService;
            _solidCpApiService = solidCpApiService;
        }

        // ISPConfig bağlantı testini gerçekleştirir.
        public async Task<IActionResult> TestIspConfig()
        {
            var result = await _ispConfigService.TestConnectionAsync();

            // Bağlantı sonucunu ekrana gönderir.
            ViewBag.Success = result.Success;
            ViewBag.Message = result.Message;

            return View();
        }

        // SolidCP bağlantı testini gerçekleştirir.
        [HttpGet]
        public async Task<IActionResult> TestSolidCp()
        {
            var result = await _solidCpApiService.TestConnectionAsync();

            // Bağlantı sonucunu ekrana gönderir.
            ViewBag.Success = result.Success;
            ViewBag.Message = result.Message;

            return View();
        }

        // SolidCP üzerindeki kullanıcıları listeler.
        [HttpGet]
        public async Task<IActionResult> SolidCpUsers()
        {
            // Bridge servisi üzerinden SolidCP kullanıcılarını getirir.
            var users = await _solidCpApiService.GetUsersAsync();

            // Kullanıcı listesini ilgili Razor görünümüne gönderir.
            return View(users);
        }
    }
}
