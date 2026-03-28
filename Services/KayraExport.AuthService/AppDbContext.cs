using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using KayraExport.AuthService.Models;

namespace KayraExport.AuthService
{
    // IdentityDbContext kullanarak hazır kullanıcı tablolarını (AspNetUsers vb.) otomatik alıyoruz
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}