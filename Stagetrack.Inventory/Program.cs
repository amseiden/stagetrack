using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Stagetrack.Inventory.Data;
using Stagetrack.Inventory.Mapping;
using Stagetrack.Inventory.Validators;
using Stagetrack.SharedKernel.Interfaces;
using Stagetrack.SharedKernel.Models;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5181");

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation()
                .AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<CreateInventoryItemDtoValidator>();

// Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Stagetrack Inventory API", Version = "v1" });
});

// Configure AutoMapper
builder.Services.AddAutoMapper(typeof(InventoryMappingProfile));

// Configure DbContext
builder.Services.AddDbContext<InventoryDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("InventoryConnection"));
});

// Register services
builder.Services.AddScoped<IRepository<InventoryItem>, InventoryRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Auto-open Swagger UI in development
if (app.Environment.IsDevelopment())
{
    // Wait a moment for the app to start, then open Swagger
    _ = System.Threading.Tasks.Task.Run(async () =>
    {
        await System.Threading.Tasks.Task.Delay(2000); // Wait 2 seconds for app to start
        try
        {
            var url = "http://localhost:5181/swagger";
            if (OperatingSystem.IsWindows())
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            else if (OperatingSystem.IsMacOS())
            {
                System.Diagnostics.Process.Start("open", url);
            }
            else if (OperatingSystem.IsLinux())
            {
                System.Diagnostics.Process.Start("xdg-open", url);
            }
        }
        catch
        {
            // Ignore any errors when trying to open browser
        }
    });
}

// Ensure database is created and seed initial data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
    context.Database.EnsureCreated();

    // Seed initial data if the database is empty
    if (!context.InventoryItems.Any())
    {
        var companyId1 = Guid.NewGuid();
        var companyId2 = Guid.NewGuid();
        
        context.InventoryItems.AddRange(
            new InventoryItem
            {
                Id = Guid.NewGuid(),
                Name = "Electronics Box - Standard",
                SKU = "ELEC-BOX-001",
                Description = "Standard electronics packaging box for sensitive components",
                LengthMm = 300,
                WidthMm = 200,
                HeightMm = 150,
                WeightKg = 2.5,
                StorageTemperatureMinC = 15.0,
                StorageTemperatureMaxC = 25.0,
                ExpirationDate = DateTime.UtcNow.AddYears(2),
                EntryDate = DateTime.UtcNow.AddDays(-30),
                BatchNumber = "BATCH-2024-001",
                HandlingInstructions = "Handle with care. Keep dry and avoid direct sunlight.",
                PalletType = "EURO",
                MaxStackingHeightMm = 1200,
                Barcode = "1234567890123",
                RfidTag = "RFID-ELEC-001",
                OwnerCompanyId = companyId1,
                CompanyId = companyId1,
                Category = "Electronics",
                QuantityOnHand = 150,
                UnitPrice = 25.50m,
                ReorderPoint = 50,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new InventoryItem
            {
                Id = Guid.NewGuid(),
                Name = "Frozen Food Container",
                SKU = "FOOD-FROZEN-001",
                Description = "Insulated container for frozen food storage and transport",
                LengthMm = 400,
                WidthMm = 300,
                HeightMm = 250,
                WeightKg = 5.0,
                StorageTemperatureMinC = -20.0,
                StorageTemperatureMaxC = -18.0,
                ExpirationDate = DateTime.UtcNow.AddMonths(6),
                EntryDate = DateTime.UtcNow.AddDays(-15),
                BatchNumber = "BATCH-2024-002",
                HandlingInstructions = "Maintain temperature below -18°C. Do not stack above 800mm.",
                PalletType = "ISO",
                MaxStackingHeightMm = 800,
                Barcode = "9876543210987",
                RfidTag = "RFID-FOOD-001",
                OwnerCompanyId = companyId2,
                CompanyId = companyId2,
                Category = "Food & Beverage",
                QuantityOnHand = 75,
                UnitPrice = 45.00m,
                ReorderPoint = 25,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new InventoryItem
            {
                Id = Guid.NewGuid(),
                Name = "Electronics Box - Premium",
                SKU = "ELEC-BOX-002",
                Description = "Premium electronics packaging box with enhanced protection",
                LengthMm = 350,
                WidthMm = 250,
                HeightMm = 180,
                WeightKg = 3.0,
                StorageTemperatureMinC = 18.0,
                StorageTemperatureMaxC = 22.0,
                ExpirationDate = DateTime.UtcNow.AddYears(3),
                EntryDate = DateTime.UtcNow.AddDays(-10),
                BatchNumber = "BATCH-2024-003",
                HandlingInstructions = "Premium handling required. Anti-static protection needed.",
                PalletType = "EURO",
                MaxStackingHeightMm = 1000,
                Barcode = "4567891234567",
                RfidTag = "RFID-ELEC-002",
                OwnerCompanyId = companyId1,
                CompanyId = companyId1,
                Category = "Electronics",
                QuantityOnHand = 200,
                UnitPrice = 35.75m,
                ReorderPoint = 75,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new InventoryItem
            {
                Id = Guid.NewGuid(),
                Name = "Pharmaceutical Container",
                SKU = "PHARMA-CONTAINER-001",
                Description = "Temperature-controlled container for pharmaceutical products",
                LengthMm = 500,
                WidthMm = 400,
                HeightMm = 300,
                WeightKg = 8.0,
                StorageTemperatureMinC = 2.0,
                StorageTemperatureMaxC = 8.0,
                ExpirationDate = DateTime.UtcNow.AddYears(1),
                EntryDate = DateTime.UtcNow.AddDays(-5),
                BatchNumber = "BATCH-2024-004",
                HandlingInstructions = "Critical temperature control. Monitor continuously.",
                PalletType = "ISO",
                MaxStackingHeightMm = 600,
                Barcode = "7891234567890",
                RfidTag = "RFID-PHARMA-001",
                OwnerCompanyId = companyId2,
                CompanyId = companyId2,
                Category = "Pharmaceuticals",
                QuantityOnHand = 25,
                UnitPrice = 120.00m,
                ReorderPoint = 10,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new InventoryItem
            {
                Id = Guid.NewGuid(),
                Name = "Automotive Parts Box",
                SKU = "AUTO-PARTS-001",
                Description = "Heavy-duty container for automotive parts and components",
                LengthMm = 600,
                WidthMm = 450,
                HeightMm = 350,
                WeightKg = 12.0,
                StorageTemperatureMinC = 10.0,
                StorageTemperatureMaxC = 30.0,
                ExpirationDate = DateTime.UtcNow.AddYears(5),
                EntryDate = DateTime.UtcNow.AddDays(-20),
                BatchNumber = "BATCH-2024-005",
                HandlingInstructions = "Heavy items. Use appropriate lifting equipment.",
                PalletType = "EURO",
                MaxStackingHeightMm = 1500,
                Barcode = "3216549873210",
                RfidTag = "RFID-AUTO-001",
                OwnerCompanyId = companyId1,
                CompanyId = companyId1,
                Category = "Automotive",
                QuantityOnHand = 300,
                UnitPrice = 18.25m,
                ReorderPoint = 100,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        );
        context.SaveChanges();
    }
}

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
