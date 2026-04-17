using LoanSystem.Domain.Entities;
using LoanSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LoanSystem.Infrastructure.Persistence;

public static class DbInitializer
{
    public const string AdminEmail = "admin@test.com";
    public const string UserEmail = "usuario@test.com";
    public const string DefaultPassword = "123";

    // HasData no sirve aquí: BCrypt.HashPassword usa salt aleatorio y HasData exige valores constantes.
    public static async Task SeedAsync(LoanDbContext context, bool recreate = false)
    {
        if (recreate)
        {
            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();
        }
        else
        {
            await context.Database.EnsureCreatedAsync();
        }

        var anyUser = await context.Users.AnyAsync();
        if (anyUser)
        {
            return;
        }

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(DefaultPassword);

        var admin = User.Create(AdminEmail, passwordHash, "Admin Admin", UserRole.Admin);
        var regular = User.Create(UserEmail, passwordHash, "Usuario Demo", UserRole.User);

        await context.Users.AddRangeAsync(admin, regular);
        await context.SaveChangesAsync();
    }
}
