using VeriLimani.Panel.Models;

namespace VeriLimani.Panel.ViewModels
{
    // Müşteri listesi ve sayfalama bilgilerini birlikte taşır.
    public class CustomerListViewModel
    {
        // Geçerli sayfada gösterilecek müşteri kayıtları.
        public List<Customer> Customers { get; set; } = new();

        // Arama alanında kullanılan ifade.
        public string? Search { get; set; }

        // Kullanıcının görüntülediği geçerli sayfa.
        public int PageNumber { get; set; }

        // Her sayfada gösterilecek kayıt sayısı.
        public int PageSize { get; set; }

        // Arama sonucunda bulunan toplam kayıt sayısı.
        public int TotalCount { get; set; }

        // Toplam sayfa sayısını hesaplar.
        public int TotalPages =>
            (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
