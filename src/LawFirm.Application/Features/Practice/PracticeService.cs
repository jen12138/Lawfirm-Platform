using LawFirm.Domain.Entities;
using LawFirm.Domain.Enums;
using LawFirm.Infrastructure.Persistence;
using LawFirm.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace LawFirm.Application.Features.Practice;

public class PracticeService : IPracticeService
{
    private readonly LawFirmDbContext _db;

    public PracticeService(LawFirmDbContext db)
    {
        _db = db;
    }

    public async Task<List<MatterDto>> ListMattersAsync(MatterListRequest request)
    {
        var query = from matter in _db.Matters.AsNoTracking()
                    join client in _db.Clients.AsNoTracking() on matter.ClientId equals client.Id
                    select new { matter, client };

        if (request.ClientId is { } clientId)
            query = query.Where(x => x.matter.ClientId == clientId);
        if (request.Status is { } status)
            query = query.Where(x => x.matter.Status == status);
        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var keyword = request.Keyword.Trim();
            query = query.Where(x =>
                x.matter.Title.Contains(keyword) ||
                x.matter.MatterCode.Contains(keyword) ||
                (x.client.OrganizationName != null && x.client.OrganizationName.Contains(keyword)) ||
                (x.client.FirstName != null && x.client.FirstName.Contains(keyword)) ||
                (x.client.LastName != null && x.client.LastName.Contains(keyword)));
        }

