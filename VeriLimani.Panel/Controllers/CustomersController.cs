using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeriLimani.Panel.Data;
using VeriLimani.Panel.Models;
using VeriLimani.Panel.Services;
using VeriLimani.Panel.ViewModels;

namespace VeriLimani.Panel.Controllers
{
    // Müşteri yönetimi işlemlerini kontrol eder
    [Authorize(Roles = UserRoles.Admin)]
    public class CustomersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly CustomerNumberService _numberService;
        private readonly ILogger<CustomersController> _logger;

        public CustomersController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            CustomerNumberService numberService,
            ILogger<CustomersController> logger)
        {
            _context = context;
            _userManager = userManager;
            _numberService = numberService;
            _logger = logger;
        }

        // Müşterileri listeler ve arama işlemini gerçekleştirir
        public async Task<IActionResult> Index(string? search)
        {
            var customers = _context.Customers
                .AsNoTracking()
                .Include(c => c.User)
                .AsQueryable();

            // Arama alanı doluysa müşteri kayıtlarını filtreler
            if (!string.IsNullOrWhiteSpace(search))
            {
                customers = customers.Where(c =>
                    c.CustomerNumber.Contains(search) ||
                    (c.FirstName != null && c.FirstName.Contains(search)) ||
                    (c.LastName != null && c.LastName.Contains(search)) ||
                    (c.CompanyName != null && c.CompanyName.Contains(search)) ||
                    (c.User != null && c.User.Email != null &&
                     c.User.Email.Contains(search))
                );
            }

            // En yeni müşterileri önce gösterir
            var customerList = await customers
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            ViewData["Search"] = search;
            return View(customerList);
        }

        // Yeni müşteri kayıt ekranını gösterir.
        // Ülke varsayılanını model üzerinde belirlediğimiz için form tekrar açıldığında kullanıcının seçimi korunur.
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CustomerCreateViewModel
            {
                Country = "Türkiye"
            });
        }

        // Yeni müşteri ve kullanıcı hesabını tek veritabanı işlemi içinde oluşturur.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerCreateViewModel model)
        {
            // Müşteri türüne göre zorunlu alanları kontrol eder
            if (model.CustomerType == "Individual")
            {
                ModelState.Remove(nameof(model.CompanyName));
                ModelState.Remove(nameof(model.TaxOffice));
                ModelState.Remove(nameof(model.TaxNumber));

                if (string.IsNullOrWhiteSpace(model.FirstName))
                    ModelState.AddModelError(nameof(model.FirstName), "Ad zorunludur.");

                if (string.IsNullOrWhiteSpace(model.LastName))
                    ModelState.AddModelError(nameof(model.LastName), "Soyad zorunludur.");
            }
            else if (model.CustomerType == "Company")
            {
                ModelState.Remove(nameof(model.FirstName));
                ModelState.Remove(nameof(model.LastName));

                if (string.IsNullOrWhiteSpace(model.CompanyName))
                    ModelState.AddModelError(nameof(model.CompanyName), "Firma adı zorunludur.");

                if (string.IsNullOrWhiteSpace(model.TaxOffice))
                    ModelState.AddModelError(nameof(model.TaxOffice), "Vergi dairesi zorunludur.");

                if (string.IsNullOrWhiteSpace(model.TaxNumber))
                    ModelState.AddModelError(nameof(model.TaxNumber), "Vergi numarası zorunludur.");
            }
            else
            {
                ModelState.AddModelError(nameof(model.CustomerType), "Geçersiz müşteri türü.");
            }

            if (!ModelState.IsValid)
                return View(model);

            // E-posta adresinin daha önce kullanılıp kullanılmadığını kontrol eder.
            var existingUser = await _userManager.FindByEmailAsync(model.Email);

            if (existingUser != null)
            {
                ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi zaten kullanılıyor.");
                return View(model);
            }

            // Identity kullanıcısı, rolü, sayaç değeri ve müşteri kaydını atomik hale getiriyoruz.
            // Serializable seviyesi eşzamanlı müşteri numarası üretiminde çakışmayı önler.
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                // Yeni kullanıcı hesabını oluşturur.
                var user = new IdentityUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    EmailConfirmed = false
                };

                var userResult = await _userManager.CreateAsync(user, model.Password);

                if (!userResult.Succeeded)
                {
                    await transaction.RollbackAsync();

                    foreach (var error in userResult.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);

                    return View(model);
                }

                // Kullanıcıya müşteri rolünü atar.
                var roleResult = await _userManager.AddToRoleAsync(user, UserRoles.Customer);

                if (!roleResult.Succeeded)
                {
                    await transaction.RollbackAsync();

                    foreach (var error in roleResult.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);

                    return View(model);
                }

                // Müşteri numarasını aynı veritabanı işlemi içinde üretir.
                var customerNumber = await _numberService.GenerateNumberAsync(model.CustomerType);

                // Müşteri kaydını hazırlar.
                var customer = new Customer
                {
                    CustomerNumber = customerNumber,
                    CustomerType = model.CustomerType,
                    FirstName = model.CustomerType == "Individual" ? model.FirstName : null,
                    LastName = model.CustomerType == "Individual" ? model.LastName : null,
                    CompanyName = model.CustomerType == "Company" ? model.CompanyName : null,
                    TaxOffice = model.CustomerType == "Company" ? model.TaxOffice : null,
                    TaxNumber = model.CustomerType == "Company" ? model.TaxNumber : null,
                    PhoneNumber = model.PhoneNumber,
                    Address = model.Address,
                    City = model.City,
                    Country = model.Country,
                    UserId = user.Id,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();

                // Tüm kayıtlar başarılıysa tek seferde kalıcı hale getirir.
                await transaction.CommitAsync();

                TempData["SuccessMessage"] = $"Müşteri başarıyla oluşturuldu. Müşteri numarası: {customerNumber}";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception exception)
            {
                // Hatanın teknik ayrıntısını sunucu loguna yazar.
                _logger.LogError(exception, "Yeni müşteri oluşturulurken veritabanı işlemi başarısız oldu.");

                // İşlem tamamlanamadıysa kullanıcı, rol, sayaç ve müşteri kayıtlarını birlikte geri alır.
                await transaction.RollbackAsync();

                ModelState.AddModelError(string.Empty, "Müşteri kaydı oluşturulurken bir hata meydana geldi.");
                return View(model);
            }
        }

        // Müşteri detaylarını görüntüler
        public async Task<IActionResult> Details(int id)
        {
            var customer = await _context.Customers
                .AsNoTracking()
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (customer == null)
                return NotFound();

            return View(customer);
        }

        // Müşteri düzenleme ekranını gösterir
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _context.Customers
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (customer == null)
                return NotFound();

            var model = new CustomerEditViewModel
            {
                Id = customer.Id,
                CustomerType = customer.CustomerType,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                CompanyName = customer.CompanyName,
                TaxOffice = customer.TaxOffice,
                TaxNumber = customer.TaxNumber,
                Email = customer.User?.Email ?? string.Empty,
                PhoneNumber = customer.PhoneNumber ?? string.Empty,
                Address = customer.Address,
                City = customer.City,
                Country = customer.Country
            };

            return View(model);
        }

        // Düzenlenen müşteri bilgilerini kaydeder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CustomerEditViewModel model)
        {
            var customer = await _context.Customers
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == model.Id);

            if (customer == null || customer.User == null)
                return NotFound();

            // Müşteri türünün değiştirilmesine izin vermiyoruz.
            model.CustomerType = customer.CustomerType;

            // Müşteri türüne göre zorunlu alanları kontrol ediyoruz.
            if (model.CustomerType == "Individual")
            {
                ModelState.Remove(nameof(model.CompanyName));
                ModelState.Remove(nameof(model.TaxOffice));
                ModelState.Remove(nameof(model.TaxNumber));

                if (string.IsNullOrWhiteSpace(model.FirstName))
                    ModelState.AddModelError(nameof(model.FirstName), "Ad zorunludur.");

                if (string.IsNullOrWhiteSpace(model.LastName))
                    ModelState.AddModelError(nameof(model.LastName), "Soyad zorunludur.");
            }
            else
            {
                ModelState.Remove(nameof(model.FirstName));
                ModelState.Remove(nameof(model.LastName));

                if (string.IsNullOrWhiteSpace(model.CompanyName))
                    ModelState.AddModelError(nameof(model.CompanyName), "Firma adı zorunludur.");

                if (string.IsNullOrWhiteSpace(model.TaxOffice))
                    ModelState.AddModelError(nameof(model.TaxOffice), "Vergi dairesi zorunludur.");

                if (string.IsNullOrWhiteSpace(model.TaxNumber))
                    ModelState.AddModelError(nameof(model.TaxNumber), "Vergi numarası zorunludur.");
            }

            if (!ModelState.IsValid)
                return View(model);

            // E-posta adresinin başka bir kullanıcı tarafından kullanılıp kullanılmadığını kontrol eder.
            var existingUser = await _userManager.FindByEmailAsync(model.Email);

            if (existingUser != null && existingUser.Id != customer.UserId)
            {
                ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi başka bir kullanıcı tarafından kullanılıyor.");
                return View(model);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Kullanıcı hesabının e-posta ve kullanıcı adı bilgilerini güncelliyoruz.
                customer.User.Email = model.Email;
                customer.User.UserName = model.Email;
                customer.User.PhoneNumber = model.PhoneNumber;

                var userResult = await _userManager.UpdateAsync(customer.User);

                if (!userResult.Succeeded)
                {
                    await transaction.RollbackAsync();

                    foreach (var error in userResult.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);

                    return View(model);
                }

                // Müşteri bilgilerini güncelliyoruz.
                customer.FirstName = model.CustomerType == "Individual" ? model.FirstName : null;
                customer.LastName = model.CustomerType == "Individual" ? model.LastName : null;
                customer.CompanyName = model.CustomerType == "Company" ? model.CompanyName : null;
                customer.TaxOffice = model.CustomerType == "Company" ? model.TaxOffice : null;
                customer.TaxNumber = model.CustomerType == "Company" ? model.TaxNumber : null;
                customer.PhoneNumber = model.PhoneNumber;
                customer.Address = model.Address;
                customer.City = model.City;
                customer.Country = model.Country;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["SuccessMessage"] = "Müşteri bilgileri başarıyla güncellendi.";
                return RedirectToAction(nameof(Details), new { id = customer.Id });
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Müşteri bilgileri güncellenirken hata oluştu.");
                await transaction.RollbackAsync();

                ModelState.AddModelError(string.Empty, "Müşteri bilgileri güncellenirken bir hata oluştu.");
                return View(model);
            }
        }

        // Müşterinin aktif veya pasif durumunu değiştirir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == id);

            if (customer == null)
                return NotFound();

            // Müşterinin mevcut durumunu tersine çevirir.
            customer.IsActive = !customer.IsActive;
            await _context.SaveChangesAsync();

            // İşlem sonucunu kullanıcıya bildirir.
            TempData["SuccessMessage"] = customer.IsActive
                ? "Müşteri başarıyla aktifleştirildi."
                : "Müşteri başarıyla pasife alındı.";

            return RedirectToAction(nameof(Details), new { id = customer.Id });
        }
    }
}