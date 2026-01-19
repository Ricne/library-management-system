using LMS.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace LMS.Data
{
    public static class AdminSeed
    {
        public static async Task SeedAsync(IServiceProvider sp)
        {
            var db = sp.GetRequiredService<LmsDbContext>();
            var hasher = sp.GetRequiredService<IPasswordHasher<AdminAccount>>();

            if (!db.AdminAccount.Any())
            {
                var admin = new AdminAccount { Username = "admin", HoTen = "Administrator" };
                admin.PasswordHash = hasher.HashPassword(admin, "admin123");
                db.AdminAccount.Add(admin);
                await db.SaveChangesAsync();
            }
        }
    }
}
