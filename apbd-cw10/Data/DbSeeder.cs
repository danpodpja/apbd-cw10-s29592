using apbd_cw10.Models;
using apbd_cw10.Services;

namespace apbd_cw10.Data;

public static class DbSeeder
{
    private const string AdminEmail = "admin@example.com";
    private const string AdminPassword = "Admin@12345";

    public static void SeedAdmin(AppDbContext db, PasswordHasher passwordHasher)
    {
        if (db.AppUsers.Any(u => u.Email == AdminEmail))
        {
            return;
        }

        db.AppUsers.Add(new AppUser
        {
            Email = AdminEmail,
            PasswordHash = passwordHasher.Hash(AdminPassword),
            Role = "Admin",
            CreatedAt = DateTime.UtcNow
        });
        db.SaveChanges();
    }
}
