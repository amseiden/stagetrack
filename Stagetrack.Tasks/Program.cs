using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Stagetrack.Tasks.Data;
using Stagetrack.Tasks.Mapping;
using Stagetrack.Tasks.Validators;
using Stagetrack.SharedKernel.DTOs;
using Stagetrack.SharedKernel.Interfaces;
using Stagetrack.SharedKernel.Models;
// using Task = System.Threading.Tasks.Task;
using Stagetrack.SharedKernel.Models; // your Task model is here
using AutoMapper;
using Task = Stagetrack.SharedKernel.Models.Task;
using TaskStatus = Stagetrack.SharedKernel.Models.TaskStatus;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5177");

// Add services to the container.
builder.Services.AddControllers()
    .AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<CreateTaskDtoValidator>());

// Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure AutoMapper
builder.Services.AddAutoMapper(typeof(TaskMappingProfile));

// Configure DbContext
builder.Services.AddDbContext<TasksDbContext>(options =>
{
    if (builder.Environment.IsDevelopment())
    {
        options.UseSqlite("Data Source=tasks.db");
    }
    else
    {
        options.UseInMemoryDatabase("TasksDb");
    }
});

// Register services
builder.Services.AddScoped<IRepository<Task>, TaskRepository>();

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

// Ensure database is created and seed initial data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TasksDbContext>();
    context.Database.EnsureCreated();

    // Seed initial data if the database is empty
    if (!context.Tasks.Any())
    {
        context.Tasks.AddRange(
            new Task
            {
                Id = Guid.NewGuid(),
                Title = "Implement Project API",
                Description = "Create the initial project management API",
                ProjectId = Guid.Parse("00000000-0000-0000-0000-000000000001"), // Use a valid project ID
                AssignedTo = Guid.Parse("00000000-0000-0000-0000-000000000001"), // Use a valid user ID
                Status = TaskStatus.InProgress,
                CreatedAt = DateTime.UtcNow
            },
            new Task
            {
                Id = Guid.NewGuid(),
                Title = "Add Task Management",
                Description = "Implement task creation and assignment",
                ProjectId = Guid.Parse("00000000-0000-0000-0000-000000000001"), // Use a valid project ID
                AssignedTo = Guid.Parse("00000000-0000-0000-0000-000000000001"), // Use a valid user ID
                Status = TaskStatus.ToDo,
                CreatedAt = DateTime.UtcNow
            }
        );
        context.SaveChanges();
    }
}

app.Run();
