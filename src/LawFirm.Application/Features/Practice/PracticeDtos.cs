using LawFirm.Domain.Enums;

namespace LawFirm.Application.Features.Practice;

public class MatterListRequest
{
    public string? Keyword { get; set; }
    public int? ClientId { get; set; }
    public MatterStatus? Status { get; set; }
}

public record MatterDto(
    int Id,
    string MatterCode,
    int ClientId,
    string ClientName,
    string Title,
    MatterType MatterType,
    MatterStatus Status,
    string ResponsibleLawyer,
    DateOnly? OpenedOn,
    DateOnly? ClosedOn,
    string? Description,
    DateTimeOffset CreatedAt);

public record CreateMatterRequest(
    int ClientId,
    string Title,
    MatterType MatterType,
    MatterStatus Status,
    string ResponsibleLawyer,
    DateOnly? OpenedOn,
    string? Description);

public record UpdateMatterRequest(
    string Title,
    MatterType MatterType,
    MatterStatus Status,
    string ResponsibleLawyer,
    DateOnly? OpenedOn,
    DateOnly? ClosedOn,
    string? Description);

public class LegalTaskListRequest
{
    public int? MatterId { get; set; }
    public LegalTaskStatus? Status { get; set; }
    public LegalTaskPriority? Priority { get; set; }
}

public record LegalTaskDto(
    int Id,
    int MatterId,
    string MatterTitle,
    string Title,
    string? Description,
    string AssignedTo,
    LegalTaskPriority Priority,
    LegalTaskStatus Status,
    DateOnly? DueDate,
    DateTimeOffset? CompletedAt,
    DateTimeOffset CreatedAt);

public record CreateLegalTaskRequest(
    int MatterId,
    string Title,
    string AssignedTo,
    LegalTaskPriority Priority,
    LegalTaskStatus Status,
    DateOnly? DueDate,
    string? Description);

public record UpdateLegalTaskRequest(
    string Title,
    string AssignedTo,
    LegalTaskPriority Priority,
    LegalTaskStatus Status,
    DateOnly? DueDate,
    string? Description);

public class DeadlineListRequest
{
    public int? MatterId { get; set; }
    public DeadlineStatus? Status { get; set; }
    public bool CriticalOnly { get; set; }
}

public record DeadlineDto(
    int Id,
    int MatterId,
    string MatterTitle,
    string Title,
    DeadlineStatus Status,
    DateOnly DueDate,
    string? Jurisdiction,
    string? Notes,
    bool IsCritical,
    DateTimeOffset CreatedAt);

public record CreateDeadlineRequest(
    int MatterId,
    string Title,
    DeadlineStatus Status,
    DateOnly DueDate,
    string? Jurisdiction,
    bool IsCritical,
    string? Notes);

public record UpdateDeadlineRequest(
    string Title,
    DeadlineStatus Status,
    DateOnly DueDate,
    string? Jurisdiction,
    bool IsCritical,
    string? Notes);

public class DocumentListRequest
{
    public int? MatterId { get; set; }
    public DocumentStatus? Status { get; set; }
    public string? Keyword { get; set; }
}

public record LegalDocumentDto(
    int Id,
    int MatterId,
    string MatterTitle,
    string Title,
    string DocumentType,
    DocumentStatus Status,
    string? StorageReference,
    string? Notes,
    DateTimeOffset CreatedAt);

public record CreateLegalDocumentRequest(
    int MatterId,
    string Title,
    string DocumentType,
    DocumentStatus Status,
    string? StorageReference,
    string? Notes);

public record UpdateLegalDocumentRequest(
    string Title,
    string DocumentType,
    DocumentStatus Status,
    string? StorageReference,
    string? Notes);
