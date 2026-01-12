using System.Linq;
using WebApplication.Data;
using WebApplication.Services;
using WebApplication.Services.Models;

public static class DbSeeder
{
    public static void Seed(InterviewTestDbContext context)
    {
        if (!context.Manufacturers.Any())
        {
            context.Manufacturers.AddRange(Db.GetManufacturers());
            context.SaveChanges();
        }

        if (!context.VehicleModels.Any())
        {
            context.VehicleModels.AddRange(Db.GetModels());
            context.SaveChanges();
        }
    }
}