using Microsoft.AspNetCore.Mvc.Rendering;
using VeriLimani.Panel.Models;

namespace VeriLimani.Panel.ViewModels
{
    // SolidCP kullanıcılarını yerel müşteri kayıtlarıyla eşleştirmek için kullanılır.
    public class SolidCpUserMappingViewModel
    {
        // Bridge servisinden gelen kullanıcı ve mevcut eşleştirme bilgileri.
        public List<SolidCpUserMappingRowViewModel> Users { get; set; } = new();

        // Eşleştirme açılır listesinde gösterilecek yerel müşteriler.
        public List<SelectListItem> Customers { get; set; } = new();
    }

    // Tek bir SolidCP kullanıcısının eşleştirme satırını temsil eder.
    public class SolidCpUserMappingRowViewModel
    {
        // SolidCP tarafındaki kullanıcı bilgileri.
        public SolidCpUser User { get; set; } = new();

        // Eşleştirilmiş yerel müşteri yoksa null kalır.
        public int? CustomerId { get; set; }
    }
}