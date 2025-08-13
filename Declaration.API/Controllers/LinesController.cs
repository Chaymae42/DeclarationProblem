// src/Presentation/Declaration.API/Controllers/LinesController.cs
using Declaration.Application.Features.Lines.Commands.CreateLine;
using Declaration.Application.Features.Lines.Commands.UpdateLine;
using Declaration.Application.Features.Lines.Commands.DisableLine;
using Declaration.Application.Features.Lines.DTOs;
using Declaration.Application.Features.Lines.Queries.GetLine;
using Declaration.Application.Features.Lines.Queries.GetAllLines;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Declaration.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LinesController : ControllerBase
{
    private readonly IMediator _mediator;
    public LinesController(IMediator mediator) => _mediator = mediator;

    // CREATE
    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] CreateLineDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateLineCommand(dto), ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    // UPDATE
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] LineDto dto, CancellationToken ct)
    {
        if (dto.Id != id) return BadRequest("ID mismatch entre URL et corps.");
        var ok = await _mediator.Send(new UpdateLineCommand(dto), ct);
        return ok ? NoContent() : NotFound();
    }

    // DISABLE (soft delete)
    [HttpPatch("{id:int}/disable")]
    public async Task<IActionResult> Disable(int id, CancellationToken ct)
    {
        var ok = await _mediator.Send(new DisableLineCommand(id), ct);
        return ok ? NoContent() : NotFound();
    }

    // GET by Id
    [HttpGet("{id:int}")]
    public async Task<ActionResult<LineDto>> GetById(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetLineQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    // GET all (includeDisabled=false par défaut)
    [HttpGet]
    public async Task<ActionResult<List<LineDto>>> GetAll([FromQuery] bool includeDisabled = false, CancellationToken ct = default)
    {
        var list = await _mediator.Send(new GetAllLinesQuery(includeDisabled), ct);
        return Ok(list);
    }
}
