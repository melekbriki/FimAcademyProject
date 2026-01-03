using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FIMAcademy.Data;
using FIMAcademy.Models;

var builder = WebApplication.CreateBuilder(args);

// ===== Configure DbContext =====
builder.Services.AddDbContext<FIMAcademyDbContext>(options =>
 options.UseSqlServer(
 builder.Configuration.GetConnectionString("DefaultConnection"),
 sqlOptions => sqlOptions.EnableRetryOnFailure()
 )
);

builder.Services.AddIdentity<User, IdentityRole>()
 .AddEntityFrameworkStores<FIMAcademyDbContext>()
 .AddDefaultTokenProviders();


// ===== Add MVC/Razor/Swagger =====
builder.Services.AddControllers();
builder.Services.AddRazorPages();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ===== Apply EF Core migrations at startup =====
using (var scope = app.Services.CreateScope())
{
 var services = scope.ServiceProvider;
 try
 {
 var context = services.GetRequiredService<FIMAcademyDbContext>();
 context.Database.Migrate(); // Ensure tables exist
 }
 catch (Exception ex)
 {
 var logger = services.GetRequiredService<ILogger<Program>>();
 logger.LogError(ex, "An error occurred while migrating or initializing the database.");
 throw;
 }
}


// ===== Middleware =====
if (app.Environment.IsDevelopment())
{
 app.UseSwagger();
 app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapRazorPages();
app.Run();
