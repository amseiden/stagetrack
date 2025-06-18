using System;

namespace Stagetrack.SharedKernel.Models;

public class OrderEvent
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public DateTime Timestamp { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? Note { get; set; }
    public Guid? UserId { get; set; }
    
    // Navigation properties
    public virtual Order Order { get; set; } = null!;
} 