using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using RailCar.Core.Models.Entities;

namespace RailCar.DataStore;

public static class DbSeeder
{
    public static async Task SeedCitiesAsync(RailCarDbContext context)
    {
        if (await context.Cities.AnyAsync())
            return;

        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        var cities = new List<City>();
        var citiesFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "reference", "canadian_cities.xlsx");
        
        if (File.Exists(citiesFilePath))
        {
            using (var package = new ExcelPackage(new FileInfo(citiesFilePath)))
            {
                var worksheet = package.Workbook.Worksheets[0];
                var rowCount = worksheet.Dimension?.Rows ?? 0;

                // Read cities from Excel (assuming headers in row 1)
                // Columns: Id, Name, Province, TimeZone
                for (int row = 2; row <= rowCount; row++)
                {
                    var idText = worksheet.Cells[row, 1].Text;
                    var name = worksheet.Cells[row, 2].Text;
                    var province = worksheet.Cells[row, 3].Text;
                    var timeZone = worksheet.Cells[row, 4].Text;

                    if (string.IsNullOrWhiteSpace(name) || !int.TryParse(idText, out var id))
                        continue;

                    cities.Add(new City
                    {
                        Id = id,
                        Name = name,
                        Province = province,
                        TimeZone = timeZone
                    });
                }
            }
        }
        
        // Fallback to sample data if file not found or empty
        if (cities.Count == 0)
        {
            cities = new List<City>
            {
                new City { Name = "Vancouver", Province = "BC", TimeZone = "America/Vancouver" },
                new City { Name = "Calgary", Province = "AB", TimeZone = "America/Edmonton" },
                new City { Name = "Edmonton", Province = "AB", TimeZone = "America/Edmonton" },
                new City { Name = "Winnipeg", Province = "MB", TimeZone = "America/Winnipeg" },
                new City { Name = "Toronto", Province = "ON", TimeZone = "America/Toronto" },
                new City { Name = "Ottawa", Province = "ON", TimeZone = "America/Toronto" },
                new City { Name = "Montreal", Province = "QC", TimeZone = "America/Toronto" },
                new City { Name = "Quebec City", Province = "QC", TimeZone = "America/Toronto" },
                new City { Name = "Halifax", Province = "NS", TimeZone = "America/Halifax" },
                new City { Name = "St. John's", Province = "NL", TimeZone = "America/St_Johns" },
            };
        }

        // Use raw SQL to insert cities with explicit IDs to match the Excel file
        foreach (var city in cities)
        {
            await context.Database.ExecuteSqlRawAsync(
                "INSERT INTO Cities (Id, Name, Province, TimeZone) VALUES ({0}, {1}, {2}, {3})",
                city.Id, city.Name, city.Province, city.TimeZone);
        }
    }
}
