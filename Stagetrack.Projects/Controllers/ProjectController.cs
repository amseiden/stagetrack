using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Stagetrack.Projects.Data;
using Stagetrack.SharedKernel.DTOs;
using Stagetrack.SharedKernel.Interfaces;
using Stagetrack.SharedKernel.Models;

namespace Stagetrack.Projects.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectController : ControllerBase
{
    private readonly IRepository<Project> _repository;
    private readonly IMapper _mapper;

    public ProjectController(IRepository<Project> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProjectDto>>>> GetAll()
    {
        var projects = await _repository.GetAllAsync();
        var projectDtos = _mapper.Map<IEnumerable<ProjectDto>>(projects);
        
        return Ok(new ApiResponse<IEnumerable<ProjectDto>>
        {
            Success = true,
            Data = projectDtos
        });
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> Create(CreateProjectDto createProjectDto)
    {
        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = createProjectDto.Name,
            Description = createProjectDto.Description,
            EcosystemId = createProjectDto.EcosystemId,
            SystemId = createProjectDto.SystemId,
            Status = ProjectStatus.Draft,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(project);
        var projectDto = _mapper.Map<ProjectDto>(project);

        return CreatedAtAction(nameof(GetAll), new { id = project.Id }, new ApiResponse<ProjectDto>
        {
            Success = true,
            Data = projectDto
        });
    }
} 