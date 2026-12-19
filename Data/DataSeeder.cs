using Microsoft.EntityFrameworkCore;
using WebAppApi.Models;

namespace WebAppApi.Data;

public static class DataSeeder
{
    public static async Task SeedDataAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (!await db.Campuses.AnyAsync())
        {
            db.Campuses.AddRange(
                new Campus { Code = "MAIN", Name = "Main Campus", Address = "Phnom Penh", Active = true },
                new Campus { Code = "BTB", Name = "Battambang Campus", Address = "Battambang", Active = true });
        }

        if (!await db.RoomTypes.AnyAsync())
        {
            db.RoomTypes.AddRange(
                new RoomType { Code = "LEC", Name = "Lecture Room", Active = true },
                new RoomType { Code = "LAB", Name = "Computer Lab", Active = true });
        }

        await db.SaveChangesAsync();
    }
}