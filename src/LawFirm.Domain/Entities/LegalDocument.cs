using LawFirm.Domain.Enums;

namespace LawFirm.Domain.Entities;

public class LegalDocument
{
    private LegalDocument() { }

    public int Id { get; private set; }
    public DateTimeOffset CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTimeOffset? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public int MatterId { get; private set; }
    public string Title { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty;
    public DocumentStatus Status { get; set; }
    public string? StorageReference { get; set; }
    public string? Notes { get; set; }

    public static LegalDocument Create(int matterId, string title, string documentType, DocumentStatus status,
        string? storageReference, string? notes) => new()
    {
        MatterId = matterId,
        Title = title,
        DocumentType = documentType,
        Status = status,
        StorageReference = storageReference,
        Notes = notes
    };
}
