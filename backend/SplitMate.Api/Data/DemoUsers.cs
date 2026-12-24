using SplitMate.Api.Entities;

namespace SplitMate.Api.Data;

// Development only: gives an empty database three users to test with, because registration comes in Phase 3.
public static class DemoUsers
{
    public static async Task AddIfEmptyAsync(AppDbContext db)
    {
        if (db.Users.Any())
            return;

        foreach (var name in new[] { "Asha", "Ravi", "Meera" })
        {
            db.Users.Add(new User
            {
                Name = name,
                Email = $"{name.ToLowerInvariant()}@example.com",
                PasswordHash = "not-set",
                CreatedAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync(); // One at a time, so the ids follow this order.
        }
    }
}
