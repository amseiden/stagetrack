using System;
using Stagetrack.SharedKernel.Interfaces;

namespace Stagetrack.SharedKernel.Models;

public class Project : IEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string EcosystemId { get; set; } = string.Empty;
    public string SystemId { get; set; } = string.Empty;
    public ProjectStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

public enum ProjectStatus
{
    Draft,
    Active,
    OnHold,
    Completed,
    Cancelled
} 