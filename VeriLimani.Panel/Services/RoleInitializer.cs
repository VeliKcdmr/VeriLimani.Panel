
using Microsoft.AspNetCore.Identity;
using VeriLimani.Panel.Models;

namespace VeriLimani.Panel.Services
{
    // Uygulamanın başlangıcında gerekli rolleri oluşturur
    public class RoleInitializer
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public RoleInitializer(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        // Tanımlı rollerin veritabanında bulunmasını sağlar
        public async Task InitializeAsync()
        {
            string[] roles =
            {
                UserRoles.Admin,
                UserRoles.Personel,
                UserRoles.Support,
                UserRoles.Customer
            };

            foreach (string role in roles)
            {
                // Rol daha önce oluşturulmamışsa yeni rol oluştur
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }
    }
}
