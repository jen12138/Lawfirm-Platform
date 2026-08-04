using LawFirm.Domain.Enums;

namespace LawFirm.Domain.Entities;

public class LegalTask
{
    private LegalTask() { }

    public int Id { get; private set; }
    public DateTimeOffset CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTimeOffset? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public int MatterId { get; private set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string AssignedTo { get; set; } = string.Empty;
    public LegalTaskPriority Priority { get; set; }
    public LegalTaskStatus Status { get; set; }
    public DateOnly? DueDate { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }

    public static LegalTask Create(int matterId, string title, string assignedTo, LegalTaskPriority priority,
        LegalTaskStatus status, DateOnly? dueDate, string? description) => new()
    {
        MatterId = matterId,
        Title = title,
        AssignedTo = assignedTo,
        Priority = priority,
        Status = status,
        DueDate = dueDate,
        Description = description
    };
}
