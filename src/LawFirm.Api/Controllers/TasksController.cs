using LawFirm.Application.Features.Practice;
using Microsoft.AspNetCore.Mvc;

namespace LawFirm.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly IPracticeService _practice;

    public TasksController(IPracticeService practice)
    {
        _practice = practice;
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] LegalTaskListRequest request) =>
        Ok(await _practice.ListTasksAsync(request));

    [HttpGet("{id:int}", Name = nameof(GetTask))]
    public async Task<IActionResult> GetTask(int id)
    {
        var result = await _practice.GetTaskAsync(id);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLegalTaskRequest request)
    {
        var result = await _practice.CreateTaskAsync(request);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetTask), new { id = result.Value!.Id }, result.Value)
            : BadRequest(result.Error);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateLegalTaskRequest request)
    {
        var result = await _practice.UpdateTaskAsync(id, request);
        return result.IsSuccess ? Ok(result.Value) : ToErrorResult(result);
    }

    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id)
    {
        var result = await _practice.CompleteTaskAsync(id);
        return result.IsSuccess ? NoContent() : NotFound(result.Error);
    }

    private IActionResult ToErrorResult<T>(LawFirm.Shared.Results.Result<T> result) =>
        result.Error!.Code == "not_found" ? NotFound(result.Error) : BadRequest(result.Error);
}
