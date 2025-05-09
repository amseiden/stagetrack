using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Stagetrack.SharedKernel.Interfaces;
using Stagetrack.SharedKernel.Models;

namespace Stagetrack.Tasks.Data;

public class TaskRepository : IRepository<Stagetrack.SharedKernel.Models.Task>
{
    private readonly TasksDbContext _context;

    public TaskRepository(TasksDbContext context)
    {
        _context = context;
    }

    public async System.Threading.Tasks.Task<Stagetrack.SharedKernel.Models.Task?> GetByIdAsync(Guid id)
    {
        return await _context.Tasks.FindAsync(id);
    }

    public async System.Threading.Tasks.Task<IEnumerable<Stagetrack.SharedKernel.Models.Task>> GetAllAsync()
    {
        return await _context.Tasks.ToListAsync();
    }

    public async System.Threading.Tasks.Task<IEnumerable<Stagetrack.SharedKernel.Models.Task>> GetByProjectIdAsync(Guid projectId)
    {
        return await _context.Tasks
            .Where(t => t.ProjectId == projectId)
            .ToListAsync();
    }

    public async System.Threading.Tasks.Task<Stagetrack.SharedKernel.Models.Task> AddAsync(Stagetrack.SharedKernel.Models.Task entity)
    {
        await _context.Tasks.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async System.Threading.Tasks.Task UpdateAsync(Stagetrack.SharedKernel.Models.Task entity)
    {
        _context.Tasks.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async System.Threading.Tasks.Task DeleteAsync(Stagetrack.SharedKernel.Models.Task entity)
    {
        _context.Tasks.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public async System.Threading.Tasks.Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Tasks.AnyAsync(t => t.Id == id);
    }
} 