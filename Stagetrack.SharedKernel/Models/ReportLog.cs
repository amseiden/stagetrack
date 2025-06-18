using System;

namespace Stagetrack.SharedKernel.Models;

public class ReportLog
{
    public Guid Id { get; set; }
    public string ReportType { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
    public string QueryParameters { get; set; } = string.Empty;
    public int ResultCount { get; set; }
    public TimeSpan ExecutionTime { get; set; }
} 