using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace FIMAcademy.Data
{
 public class FIMAcademyDbContextFactory : IDesignTimeDbContextFactory<FIMAcademyDbContext>
 {
 public FIMAcademyDbContext CreateDbContext(string[] args)
 {
 var basePath = Directory.GetCurrentDirectory();
 // when running from PMC the current directory may be the project directory
 var builder = new ConfigurationBuilder()
 .SetBasePath(basePath)
 .AddJsonFile("appsettings.json", optional: true)
 .AddJsonFile("appsettings.Development.json", optional: true)
 .AddEnvironmentVariables();

 var config = builder.Build();
 var connectionString = config.GetConnectionString("DefaultConnection")
 ?? "Server=(localdb)\\MSSQLLocalDB;Database=FIMAcademyDb;Trusted_Connection=True;";

 var optionsBuilder = new DbContextOptionsBuilder<FIMAcademyDbContext>();
 optionsBuilder.UseSqlServer(connectionString);

 return new FIMAcademyDbContext(optionsBuilder.Options);
 }
 }
}
