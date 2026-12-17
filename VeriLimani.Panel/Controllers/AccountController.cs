
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeriLimani.Panel.ViewModels;

namespace VeriLimani.Panel.Controllers
{
    // Kullanıcı giriş ve çıkış işlemlerini yönetir
    public class AccountController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;

        public AccountController(SignInManager<IdentityUser> signInManager)
        {
            _signInManager = signInManager;
        }

        // Giriş ekranını gösterir
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // Kullanıcı giriş işlemini gerçekleştirir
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

            // E-posta ve parola bilgilerini kontrol ediyoruz
            var result = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: true
            );

            if (result.Succeeded)
            {
                // Güvenli bir yerel adrese yönlendiriyoruz
                if (!string.IsNullOrEmpty(returnUrl) &&
                    Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty,
                    "Hesabınız geçici olarak kilitlendi.");
            }
            else
            {
                ModelState.AddModelError(string.Empty,
                    "E-posta adresi veya parola hatalı.");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(model);
        }

        // Kullanıcı oturumunu kapatır
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Login", "Account");
        }
    }
}
