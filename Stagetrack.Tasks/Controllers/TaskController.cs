using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Stagetrack.Tasks.Data;
using Stagetrack.SharedKernel.DTOs;
using Stagetrack.SharedKernel.Interfaces;
using Stagetrack.SharedKernel.Models;
using Task = Stagetrack.SharedKernel.Models.Task;
using TaskStatus = Stagetrack.SharedKernel.Models.TaskStatus;

namespace Stagetrack.Tasks.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TaskController : ControllerBase
{
    private readonly IRepository<Task> _repository;
    private readonly IMapper _mapper;

    public TaskController(IRepository<Task> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<TaskDto>>>> GetAll()
    {
        var tasks = await _repository.GetAllAsync();
        var taskDtos = _mapper.Map<IEnumerable<TaskDto>>(tasks);
        
        return Ok(new ApiResponse<IEnumerable<TaskDto>>
        {
            Success = true,
            Data = taskDtos
        });
    }

    [HttpGet("projects/{projectId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TaskDto>>>> GetByProjectId(Guid projectId)
    {
        var tasks = await ((TaskRepository)_repository).GetByProjectIdAsync(projectId);
        var taskDtos = _mapper.Map<IEnumerable<TaskDto>>(tasks);
        
        return Ok(new ApiResponse<IEnumerable<TaskDto>>
        {
            Success = true,
            Data = taskDtos
        });
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<TaskDto>>> Create(CreateTaskDto createTaskDto)
    {
        var task = new Task
        {
            Id = Guid.NewGuid(),
            Title = createTaskDto.Title,
            Description = createTaskDto.Description,
            ProjectId = createTaskDto.ProjectId,
            AssignedTo = createTaskDto.AssignedTo,
            Status = TaskStatus.ToDo,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(task);
        var taskDto = _mapper.Map<TaskDto>(task);

        return CreatedAtAction(nameof(GetAll), new { id = task.Id }, new ApiResponse<TaskDto>
        {
            Success = true,
            Data = taskDto
        });
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<ApiResponse<TaskDto>>> UpdateStatus(Guid id, UpdateTaskStatusDto updateDto)
    {
        var task = await _repository.GetByIdAsync(id);
        if (task == null)
        {
            return NotFound(new ApiResponse<TaskDto>
            {
                Success = false,
                Message = "Task not found",
                Errors = new List<string> { $"Task with ID {id} was not found" }
            });
        }

        if (!Enum.TryParse<TaskStatus>(updateDto.Status, out var newStatus))
        {
            return BadRequest(new ApiResponse<TaskDto>
            {
                Success = false,
                Message = "Invalid status",
                Errors = new List<string> { "Status must be one of: ToDo, InProgress, Done" }
            });
        }

        task.Status = newStatus;
        task.UpdatedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(task);

        var taskDto = _mapper.Map<TaskDto>(task);
        return Ok(new ApiResponse<TaskDto>
        {
            Success = true,
            Data = taskDto
        });
    }
} 