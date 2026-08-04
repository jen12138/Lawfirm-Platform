using LawFirm.Application.Features.Practice;
using Microsoft.AspNetCore.Mvc;

namespace LawFirm.Api.Controllers;

[ApiController]
[Route("api/matters")]
public class MattersController : ControllerBase
{
    private readonly IPracticeService _practice;

    public MattersController(IPracticeService practice)
    {
        _practice = practice;
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] MatterListRequest request) =>
        Ok(await _practice.ListMattersAsync(request));

    [HttpGet("{id:int}", Name = nameof(GetMatter))]
    public async Task<IActionResult> GetMatter(int id)
    {
        var result = await _practice.GetMatterAsync(id);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMatterRequest request)
    {
        var result = await _practice.CreateMatterAsync(request);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetMatter), new { id = result.Value!.Id }, result.Value)
            : BadRequest(result.Error);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateMatterRequest request)
    {
        var result = await _practice.UpdateMatterAsync(id, request);
        return result.IsSuccess ? Ok(result.Value) : ToErrorResult(result);
    }

    [HttpPost("{id:int}/close")]
    public async Task<IActionResult> Close(int id)
    {
        var result = await _practice.CloseMatterAsync(id);
        return result.IsSuccess ? NoContent() : NotFound(result.Error);
    }

    private IActionResult ToErrorResult<T>(LawFirm.Shared.Results.Result<T> result) =>
        result.Error!.Code == "not_found" ? NotFound(result.Error) : BadRequest(result.Error);
}
