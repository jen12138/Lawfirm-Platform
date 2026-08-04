using LawFirm.Shared.Results;

namespace LawFirm.Application.Features.Practice;

public interface IPracticeService
{
    Task<List<MatterDto>> ListMattersAsync(MatterListRequest request);
    Task<Result<MatterDto>> GetMatterAsync(int id);
    Task<Result<MatterDto>> CreateMatterAsync(CreateMatterRequest request);
    Task<Result<MatterDto>> UpdateMatterAsync(int id, UpdateMatterRequest request);
    Task<Result> CloseMatterAsync(int id);

    Task<List<LegalTaskDto>> ListTasksAsync(LegalTaskListRequest request);
    Task<Result<LegalTaskDto>> GetTaskAsync(int id);
    Task<Result<LegalTaskDto>> CreateTaskAsync(CreateLegalTaskRequest request);
    Task<Result<LegalTaskDto>> UpdateTaskAsync(int id, UpdateLegalTaskRequest request);
    Task<Result> CompleteTaskAsync(int id);

    Task<List<DeadlineDto>> ListDeadlinesAsync(DeadlineListRequest request);
    Task<Result<DeadlineDto>> GetDeadlineAsync(int id);
    Task<Result<DeadlineDto>> CreateDeadlineAsync(CreateDeadlineRequest request);
    Task<Result<DeadlineDto>> UpdateDeadlineAsync(int id, UpdateDeadlineRequest request);
    Task<Result> MarkDeadlineMetAsync(int id);

    Task<List<LegalDocumentDto>> ListDocumentsAsync(DocumentListRequest request);
    Task<Result<LegalDocumentDto>> GetDocumentAsync(int id);
    Task<Result<LegalDocumentDto>> CreateDocumentAsync(CreateLegalDocumentRequest request);
    Task<Result<LegalDocumentDto>> UpdateDocumentAsync(int id, UpdateLegalDocumentRequest request);
    Task<Result> ArchiveDocumentAsync(int id);
}
