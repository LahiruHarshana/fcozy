using Microsoft.EntityFrameworkCore;
using CozyService.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Adding a Database Connection (Using SQL Server)
builder.Services.AddDbContext<CozyDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Adding Controllers to the System
builder.Services.AddControllers();

// 3. Setting up Swagger UI 
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 4. Setting up the HTTP Request Pipeline
if (app.Environment.IsDevelopment())
{
    // Swagger is only shown in Development mode
    app.UseSwagger();
    app.UseSwaggerUI(c => 
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Cozy Comfort API V1");
    });
}

// Apply migrations & seed data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<CozyDbContext>();
        context.Database.Migrate();
        Console.WriteLine("✅ CozyService Database Ready!");

        DbSeeder.Seed(context);
    }
    catch (Exception ex)
    {
        Console.WriteLine("❌ CozyService DB Failed: " + ex.Message);
    }
}

// Security and Routing Settings
app.UseHttpsRedirection();
app.UseAuthorization();

// Mapping Controllers
app.MapControllers();

app.Run();