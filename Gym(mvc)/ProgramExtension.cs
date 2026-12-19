using Gym_mvc_.Contexts;
using Gym_mvc_.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace Gym_mvc_
{
    public static class ProgramExtensions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider
                .GetRequiredService<GymDBContext>();

            var logger = scope.ServiceProvider
                .GetRequiredService<ILogger<Program>>();

            var pending = (await dbContext.Database
                .GetPendingMigrationsAsync()).ToList();

            if (pending.Count > 0)
            {
                logger.LogInformation(
                    "Applying {count} pending migrations...", pending.Count);

                await dbContext.Database.MigrateAsync();
            }

            var seedPath = Path.Combine(
                app.Environment.ContentRootPath, "wwwroot", "Files");

            await GymDataSeeding.SeedAsync(dbContext, seedPath, logger);
        }
    }
}