using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Stagetrack.Tasks.Data;
using Stagetrack.Tasks.Mapping;
using Stagetrack.Tasks.Validators;
using Stagetrack.SharedKernel.DTOs;
using Stagetrack.SharedKernel.Interfaces;
using Stagetrack.SharedKernel.Models;
using AutoMapper;
using TaskStatus = Stagetrack.SharedKernel.Models.TaskStatus;
using Npgsql.EntityFrameworkCore.PostgreSQL;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5179");

// Add services to the container.
builder.Services.AddControllers()
    .AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<CreateTaskDtoValidator>());

// Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Stagetrack Tasks API", Version = "v1" });
});

// Configure AutoMapper
builder.Services.AddAutoMapper(typeof(TaskMappingProfile));

// Configure DbContext
builder.Services.AddDbContext<TasksDbContext>(options =>
{
    if (builder.Environment.IsDevelopment())
    {
        options.UseNpgsql(builder.Configuration.GetConnectionString("TasksConnection"));
    }
    else
    {
        options.UseInMemoryDatabase("TasksDb");
    }
});

// Register services
builder.Services.AddScoped<IRepository<Stagetrack.SharedKernel.Models.Task>, TaskRepository>();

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
            var url = "http://localhost:5179/swagger";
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
    var context = scope.ServiceProvider.GetRequiredService<TasksDbContext>();
    context.Database.EnsureCreated();

    // Seed initial data if the database is empty
    if (!context.Tasks.Any())
    {
        context.Tasks.AddRange(
            new Stagetrack.SharedKernel.Models.Task
            {
                Id = Guid.NewGuid(),
                Title = "Implement Project API",
                Description = "Create the initial project management API",
                ProjectId = Guid.Parse("00000000-0000-0000-0000-000000000001"), // Use a valid project ID
                AssignedTo = Guid.Parse("00000000-0000-0000-0000-000000000001"), // Use a valid user ID
                Status = TaskStatus.InProgress,
                CreatedAt = DateTime.UtcNow
            },
            new Stagetrack.SharedKernel.Models.Task
            {
                Id = Guid.NewGuid(),
                Title = "Add Task Management",
                Description = "Implement task creation and assignment",
                ProjectId = Guid.Parse("00000000-0000-0000-0000-000000000001"), // Use a valid project ID
                AssignedTo = Guid.Parse("00000000-0000-0000-0000-000000000001"), // Use a valid user ID
                Status = TaskStatus.ToDo,
                CreatedAt = DateTime.UtcNow
            },
            new Stagetrack.SharedKernel.Models.Task
            {
                Id = Guid.NewGuid(),
                Title = "Database Design",
                Description = "Design the database schema for the project",
                ProjectId = Guid.Parse("00000000-0000-0000-0000-000000000001"), // Use a valid project ID
                AssignedTo = Guid.Parse("00000000-0000-0000-0000-000000000001"), // Use a valid user ID
                Status = TaskStatus.Completed,
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                UpdatedAt = DateTime.UtcNow.AddDays(-5)
            },
            new Stagetrack.SharedKernel.Models.Task
            {
                Id = Guid.NewGuid(),
                Title = "User Authentication",
                Description = "Implement user authentication and authorization",
                ProjectId = Guid.Parse("00000000-0000-0000-0000-000000000002"), // Use a valid project ID
                AssignedTo = Guid.Parse("00000000-0000-0000-0000-000000000002"), // Use a valid user ID
                Status = TaskStatus.Completed,
                CreatedAt = DateTime.UtcNow.AddDays(-15),
                UpdatedAt = DateTime.UtcNow.AddDays(-8)
            },
            new Stagetrack.SharedKernel.Models.Task
            {
                Id = Guid.NewGuid(),
                Title = "API Documentation",
                Description = "Create comprehensive API documentation",
                ProjectId = Guid.Parse("00000000-0000-0000-0000-000000000002"), // Use a valid project ID
                AssignedTo = Guid.Parse("00000000-0000-0000-0000-000000000002"), // Use a valid user ID
                Status = TaskStatus.InProgress,
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            }
        );
        context.SaveChanges();
    }
}

app.Run();
