using EC.Domain.Entities;
using EC.Infrastructure.Persistence.Contexts;

namespace EC.Infrastructure.Persistence.Seed;

public static class DbInitializer
{
    public static async Task SeedAsync(
        ApplicationDbContext context)
    {
        if (context.Roles.Any())
            return;

        context.Roles.AddRange(
            new Role
            {
                Name = "SuperAdmin"
            },
            new Role
            {
                Name = "Admin"
            },
            new Role
            {
                Name = "Customer"
            });

        await context.SaveChangesAsync();
    }
}
