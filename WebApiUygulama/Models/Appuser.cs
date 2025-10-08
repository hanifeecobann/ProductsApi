using Microsoft.AspNetCore.Identity;

namespace WebApiUygulama.Models
{
    public class Appuser:IdentityUser<int>
    {
        public string FullName { get; set; } = null!;
        public DateTime DateAdded { get; set; }
    }
}
