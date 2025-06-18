using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using Stagetrack.Projects.Data;
using Stagetrack.Projects.Mapping;
using Stagetrack.Projects.Validators;
using Stagetrack.SharedKernel.DTOs;
using Stagetrack.SharedKernel.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddControllers()
    .AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<CreateProjectDtoValidator>());
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Stagetrack Projects API", Version = "v1" });
});

// Configure AutoMapper
builder.Services.AddAutoMapper(typeof(ProjectMappingProfile));

// Configure DbContext
builder.Services.AddDbContext<ProjectsDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Register services
builder.Services.AddScoped<IRepository<Stagetrack.SharedKernel.Models.Project>, ProjectRepository>();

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
            var url = "http://localhost:5180/swagger";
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
    var context = scope.ServiceProvider.GetRequiredService<ProjectsDbContext>();
    context.Database.EnsureCreated();

    // Seed initial data if the database is empty
    if (!context.Projects.Any())
    {
        context.Projects.AddRange(
            new Stagetrack.SharedKernel.Models.Project
            {
                Id = Guid.NewGuid(),
                Name = "Demo Project 1",
                Description = "This is a demo project",
                EcosystemId = "ECO-001",
                SystemId = "SYS-001",
                Status = Stagetrack.SharedKernel.Models.ProjectStatus.InProgress,
                Priority = Stagetrack.SharedKernel.Models.ProjectPriority.High,
                Budget = 50000.00m,
                CompanyId = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow
            },
            new Stagetrack.SharedKernel.Models.Project
            {
                Id = Guid.NewGuid(),
                Name = "Demo Project 2",
                Description = "Another demo project",
                EcosystemId = "ECO-002",
                SystemId = "SYS-002",
                Status = Stagetrack.SharedKernel.Models.ProjectStatus.Draft,
                Priority = Stagetrack.SharedKernel.Models.ProjectPriority.Medium,
                Budget = 25000.00m,
                CompanyId = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow
            },
            new Stagetrack.SharedKernel.Models.Project
            {
                Id = Guid.NewGuid(),
                Name = "Completed Project",
                Description = "A completed project for testing",
                EcosystemId = "ECO-003",
                SystemId = "SYS-003",
                Status = Stagetrack.SharedKernel.Models.ProjectStatus.Completed,
                Priority = Stagetrack.SharedKernel.Models.ProjectPriority.Critical,
                Budget = 100000.00m,
                CompanyId = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                CompletedAt = DateTime.UtcNow.AddDays(-5)
            },
            new Stagetrack.SharedKernel.Models.Project
            {
                Id = Guid.NewGuid(),
                Name = "On Hold Project",
                Description = "A project that is currently on hold",
                EcosystemId = "ECO-004",
                SystemId = "SYS-004",
                Status = Stagetrack.SharedKernel.Models.ProjectStatus.OnHold,
                Priority = Stagetrack.SharedKernel.Models.ProjectPriority.Low,
                Budget = 15000.00m,
                CompanyId = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow.AddDays(-15)
            }
        );
        context.SaveChanges();
    }
}

builder.WebHost.UseUrls("http://localhost:5180");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
