using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Stagetrack.SharedKernel.Models;

namespace Stagetrack.Reporting.Services;

public interface ICrossDatabaseService
{
    Task<DbContext> GetOrdersDbContextAsync();
    Task<DbContext> GetInventoryDbContextAsync();
    Task<DbContext> GetProjectsDbContextAsync();
}

public class CrossDatabaseService : ICrossDatabaseService
{
    private readonly IConfiguration _configuration;

    public CrossDatabaseService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<DbContext> GetOrdersDbContextAsync()
    {
        var connectionString = _configuration.GetConnectionString("OrdersConnection");
        var options = new DbContextOptionsBuilder<DbContext>()
            .UseNpgsql(connectionString)
            .Options;

        var context = new DbContext(options);
        
        // Test connection
        if (!await context.Database.CanConnectAsync())
        {
            throw new InvalidOperationException("Cannot connect to Orders database");
        }

        return context;
    }

    public async Task<DbContext> GetInventoryDbContextAsync()
    {
        var connectionString = _configuration.GetConnectionString("InventoryConnection");
        var options = new DbContextOptionsBuilder<DbContext>()
            .UseNpgsql(connectionString)
            .Options;

        var context = new DbContext(options);
        
        // Test connection
        if (!await context.Database.CanConnectAsync())
        {
            throw new InvalidOperationException("Cannot connect to Inventory database");
        }

        return context;
    }

    public async Task<DbContext> GetProjectsDbContextAsync()
    {
        var connectionString = _configuration.GetConnectionString("ProjectsConnection");
        var options = new DbContextOptionsBuilder<DbContext>()
            .UseNpgsql(connectionString)
            .Options;

        var context = new DbContext(options);
        
        // Test connection
        if (!await context.Database.CanConnectAsync())
        {
            throw new InvalidOperationException("Cannot connect to Projects database");
        }

        return context;
    }
} 