using LawFirm.Application.Features.Practice;
using Microsoft.AspNetCore.Mvc;

namespace LawFirm.Api.Controllers;

[ApiController]
[Route("api/deadlines")]
public class DeadlinesController : ControllerBase
{
    private readonly IPracticeService _practice;

    public DeadlinesController(IPracticeService practice)
    {
        _practice = practice;
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] DeadlineListRequest request) =>
        Ok(await _practice.ListDeadlinesAsync(request));

    [HttpGet("{id:int}", Name = nameof(GetDeadline))]
    public async Task<IActionResult> GetDeadline(int id)
    {
        var result = await _practice.GetDeadlineAsync(id);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDeadlineRequest request)
    {
        var result = await _practice.CreateDeadlineAsync(request);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetDeadline), new { id = result.Value!.Id }, result.Value)
            : BadRequest(result.Error);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateDeadlineRequest request)
    {
        var result = await _practice.UpdateDeadlineAsync(id, request);
        return result.IsSuccess ? Ok(result.Value) : ToErrorResult(result);
    }

    [HttpPost("{id:int}/mark-met")]
    public async Task<IActionResult> MarkMet(int id)
    {
        var result = await _practice.MarkDeadlineMetAsync(id);
        return result.IsSuccess ? NoContent() : NotFound(result.Error);
    }

    private IActionResult ToErrorResult<T>(LawFirm.Shared.Results.Result<T> result) =>
        result.Error!.Code == "not_found" ? NotFound(result.Error) : BadRequest(result.Error);
}
