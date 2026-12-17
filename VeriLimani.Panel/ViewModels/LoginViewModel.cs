
using System.ComponentModel.DataAnnotations;

namespace VeriLimani.Panel.ViewModels
{
    // Yönetici ve kullanıcı giriş formunun veri modelidir
    public class LoginViewModel
    {
        // Kullanıcının e-posta adresi
        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string Email { get; set; } = string.Empty;

        // Kullanıcının parolası
        [Required(ErrorMessage = "Parola zorunludur.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        // Oturumun açık kalmasını sağlar
        public bool RememberMe { get; set; }
    }
}
