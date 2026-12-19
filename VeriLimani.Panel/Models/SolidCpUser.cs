
namespace VeriLimani.Panel.Models
{
    // SolidCP Bridge servisinden gelen kullanıcı bilgilerini temsil eder.
    public class SolidCpUser
    {
        // SolidCP kullanıcı kimliği.
        public int UserId { get; set; }

        // Kullanıcı adı.
        public string Username { get; set; } = string.Empty;

        // Kullanıcının adı.
        public string FirstName { get; set; } = string.Empty;

        // Kullanıcının soyadı.
        public string LastName { get; set; } = string.Empty;

        // E-posta adresi.
        public string Email { get; set; } = string.Empty;

        // SolidCP rol kimliği.
        public int RoleId { get; set; }

        // SolidCP hesap durum kimliği.
        public int StatusId { get; set; }

        // Kullanıcının bağlı olduğu yönetici.
        public string OwnerUsername { get; set; } = string.Empty;

        // Kullanıcının paket sayısı.
        public int PackagesNumber { get; set; }
    }
}
