namespace E_LEARNP.Models
{
    public class Admin
    {
        public int Id { get; set; }

        // 🔑 Login credentials
        public string Username { get; set; }
        public string PasswordHash { get; set; }

        // 👤 Profile
        public string FullName { get; set; }

        // 📞 Optional contact info
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }

        // 🏫 Multi-school awareness
        public int SchoolId { get; set; }
        public School School { get; set; }

        // 🔒 Role management (optional)
        public string Role { get; set; } = "Admin";
    }
}
