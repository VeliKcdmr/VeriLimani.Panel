
using System.ComponentModel.DataAnnotations;

namespace VeriLimani.Panel.ViewModels
{
    // Yeni müşteri kayıt formunun veri modelidir
    public class CustomerCreateViewModel
    {
        [Required(ErrorMessage = "Müşteri türü seçilmelidir.")]
        public string CustomerType { get; set; } = "Individual";

        [MaxLength(100)]
        public string? FirstName { get; set; }

        [MaxLength(100)]
        public string? LastName { get; set; }

        [MaxLength(200)]
        public string? CompanyName { get; set; }

        [MaxLength(100)]
        public string? TaxOffice { get; set; }

        [MaxLength(30)]
        public string? TaxNumber { get; set; }

        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [MaxLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [MaxLength(30)]
        public string PhoneNumber { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(100)]
        public string? Country { get; set; }

        [Required(ErrorMessage = "Geçici parola zorunludur.")]
        [MinLength(8, ErrorMessage = "Parola en az 8 karakter olmalıdır.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
