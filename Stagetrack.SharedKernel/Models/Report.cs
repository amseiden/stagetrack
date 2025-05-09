using System;
using System.Text.Json;

namespace Stagetrack.SharedKernel.Models;

public class Report
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public ReportType Type { get; set; }
    public DateTime GeneratedAt { get; set; }
    public JsonDocument Content { get; set; } = null!;
    public Guid GeneratedById { get; set; }
    public string Format { get; set; } = "JSON";
    public bool IsArchived { get; set; }
}

public enum ReportType
{
    Inventory,
    Orders,
    Tasks,
    Projects,
    UserActivity,
    Custom
} 