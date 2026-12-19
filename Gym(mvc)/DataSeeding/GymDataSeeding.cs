using Gym_mvc_.Contexts;
using Gym_mvc_.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Gym_mvc_.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(
            GymDBContext dbContext,
            string seedFilesPath,
            ILogger logger,
            CancellationToken ct = default)
        {
            try
            {
                if (!await dbContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<Plan>(
                        "plans.json", seedFilesPath);

                    if (plans.Count > 0)
                    {
                        dbContext.Plans.AddRange(plans);

                        logger.LogInformation(
                            "Seeded {Count} plans.", plans.Count);
                    }
                }

                if (dbContext.ChangeTracker.HasChanges())
                    await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Gym data seeding failed.");
                throw;
            }
        }

        private static List<T> LoadDataFromJsonFile<T>(
            string fileName, string FolderName)
        {
            var filePath = Path.Combine(FolderName, fileName);

            if (!File.Exists(filePath))
                throw new FileNotFoundException(
                    $"Seed data file not found: {fileName}");

            var data = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };

            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];
        }
    }
}