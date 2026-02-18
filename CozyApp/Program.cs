using Microsoft.EntityFrameworkCore;
using CozyComfortApp.Models;
using CozyComfortApp.Services;
using CozyComfortApp.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Adding the services required for the MVC system and Views
builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 2. f the Client app needs its own Database (e.g. for Cart data)
builder.Services.AddDbContext<CozyDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3.. Connecting the HttpClient and Service to communicate with the API (CozyService)
builder.Services.AddHttpClient<ManufacturerService>(client =>
{
    // Provide the URL where your CozyService (API) runs here4. Setting up the HTTP Request Pipeline.
    client.BaseAddress = new Uri("http://localhost:5145/"); 
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

var app = builder.Build();

// 4.Setting up the HTTP Request Pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession();

app.UseRouting();

app.UseAuthorization();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<CozyDbContext>();
        // Apply pending migrations automatically
        context.Database.Migrate();
        Console.WriteLine("✅ Database Connection Success!");

        // Seed default data
        DbSeeder.Seed(context);
    }
    catch (Exception ex)
    {
        Console.WriteLine("❌ Database Connection Failed: " + ex.Message);
    }
}

// Setting up the Default Route (to display the Home page first)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();