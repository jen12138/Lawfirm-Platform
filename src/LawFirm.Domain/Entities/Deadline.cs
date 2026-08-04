using LawFirm.Domain.Enums;

namespace LawFirm.Domain.Entities;

public class Deadline
{
    private Deadline() { }

    public int Id { get; private set; }
    public DateTimeOffset CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTimeOffset? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public int MatterId { get; private set; }
    public string Title { get; set; } = string.Empty;
    public DeadlineStatus Status { get; set; }
    public DateOnly DueDate { get; set; }
    public string? Jurisdiction { get; set; }
    public string? Notes { get; set; }
    public bool IsCritical { get; set; }

    public static Deadline Create(int matterId, string title, DeadlineStatus status, DateOnly dueDate,
        string? jurisdiction, bool isCritical, string? notes) => new()
    {
        MatterId = matterId,
        Title = title,
        Status = status,
        DueDate = dueDate,
        Jurisdiction = jurisdiction,
        IsCritical = isCritical,
        Notes = notes
    };
}
