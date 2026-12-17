
using Microsoft.AspNetCore.Identity;
using VeriLimani.Panel.Models;

namespace VeriLimani.Panel.Services
{
    // İlk yönetici hesabını ve rollerini oluşturur
    public class AdminInitializer
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;

        public AdminInitializer(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
        }

        // Gerekli rolleri ve ilk yönetici hesabını oluşturur
        public async Task InitializeAsync()
        {
            // Önce sistem rollerinin varlığını kontrol ediyoruz
            string[] roles =
            {
                UserRoles.Admin,
                UserRoles.Personel,
                UserRoles.Support,
                UserRoles.Customer
            };

            foreach (string role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    var roleResult = await _roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!roleResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                            "Rol oluşturulamadı: " +
                            string.Join(", ", roleResult.Errors.Select(e => e.Description))
                        );
                    }
                }
            }

            // Yönetici bilgilerini güvenli yapılandırmadan alıyoruz
            string? email = _configuration["AdminAccount:Email"];
            string? password = _configuration["AdminAccount:Password"];

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Yönetici e-posta veya parola ayarı bulunamadı."
                );
            }

            // E-posta adresine göre yönetici hesabını arıyoruz
            var adminUser = await _userManager.FindByEmailAsync(email);

            // Hesap yoksa oluşturuyoruz
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var createResult = await _userManager.CreateAsync(
                    adminUser, password);

                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Yönetici hesabı oluşturulamadı: " +
                        string.Join(", ", createResult.Errors.Select(e => e.Description))
                    );
                }
            }

            // Yönetici hesabının Admin rolünde olmasını sağlıyoruz
            if (!await _userManager.IsInRoleAsync(adminUser, UserRoles.Admin))
            {
                var roleResult = await _userManager.AddToRoleAsync(
                    adminUser, UserRoles.Admin);

                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Yönetici rolü atanamadı."
                    );
                }
            }
        }
    }
}
