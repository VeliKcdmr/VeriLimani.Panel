
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace VeriLimani.Panel.Models
{
    // Müşterilerin ticari ve iletişim bilgilerini tutar
    public class Customer
    {
        // Müşteri kayıt numarası
        public int Id { get; set; }

        // Sistemdeki benzersiz müşteri numarası
        [Required]
        [MaxLength(30)]
        public string CustomerNumber { get; set; } = string.Empty;

        // Müşteri türü: Individual veya Company
        [Required]
        [MaxLength(20)]
        public string CustomerType { get; set; } = "Individual";

        // Bireysel müşteri bilgileri
        [MaxLength(100)]
        public string? FirstName { get; set; }

        [MaxLength(100)]
        public string? LastName { get; set; }

        // Kurumsal müşteri bilgileri
        [MaxLength(200)]
        public string? CompanyName { get; set; }

        // Vergi bilgileri
        [MaxLength(100)]
        public string? TaxOffice { get; set; }

        [MaxLength(30)]
        public string? TaxNumber { get; set; }

        // İletişim bilgileri
        [MaxLength(30)]
        public string? PhoneNumber { get; set; }

        [MaxLength(250)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(100)]
        public string? Country { get; set; }

        // Müşteri hesabının aktiflik durumu
        public bool IsActive { get; set; } = true;

        // Müşteri kayıt tarihi
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Müşterinin giriş yaparken kullandığı Identity hesabı
        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public IdentityUser? User { get; set; }

        // Müşteriyle eşleştirilen SolidCP kullanıcı bilgileri.
        // Henüz eşleştirme yapılmadıysa bu alanlar boş kalır.
        public int? SolidCpUserId { get; set; }

        [MaxLength(100)]
        public string? SolidCpUsername { get; set; }

    }
}
