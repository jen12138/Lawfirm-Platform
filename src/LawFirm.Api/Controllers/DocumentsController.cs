using LawFirm.Application.Features.Practice;
using Microsoft.AspNetCore.Mvc;

namespace LawFirm.Api.Controllers;

[ApiController]
[Route("api/documents")]
public class DocumentsController : ControllerBase
{
    private readonly IPracticeService _practice;

    public DocumentsController(IPracticeService practice)
    {
        _practice = practice;
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] DocumentListRequest request) =>
        Ok(await _practice.ListDocumentsAsync(request));

    [HttpGet("{id:int}", Name = nameof(GetDocument))]
    public async Task<IActionResult> GetDocument(int id)
    {
        var result = await _practice.GetDocumentAsync(id);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLegalDocumentRequest request)
    {
        var result = await _practice.CreateDocumentAsync(request);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetDocument), new { id = result.Value!.Id }, result.Value)
            : BadRequest(result.Error);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateLegalDocumentRequest request)
    {
        var result = await _practice.UpdateDocumentAsync(id, request);
        return result.IsSuccess ? Ok(result.Value) : ToErrorResult(result);
    }

    [HttpPost("{id:int}/archive")]
    public async Task<IActionResult> Archive(int id)
    {
        var result = await _practice.ArchiveDocumentAsync(id);
        return result.IsSuccess ? NoContent() : NotFound(result.Error);
    }

    private IActionResult ToErrorResult<T>(LawFirm.Shared.Results.Result<T> result) =>
        result.Error!.Code == "not_found" ? NotFound(result.Error) : BadRequest(result.Error);
}
