namespace VeriLimani.Panel.ViewModels
{
    // Yönetim paneli ana sayfasında gösterilen gerçek müşteri istatistiklerini taşır.
    public class DashboardViewModel
    {
        // Sistemde kayıtlı toplam müşteri sayısı.
        public int TotalCustomers { get; set; }

        // Giriş yapmasına izin verilen aktif müşteri sayısı.
        public int ActiveCustomers { get; set; }

        // Girişi engellenen pasif müşteri sayısı.
        public int InactiveCustomers { get; set; }

        // İçinde bulunulan ayda oluşturulan müşteri sayısı.
        public int CustomersThisMonth { get; set; }
    }
}