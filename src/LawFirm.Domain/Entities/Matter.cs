using LawFirm.Domain.Enums;

namespace LawFirm.Domain.Entities;

public class Matter
{
    private Matter() { }

    public int Id { get; private set; }
    public DateTimeOffset CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTimeOffset? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public string MatterCode { get; private set; } = string.Empty;
    public int ClientId { get; private set; }
    public string Title { get; set; } = string.Empty;
    public MatterType MatterType { get; set; }
    public MatterStatus Status { get; set; }
    public string ResponsibleLawyer { get; set; } = string.Empty;
    public DateOnly? OpenedOn { get; set; }
    public DateOnly? ClosedOn { get; set; }
    public string? Description { get; set; }

    public static Matter Create(string matterCode, int clientId, string title, MatterType matterType,
        MatterStatus status, string responsibleLawyer, DateOnly? openedOn, string? description) => new()
    {
        MatterCode = matterCode,
        ClientId = clientId,
        Title = title,
        MatterType = matterType,
        Status = status,
        ResponsibleLawyer = responsibleLawyer,
        OpenedOn = openedOn,
        Description = description
    };
}
