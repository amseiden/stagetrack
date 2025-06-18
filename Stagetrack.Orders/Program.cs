using System.IdentityModel.Tokens.Jwt;
using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Stagetrack.Orders.Data;
using Stagetrack.Orders.Mapping;
using Stagetrack.Orders.Services;
using Stagetrack.Orders.Validators;
using Stagetrack.SharedKernel.DTOs;
using Stagetrack.SharedKernel.Interfaces;
using Stagetrack.SharedKernel.Models;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5182");

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation()
                .AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<CreateOrderDtoValidator>();

// Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Stagetrack Orders API", Version = "v1" });
});

// Configure AutoMapper
builder.Services.AddAutoMapper(typeof(OrderMappingProfile));

// Configure DbContext
builder.Services.AddDbContext<OrdersDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("OrdersConnection"));
});

// Configure JWT Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.ASCII.GetBytes(jwtSettings["Secret"] ?? throw new InvalidOperationException("JWT Secret not configured"));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwtSettings["Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// Register services
builder.Services.AddScoped<IRepository<Order>, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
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
            var url = "http://localhost:5182/swagger";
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
    var context = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
    context.Database.EnsureCreated();

    // Seed initial data if the database is empty
    if (!context.Orders.Any())
    {
        var companyId1 = Guid.NewGuid();
        var companyId2 = Guid.NewGuid();
        var userId = Guid.NewGuid();
        
        // Try to get valid inventory items from the inventory database
        var validInventoryItemIds = new List<Guid>();
        
        try
        {
            // Create a temporary connection to the inventory database to check for valid items
            var inventoryConnectionString = builder.Configuration.GetConnectionString("OrdersConnection")?.Replace("stagetrack_orders", "stagetrack_inventory");
            if (!string.IsNullOrEmpty(inventoryConnectionString))
            {
                var inventoryOptions = new DbContextOptionsBuilder<OrdersDbContext>()
                    .UseNpgsql(inventoryConnectionString)
                    .Options;
                
                using var inventoryContext = new OrdersDbContext(inventoryOptions);
                
                // Check if the inventory database exists and has items
                if (inventoryContext.Database.CanConnect())
                {
                    // Try to query inventory items (this will work if the table exists)
                    var inventoryItems = inventoryContext.Set<InventoryItem>()
                        .Where(i => i.IsActive)
                        .Take(2)
                        .Select(i => i.Id)
                        .ToList();
                    
                    validInventoryItemIds.AddRange(inventoryItems);
                }
            }
        }
        catch (Exception ex)
        {
            // Log the exception but continue with seeding orders without lines
            Console.WriteLine($"Warning: Could not connect to inventory database for seeding: {ex.Message}");
        }

        // Create inbound order
        var inboundOrder = new Order
        {
            Id = Guid.NewGuid(),
            OrderNumber = "INB-2024-001",
            Type = OrderType.Inbound,
            Status = OrderStatus.Pending,
            SourceCompanyId = companyId1,
            DestinationCompanyId = companyId2,
            ExpectedArrivalDate = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow.AddDays(-5),
            UpdatedAt = DateTime.UtcNow.AddDays(-5),
            CreatedByUserId = userId,
            Barcode = "INB001",
            IsCancelled = false
        };

        var inboundOrderEvent = new OrderEvent
        {
            Id = Guid.NewGuid(),
            OrderId = inboundOrder.Id,
            Timestamp = inboundOrder.CreatedAt,
            Action = "Order Created",
            Note = "Inbound order created for electronics",
            UserId = userId
        };

        // Create outbound order
        var outboundOrder = new Order
        {
            Id = Guid.NewGuid(),
            OrderNumber = "OUT-2024-001",
            Type = OrderType.Outbound,
            Status = OrderStatus.Picked,
            SourceCompanyId = companyId2,
            DestinationCompanyId = companyId1,
            PlannedShipDate = DateTime.UtcNow.AddDays(3),
            CreatedAt = DateTime.UtcNow.AddDays(-10),
            UpdatedAt = DateTime.UtcNow.AddDays(-2),
            CreatedByUserId = userId,
            Barcode = "OUT001",
            IsCancelled = false
        };

        var outboundOrderEvent1 = new OrderEvent
        {
            Id = Guid.NewGuid(),
            OrderId = outboundOrder.Id,
            Timestamp = outboundOrder.CreatedAt,
            Action = "Order Created",
            Note = "Outbound order created for frozen food",
            UserId = userId
        };

        var outboundOrderEvent2 = new OrderEvent
        {
            Id = Guid.NewGuid(),
            OrderId = outboundOrder.Id,
            Timestamp = outboundOrder.UpdatedAt,
            Action = "Status Changed: Pending → Picked",
            Note = "Order picked for shipping",
            UserId = userId
        };

        // Add orders and events to context
        context.Orders.AddRange(inboundOrder, outboundOrder);
        context.OrderEvents.AddRange(inboundOrderEvent, outboundOrderEvent1, outboundOrderEvent2);

        // Only create order lines if we have valid inventory item IDs
        if (validInventoryItemIds.Count >= 1)
        {
            var inboundOrderLine = new OrderLine
            {
                Id = Guid.NewGuid(),
                OrderId = inboundOrder.Id,
                InventoryItemId = validInventoryItemIds[0],
                QuantityOrdered = 10,
                QuantityProcessed = 0
            };
            context.OrderLines.Add(inboundOrderLine);
        }

        if (validInventoryItemIds.Count >= 2)
        {
            var outboundOrderLine = new OrderLine
            {
                Id = Guid.NewGuid(),
                OrderId = outboundOrder.Id,
                InventoryItemId = validInventoryItemIds[1],
                QuantityOrdered = 5,
                QuantityProcessed = 5
            };
            context.OrderLines.Add(outboundOrderLine);
        }
        
        context.SaveChanges();
        
        Console.WriteLine($"Orders seeded successfully. Created {context.Orders.Count()} orders with {context.OrderLines.Count()} order lines.");
    }
}

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