        return await query
            .OrderByDescending(x => x.matter.CreatedAt)
            .Select(x => ToMatterDto(x.matter, x.client.DisplayName))
            .ToListAsync();
    }

    public async Task<Result<MatterDto>> GetMatterAsync(int id)
    {
        var item = await (from matter in _db.Matters.AsNoTracking()
                          join client in _db.Clients.AsNoTracking() on matter.ClientId equals client.Id
                          where matter.Id == id
                          select new { matter, client }).FirstOrDefaultAsync();

        return item is null ? Error.NotFound("Matter", id) : ToMatterDto(item.matter, item.client.DisplayName);
    }

    public async Task<Result<MatterDto>> CreateMatterAsync(CreateMatterRequest request)
    {
        if (ValidateMatter(request.ClientId, request.Title, request.MatterType, request.Status, request.ResponsibleLawyer) is { } error)
            return error;

        var client = await _db.Clients.AsNoTracking().FirstOrDefaultAsync(c => c.Id == request.ClientId);
        if (client is null)
            return Error.NotFound("Client", request.ClientId);

        var matter = Matter.Create(await GenerateMatterCodeAsync(), request.ClientId, request.Title.Trim(),
            request.MatterType, request.Status, request.ResponsibleLawyer.Trim(), request.OpenedOn, request.Description);
        _db.Matters.Add(matter);
        await _db.SaveChangesAsync();
        return ToMatterDto(matter, client.DisplayName);
    }

    public async Task<Result<MatterDto>> UpdateMatterAsync(int id, UpdateMatterRequest request)
    {
        if (ValidateMatter(1, request.Title, request.MatterType, request.Status, request.ResponsibleLawyer) is { } error)
            return error;

        var item = await (from matter in _db.Matters
                          join client in _db.Clients.AsNoTracking() on matter.ClientId equals client.Id
                          where matter.Id == id
                          select new { matter, client }).FirstOrDefaultAsync();
        if (item is null)
            return Error.NotFound("Matter", id);

        item.matter.Title = request.Title.Trim();
        item.matter.MatterType = request.MatterType;
        item.matter.Status = request.Status;
        item.matter.ResponsibleLawyer = request.ResponsibleLawyer.Trim();
        item.matter.OpenedOn = request.OpenedOn;
        item.matter.ClosedOn = request.ClosedOn;
        item.matter.Description = request.Description;
        await _db.SaveChangesAsync();
        return ToMatterDto(item.matter, item.client.DisplayName);
    }

    public async Task<Result> CloseMatterAsync(int id)
    {
        var matter = await _db.Matters.FirstOrDefaultAsync(x => x.Id == id);
        if (matter is null)
            return Result.Failure(Error.NotFound("Matter", id));

        matter.Status = MatterStatus.Closed;
        matter.ClosedOn = DateOnly.FromDateTime(DateTime.UtcNow);
        await _db.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<List<LegalTaskDto>> ListTasksAsync(LegalTaskListRequest request)
    {
        var query = from task in _db.LegalTasks.AsNoTracking()
                    join matter in _db.Matters.AsNoTracking() on task.MatterId equals matter.Id
                    select new { task, matter };

        if (request.MatterId is { } matterId)
            query = query.Where(x => x.task.MatterId == matterId);
        if (request.Status is { } status)
            query = query.Where(x => x.task.Status == status);
        if (request.Priority is { } priority)
            query = query.Where(x => x.task.Priority == priority);

        return await query
            .OrderBy(x => x.task.DueDate ?? DateOnly.MaxValue)
            .ThenByDescending(x => x.task.Priority)
            .Select(x => ToTaskDto(x.task, x.matter.Title))
            .ToListAsync();
    }

    public async Task<Result<LegalTaskDto>> GetTaskAsync(int id)
    {
        var item = await (from task in _db.LegalTasks.AsNoTracking()
                          join matter in _db.Matters.AsNoTracking() on task.MatterId equals matter.Id
                          where task.Id == id
                          select new { task, matter }).FirstOrDefaultAsync();

        return item is null ? Error.NotFound("Task", id) : ToTaskDto(item.task, item.matter.Title);
    }

    public async Task<Result<LegalTaskDto>> CreateTaskAsync(CreateLegalTaskRequest request)
    {
        if (ValidateTask(request.MatterId, request.Title, request.AssignedTo, request.Priority, request.Status) is { } error)
            return error;

        var matter = await _db.Matters.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.MatterId);
        if (matter is null)
            return Error.NotFound("Matter", request.MatterId);

        var task = LegalTask.Create(request.MatterId, request.Title.Trim(), request.AssignedTo.Trim(),
            request.Priority, request.Status, request.DueDate, request.Description);
        if (task.Status == LegalTaskStatus.Completed)
            task.CompletedAt = DateTimeOffset.UtcNow;
        _db.LegalTasks.Add(task);
        await _db.SaveChangesAsync();
        return ToTaskDto(task, matter.Title);
    }

    public async Task<Result<LegalTaskDto>> UpdateTaskAsync(int id, UpdateLegalTaskRequest request)
    {
        if (ValidateTask(1, request.Title, request.AssignedTo, request.Priority, request.Status) is { } error)
            return error;

        var item = await (from task in _db.LegalTasks
                          join matter in _db.Matters.AsNoTracking() on task.MatterId equals matter.Id
                          where task.Id == id
                          select new { task, matter }).FirstOrDefaultAsync();
        if (item is null)
            return Error.NotFound("Task", id);

        item.task.Title = request.Title.Trim();
        item.task.AssignedTo = request.AssignedTo.Trim();
        item.task.Priority = request.Priority;
        item.task.Status = request.Status;
        item.task.DueDate = request.DueDate;
        item.task.Description = request.Description;
        item.task.CompletedAt = request.Status == LegalTaskStatus.Completed ? DateTimeOffset.UtcNow : null;
        await _db.SaveChangesAsync();
        return ToTaskDto(item.task, item.matter.Title);
    }

    public async Task<Result> CompleteTaskAsync(int id)
    {
        var task = await _db.LegalTasks.FirstOrDefaultAsync(x => x.Id == id);
        if (task is null)
            return Result.Failure(Error.NotFound("Task", id));

        task.Status = LegalTaskStatus.Completed;
        task.CompletedAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<List<DeadlineDto>> ListDeadlinesAsync(DeadlineListRequest request)
    {
        var query = from deadline in _db.Deadlines.AsNoTracking()
                    join matter in _db.Matters.AsNoTracking() on deadline.MatterId equals matter.Id
                    select new { deadline, matter };

        if (request.MatterId is { } matterId)
            query = query.Where(x => x.deadline.MatterId == matterId);
        if (request.Status is { } status)
            query = query.Where(x => x.deadline.Status == status);
        if (request.CriticalOnly)
            query = query.Where(x => x.deadline.IsCritical);

        return await query
            .OrderBy(x => x.deadline.DueDate)
            .Select(x => ToDeadlineDto(x.deadline, x.matter.Title))
            .ToListAsync();
    }

    public async Task<Result<DeadlineDto>> GetDeadlineAsync(int id)
    {
        var item = await (from deadline in _db.Deadlines.AsNoTracking()
                          join matter in _db.Matters.AsNoTracking() on deadline.MatterId equals matter.Id
                          where deadline.Id == id
                          select new { deadline, matter }).FirstOrDefaultAsync();

        return item is null ? Error.NotFound("Deadline", id) : ToDeadlineDto(item.deadline, item.matter.Title);
    }

    public async Task<Result<DeadlineDto>> CreateDeadlineAsync(CreateDeadlineRequest request)
    {
        if (ValidateDeadline(request.MatterId, request.Title, request.Status, request.DueDate) is { } error)
            return error;

        var matter = await _db.Matters.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.MatterId);
        if (matter is null)
            return Error.NotFound("Matter", request.MatterId);

        var deadline = Deadline.Create(request.MatterId, request.Title.Trim(), request.Status, request.DueDate,
            request.Jurisdiction, request.IsCritical, request.Notes);
        _db.Deadlines.Add(deadline);
        await _db.SaveChangesAsync();
        return ToDeadlineDto(deadline, matter.Title);
    }

    public async Task<Result<DeadlineDto>> UpdateDeadlineAsync(int id, UpdateDeadlineRequest request)
    {
        if (ValidateDeadline(1, request.Title, request.Status, request.DueDate) is { } error)
            return error;

        var item = await (from deadline in _db.Deadlines
                          join matter in _db.Matters.AsNoTracking() on deadline.MatterId equals matter.Id
                          where deadline.Id == id
                          select new { deadline, matter }).FirstOrDefaultAsync();
        if (item is null)
            return Error.NotFound("Deadline", id);

        item.deadline.Title = request.Title.Trim();
        item.deadline.Status = request.Status;
        item.deadline.DueDate = request.DueDate;
        item.deadline.Jurisdiction = request.Jurisdiction;
        item.deadline.IsCritical = request.IsCritical;
        item.deadline.Notes = request.Notes;
        await _db.SaveChangesAsync();
        return ToDeadlineDto(item.deadline, item.matter.Title);
    }

    public async Task<Result> MarkDeadlineMetAsync(int id)
    {
        var deadline = await _db.Deadlines.FirstOrDefaultAsync(x => x.Id == id);
        if (deadline is null)
            return Result.Failure(Error.NotFound("Deadline", id));

        deadline.Status = DeadlineStatus.Met;
        await _db.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<List<LegalDocumentDto>> ListDocumentsAsync(DocumentListRequest request)
    {
        var query = from document in _db.LegalDocuments.AsNoTracking()
                    join matter in _db.Matters.AsNoTracking() on document.MatterId equals matter.Id
                    select new { document, matter };

        if (request.MatterId is { } matterId)
            query = query.Where(x => x.document.MatterId == matterId);
        if (request.Status is { } status)
            query = query.Where(x => x.document.Status == status);
        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var keyword = request.Keyword.Trim();
            query = query.Where(x => x.document.Title.Contains(keyword) || x.document.DocumentType.Contains(keyword));
        }

        return await query
            .OrderByDescending(x => x.document.CreatedAt)
            .Select(x => ToDocumentDto(x.document, x.matter.Title))
            .ToListAsync();
    }

    public async Task<Result<LegalDocumentDto>> GetDocumentAsync(int id)
    {
        var item = await (from document in _db.LegalDocuments.AsNoTracking()
                          join matter in _db.Matters.AsNoTracking() on document.MatterId equals matter.Id
                          where document.Id == id
                          select new { document, matter }).FirstOrDefaultAsync();

        return item is null ? Error.NotFound("Document", id) : ToDocumentDto(item.document, item.matter.Title);
    }

    public async Task<Result<LegalDocumentDto>> CreateDocumentAsync(CreateLegalDocumentRequest request)
    {
        if (ValidateDocument(request.MatterId, request.Title, request.DocumentType, request.Status) is { } error)
            return error;

        var matter = await _db.Matters.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.MatterId);
        if (matter is null)
            return Error.NotFound("Matter", request.MatterId);

        var document = LegalDocument.Create(request.MatterId, request.Title.Trim(), request.DocumentType.Trim(),
            request.Status, request.StorageReference, request.Notes);
        _db.LegalDocuments.Add(document);
        await _db.SaveChangesAsync();
        return ToDocumentDto(document, matter.Title);
    }

    public async Task<Result<LegalDocumentDto>> UpdateDocumentAsync(int id, UpdateLegalDocumentRequest request)
    {
        if (ValidateDocument(1, request.Title, request.DocumentType, request.Status) is { } error)
            return error;

        var item = await (from document in _db.LegalDocuments
                          join matter in _db.Matters.AsNoTracking() on document.MatterId equals matter.Id
                          where document.Id == id
                          select new { document, matter }).FirstOrDefaultAsync();
        if (item is null)
            return Error.NotFound("Document", id);

        item.document.Title = request.Title.Trim();
        item.document.DocumentType = request.DocumentType.Trim();
        item.document.Status = request.Status;
        item.document.StorageReference = request.StorageReference;
        item.document.Notes = request.Notes;
        await _db.SaveChangesAsync();
        return ToDocumentDto(item.document, item.matter.Title);
    }

    public async Task<Result> ArchiveDocumentAsync(int id)
    {
        var document = await _db.LegalDocuments.FirstOrDefaultAsync(x => x.Id == id);
        if (document is null)
            return Result.Failure(Error.NotFound("Document", id));

        document.Status = DocumentStatus.Archived;
        await _db.SaveChangesAsync();
        return Result.Success();
    }

    private async Task<string> GenerateMatterCodeAsync()
    {
        var prefix = $"MAT-{DateTimeOffset.UtcNow.Year}-";
        var lastCode = await _db.Matters
            .Where(x => x.MatterCode.StartsWith(prefix))
            .OrderByDescending(x => x.MatterCode)
            .Select(x => x.MatterCode)
            .FirstOrDefaultAsync();

        var nextNumber = 1;
        if (lastCode is not null && int.TryParse(lastCode[prefix.Length..], out var lastNumber))
            nextNumber = lastNumber + 1;

        return $"{prefix}{nextNumber:D6}";
    }

    private static Error? ValidateMatter(int clientId, string title, MatterType type, MatterStatus status, string responsibleLawyer)
    {
        if (clientId <= 0) return Error.Validation("Client is required.");
        if (string.IsNullOrWhiteSpace(title)) return Error.Validation("Matter title is required.");
        if (!Enum.IsDefined(type)) return Error.Validation("Matter type is required.");
        if (!Enum.IsDefined(status)) return Error.Validation("Matter status is required.");
        if (string.IsNullOrWhiteSpace(responsibleLawyer)) return Error.Validation("Responsible lawyer is required.");
        return null;
    }

    private static Error? ValidateTask(int matterId, string title, string assignedTo, LegalTaskPriority priority, LegalTaskStatus status)
    {
        if (matterId <= 0) return Error.Validation("Matter is required.");
        if (string.IsNullOrWhiteSpace(title)) return Error.Validation("Task title is required.");
        if (string.IsNullOrWhiteSpace(assignedTo)) return Error.Validation("Assigned to is required.");
        if (!Enum.IsDefined(priority)) return Error.Validation("Task priority is required.");
        if (!Enum.IsDefined(status)) return Error.Validation("Task status is required.");
        return null;
    }

    private static Error? ValidateDeadline(int matterId, string title, DeadlineStatus status, DateOnly dueDate)
    {
        if (matterId <= 0) return Error.Validation("Matter is required.");
        if (string.IsNullOrWhiteSpace(title)) return Error.Validation("Deadline title is required.");
        if (!Enum.IsDefined(status)) return Error.Validation("Deadline status is required.");
        if (dueDate == default) return Error.Validation("Due date is required.");
        return null;
    }

    private static Error? ValidateDocument(int matterId, string title, string documentType, DocumentStatus status)
    {
        if (matterId <= 0) return Error.Validation("Matter is required.");
        if (string.IsNullOrWhiteSpace(title)) return Error.Validation("Document title is required.");
        if (string.IsNullOrWhiteSpace(documentType)) return Error.Validation("Document type is required.");
        if (!Enum.IsDefined(status)) return Error.Validation("Document status is required.");
        return null;
    }

    private static MatterDto ToMatterDto(Matter x, string clientName) => new(x.Id, x.MatterCode, x.ClientId,
        clientName, x.Title, x.MatterType, x.Status, x.ResponsibleLawyer, x.OpenedOn, x.ClosedOn, x.Description, x.CreatedAt);

    private static LegalTaskDto ToTaskDto(LegalTask x, string matterTitle) => new(x.Id, x.MatterId,
        matterTitle, x.Title, x.Description, x.AssignedTo, x.Priority, x.Status, x.DueDate, x.CompletedAt, x.CreatedAt);

    private static DeadlineDto ToDeadlineDto(Deadline x, string matterTitle) => new(x.Id, x.MatterId,
        matterTitle, x.Title, x.Status, x.DueDate, x.Jurisdiction, x.Notes, x.IsCritical, x.CreatedAt);

    private static LegalDocumentDto ToDocumentDto(LegalDocument x, string matterTitle) => new(x.Id, x.MatterId,
        matterTitle, x.Title, x.DocumentType, x.Status, x.StorageReference, x.Notes, x.CreatedAt);
}
