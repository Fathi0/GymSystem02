using GymSystem.Contexts;
using GymSystem.Entites;
using System.Collections;
using System.Text.Json;

namespace GymSystem.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext,string seedPath,CancellationToken ct = default)
        {
            try
            {
                if (!dbContext.plans.Any())
                {
                    //Read Plans From Json File 
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", seedPath);
                    dbContext.plans.AddRange(plans);
                    await dbContext.SaveChangesAsync(ct);
                }

            }catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        private static IEnumerable<T> LoadDataFromJsonFile<T>(string fileName,string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Seed File Not Found");
            }
            var jsonData = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
           return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData) ?? [];
        }
    }
}
