
using System.ComponentModel.DataAnnotations;

namespace VeriLimani.Panel.ViewModels
{
    // Müşteri düzenleme formunun veri modelidir
    public class CustomerEditViewModel
    {
        public int Id { get; set; }

        // Müşteri türü: Individual veya Company
        [Required(ErrorMessage = "Müşteri türü zorunludur.")]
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
    }
}
