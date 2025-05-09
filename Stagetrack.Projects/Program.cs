using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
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
builder.Services.AddSwaggerGen();

// Configure AutoMapper
builder.Services.AddAutoMapper(typeof(ProjectMappingProfile));

// Configure DbContext
builder.Services.AddDbContext<ProjectsDbContext>(options =>
{
    if (builder.Environment.IsDevelopment())
    {
        options.UseSqlite("Data Source=projects.db");
    }
    else
    {
        options.UseInMemoryDatabase("ProjectsDb");
    }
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
                Status = Stagetrack.SharedKernel.Models.ProjectStatus.Active,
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
