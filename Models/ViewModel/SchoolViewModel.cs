using Microsoft.AspNetCore.Http;

namespace E_LEARNP.Models.ViewModel
{
    public class SchoolViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public IFormFile LogoFile { get; set; }
        public byte[] ExistingLogo { get; set; }
    }
}
