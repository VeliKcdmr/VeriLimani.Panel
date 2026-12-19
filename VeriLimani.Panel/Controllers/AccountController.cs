using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeriLimani.Panel.Data;
using VeriLimani.Panel.ViewModels;

namespace VeriLimani.Panel.Controllers
{
    // Kullanıcı giriş ve çıkış işlemlerini yönetir.
    public class AccountController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _dbContext;

        public AccountController(
            SignInManager<IdentityUser> signInManager,
            UserManager<IdentityUser> userManager,
            ApplicationDbContext dbContext)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _dbContext = dbContext;
        }

        // Giriş ekranını gösterir.
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // Kullanıcı giriş işlemini gerçekleştirir.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            LoginViewModel model,
            string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // E-posta adresine ait Identity hesabını buluyoruz.
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user != null)
            {
                // Kullanıcının müşteri kaydı varsa aktiflik durumunu kontrol ediyoruz.
                var customer = await _dbContext.Customers
                    .AsNoTracking()
                    .SingleOrDefaultAsync(c => c.UserId == user.Id);

                if (customer != null && !customer.IsActive)
                {
                    // Pasif hesapta da parola denemesini doğrulayarak Identity kilitleme
                    // politikasının hatalı parola girişlerinde çalışmasını sağlıyoruz.
                    var passwordCheck = await _signInManager.CheckPasswordSignInAsync(
                        user,
                        model.Password,
                        lockoutOnFailure: true
                    );

                    if (passwordCheck.IsLockedOut)
                    {
                        ModelState.AddModelError(
                            string.Empty,
                            "Hesabınız geçici olarak kilitlendi."
                        );
                    }
                    else
                    {
                        // Pasif hesap için oturum açmıyoruz ve hesap durumunu açığa çıkarmıyoruz.
                        ModelState.AddModelError(
                            string.Empty,
                            "Giriş başarısız. Bilgilerinizi kontrol edin veya sistem yöneticisiyle görüşün."
                        );
                    }

                    ViewData["ReturnUrl"] = returnUrl;
                    return View(model);
                }
            }

            // Aktif hesaplar için standart Identity giriş akışını kullanıyoruz.
            var result = user == null
                ? await _signInManager.PasswordSignInAsync(
                    model.Email,
                    model.Password,
                    model.RememberMe,
                    lockoutOnFailure: true
                )
                : await _signInManager.PasswordSignInAsync(
                    user,
                    model.Password,
                    model.RememberMe,
                    lockoutOnFailure: true
                );

            if (result.Succeeded)
            {
                // Yalnızca güvenli bir yerel adrese yönlendiriyoruz.
                if (!string.IsNullOrEmpty(returnUrl) &&
                    Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Hesabınız geçici olarak kilitlendi."
                );
            }
            else
            {
                ModelState.AddModelError(
                    string.Empty,
                    "E-posta adresi veya parola hatalı."
                );
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(model);
        }

        // Yetkisi olmayan kullanıcılar için erişim reddi sayfasını gösterir.
        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // Kullanıcı oturumunu kapatır.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Login", "Account");
        }
    }
}
