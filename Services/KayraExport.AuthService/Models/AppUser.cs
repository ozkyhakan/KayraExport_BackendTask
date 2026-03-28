using Microsoft.AspNetCore.Identity;

namespace KayraExport.AuthService.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}