using System;
using Stagetrack.SharedKernel.Interfaces;
using Task = Stagetrack.SharedKernel.Models.Task;
using System.Collections.Generic;

namespace Stagetrack.SharedKernel.Models;

public class Project : IEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string EcosystemId { get; set; } = string.Empty;
    public string SystemId { get; set; } = string.Empty;
    public ProjectStatus Status { get; set; }
    public ProjectPriority Priority { get; set; }
    public decimal Budget { get; set; } = 0;
    public Guid? CompanyId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public ICollection<Task> Tasks { get; set; } = new List<Task>();
}

public enum ProjectStatus
{
    Draft,
    InProgress,
    OnHold,
    Completed,
    Cancelled
}

public enum ProjectPriority
{
    Low,
    Medium,
    High,
    Critical
}