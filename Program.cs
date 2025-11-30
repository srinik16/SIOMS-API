using Microsoft.EntityFrameworkCore;
using SIOMS.Data;
using SIOMS.Models;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Use controllers with views so the existing Home controller and views work,
// and also keep API controllers available.
builder.Services.AddControllersWithViews()
    .AddJsonOptions(opts =>
    {
        // Allow enum values to be specified as strings like "Pending" in JSON payloads
        opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        opts.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        // Handle circular references: preserve references and track objects already serialized
        opts.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// Configure EF Core DbContext using SQL Server. The connection string uses SIOMSdb.
var connectionString = builder.Configuration.GetConnectionString("SIOMSdb") ??
    "Server=(localdb)\\mssqllocaldb;Database=SIOMSdb;Trusted_Connection=True;MultipleActiveResultSets=true";
builder.Services.AddDbContext<SIOMS.Data.SiomsDbContext>(options =>
    options.UseSqlServer(connectionString));

// Register data abstraction used by OrdersController
builder.Services.AddScoped<IOrdersData, OrdersEfData>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Map attribute-routed API controllers
app.MapControllers();

// Map the default conventional route so MVC controllers with views (like HomeController)
// and their views are reachable at the root path (/)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Ensure EF database is available and seed with sample data if empty
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SIOMS.Data.SiomsDbContext>();
    var logger = scope.ServiceProvider.GetService<ILogger<Program>>();

    try
    {
        if (app.Environment.IsDevelopment())
        {
            // For development: ensure schema exists without deleting data
            db.Database.EnsureCreated();

            // Seed sample data only if tables are empty
            if (!db.Customers.Any())
            {
                logger?.LogInformation("Seeding sample Customers...");
                db.Customers.AddRange(
                    new Customer { Name = "Acme Corp", Email = "contact@acme.com", Phone = "+1234567890", IsActive = true },
                    new Customer { Name = "Tech Solutions Inc", Email = "info@techsol.com", Phone = "+0987654321", IsActive = true },
                    new Customer { Name = "Global Industries", Email = "sales@global.com", Phone = "+1122334455", IsActive = false }
                );
                await db.SaveChangesAsync();
            }

            if (!db.Products.Any())
            {
                logger?.LogInformation("Seeding sample Products...");
                db.Products.AddRange(
                    new Product { Name = "Widget", Category = "General", UnitPrice = 25.00m, StockQuantity = 100, CreatedDate = DateTime.UtcNow },
                    new Product { Name = "Gadget", Category = "Electronics", UnitPrice = 50.00m, StockQuantity = 50, CreatedDate = DateTime.UtcNow },
                    new Product { Name = "Tool", Category = "Hardware", UnitPrice = 35.00m, StockQuantity = 75, CreatedDate = DateTime.UtcNow },
                    new Product { Name = "Component", Category = "Parts", UnitPrice = 15.00m, StockQuantity = 200, CreatedDate = DateTime.UtcNow }
                );
                await db.SaveChangesAsync();
            }
        }
        else
        {
            // In production use migrations
            db.Database.Migrate();
        }
    }
    catch (Exception ex)
    {
        logger?.LogError(ex, "Error initializing database");
    }
}

app.Run();
