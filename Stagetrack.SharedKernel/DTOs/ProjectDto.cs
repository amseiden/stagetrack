using System;

namespace Stagetrack.SharedKernel.DTOs;

public class ProjectDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string EcosystemId { get; set; } = string.Empty;
    public string SystemId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class CreateProjectDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string EcosystemId { get; set; } = string.Empty;
    public string SystemId { get; set; } = string.Empty;
} 