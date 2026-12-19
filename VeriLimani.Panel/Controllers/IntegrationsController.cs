using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeriLimani.Panel.Data;
using VeriLimani.Panel.Models;
using VeriLimani.Panel.Services;
using VeriLimani.Panel.ViewModels;

namespace VeriLimani.Panel.Controllers
{
    // Bu controller yalnızca yönetici tarafından kullanılabilir.
    [Authorize(Roles = "Admin")]
    public class IntegrationsController : Controller
    {
        private readonly IspConfigApiService _ispConfigService;
        private readonly SolidCpApiService _solidCpApiService;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<IntegrationsController> _logger;

        public IntegrationsController(
            IspConfigApiService ispConfigService,
            SolidCpApiService solidCpApiService,
            ApplicationDbContext context,
            ILogger<IntegrationsController> logger)
        {
            _ispConfigService = ispConfigService;
            _solidCpApiService = solidCpApiService;
            _context = context;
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

        // SolidCP kullanıcılarını yerel müşteri kayıtlarıyla birlikte listeler.
        [HttpGet]
        public async Task<IActionResult> SolidCpUsers()
        {
            try
            {
                var solidCpUsers = await _solidCpApiService.GetUsersAsync();

                // Eşleştirme seçenekleri için yerel müşteri kayıtlarını getirir.
                var customers = await _context.Customers
                    .AsNoTracking()
                    .OrderBy(customer => customer.CustomerNumber)
                    .Select(customer => new
                    {
                        customer.Id,
                        customer.CustomerNumber,
                        customer.FirstName,
                        customer.LastName,
                        customer.CompanyName,
                        customer.SolidCpUserId
                    })
                    .ToListAsync();

                // Her SolidCP kullanıcısının mevcut yerel müşteri eşleştirmesini bulur.
                var viewModel = new SolidCpUserMappingViewModel
                {
                    Customers = customers.Select(customer => new SelectListItem
                    {
                        Value = customer.Id.ToString(),
                        Text = string.IsNullOrWhiteSpace(customer.CompanyName)
                            ? $"{customer.CustomerNumber} - {customer.FirstName} {customer.LastName}".Trim()
                            : $"{customer.CustomerNumber} - {customer.CompanyName}"
                    }).ToList(),

                    Users = solidCpUsers.Select(user =>
                    {
                        var linkedCustomer = customers
                            .FirstOrDefault(customer => customer.SolidCpUserId == user.UserId);

                        return new SolidCpUserMappingRowViewModel
                        {
                            User = user,
                            CustomerId = linkedCustomer?.Id
                        };
                    }).ToList()
                };

                return View(viewModel);
            }
            catch (Exception exception)
            {
                // Teknik ayrıntıyı yalnızca sunucu loguna yazıyoruz.
                _logger.LogError(exception, "SolidCP kullanıcı listesi sayfası yüklenemedi.");

                // Kullanıcıya servis iç hata ayrıntılarını göstermiyoruz.
                ViewBag.ErrorMessage = "SolidCP kullanıcı listesi şu anda alınamıyor.";
                return View(new SolidCpUserMappingViewModel());
            }
        }

        // SolidCP kullanıcısını yerel müşteri kaydına bağlar veya eşleştirmeyi kaldırır.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MapSolidCpUser(int solidCpUserId, int? customerId)
        {
            try
            {
                // Gönderilen SolidCP kimliğinin gerçekten Bridge listesinden geldiğini doğrular.
                var solidCpUsers = await _solidCpApiService.GetUsersAsync();
                var solidCpUser = solidCpUsers.FirstOrDefault(user => user.UserId == solidCpUserId);

                if (solidCpUser == null)
                {
                    TempData["ErrorMessage"] = "SolidCP kullanıcısı bulunamadı veya erişilemiyor.";
                    return RedirectToAction(nameof(SolidCpUsers));
                }

                // Aynı SolidCP hesabının iki yerel müşteriye bağlanmasını önlemek için
                // eşleştirme kontrolünü Serializable transaction içinde yapıyoruz.
                await using var transaction = await _context.Database
                    .BeginTransactionAsync(IsolationLevel.Serializable);

                var existingMapping = await _context.Customers
                    .FirstOrDefaultAsync(customer => customer.SolidCpUserId == solidCpUserId);

                if (customerId == null)
                {
                    // Eşleştirme kaldırma işlemi yalnızca mevcut bağı temizler.
                    if (existingMapping != null)
                    {
                        existingMapping.SolidCpUserId = null;
                        existingMapping.SolidCpUsername = null;
                        await _context.SaveChangesAsync();
                    }

                    await transaction.CommitAsync();
                    TempData["SuccessMessage"] = "SolidCP müşteri eşleştirmesi kaldırıldı.";
                    return RedirectToAction(nameof(SolidCpUsers));
                }

                // Hedef yerel müşteriyi bulur.
                var targetCustomer = await _context.Customers
                    .FirstOrDefaultAsync(customer => customer.Id == customerId.Value);

                if (targetCustomer == null)
                {
                    await transaction.RollbackAsync();
                    TempData["ErrorMessage"] = "Seçilen yerel müşteri bulunamadı.";
                    return RedirectToAction(nameof(SolidCpUsers));
                }

                // SolidCP hesabı başka bir yerel müşteriye bağlıysa otomatik taşıma yapmayız.
                if (existingMapping != null && existingMapping.Id != targetCustomer.Id)
                {
                    await transaction.RollbackAsync();
                    TempData["ErrorMessage"] =
                        "Bu SolidCP hesabı başka bir müşteriye bağlı. Önce mevcut eşleştirmeyi kaldırın.";
                    return RedirectToAction(nameof(SolidCpUsers));
                }

                // Yerel müşteri başka bir SolidCP hesabına bağlıysa üzerine yazmayız.
                if (targetCustomer.SolidCpUserId.HasValue &&
                    targetCustomer.SolidCpUserId.Value != solidCpUserId)
                {
                    await transaction.RollbackAsync();
                    TempData["ErrorMessage"] =
                        "Bu müşteri başka bir SolidCP hesabına bağlı. Önce mevcut eşleştirmeyi kaldırın.";
                    return RedirectToAction(nameof(SolidCpUsers));
                }

                // Doğrulanan SolidCP kimliğini ve kullanıcı adını müşteri kaydına yazar.
                targetCustomer.SolidCpUserId = solidCpUser.UserId;
                targetCustomer.SolidCpUsername = solidCpUser.Username;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["SuccessMessage"] =
                    $"{solidCpUser.Username} hesabı müşteriyle başarıyla eşleştirildi.";

                return RedirectToAction(nameof(SolidCpUsers));
            }
            catch (Exception exception)
            {
                // Veritabanı veya Bridge hatalarının teknik ayrıntısını logda tutarız.
                _logger.LogError(exception,
                    "SolidCP kullanıcı eşleştirmesi başarısız oldu. SolidCpUserId: {SolidCpUserId}",
                    solidCpUserId);

                TempData["ErrorMessage"] = "SolidCP müşteri eşleştirmesi kaydedilemedi.";
                return RedirectToAction(nameof(SolidCpUsers));
            }
        }
    }
}