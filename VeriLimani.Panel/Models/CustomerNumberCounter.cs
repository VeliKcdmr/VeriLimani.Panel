
namespace VeriLimani.Panel.Models
{
    // Bireysel ve kurumsal müşteri numaralarını ayrı ayrı takip eder
    public class CustomerNumberCounter
    {
        // Sayaç türü: Bireysel veya Kurumsal
        public string CustomerType { get; set; } = string.Empty;

        // Bu müşteri türünde kullanılan son numara
        public int LastNumber { get; set; }
    }
}
