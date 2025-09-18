// src/Presentation/Declaration.API/Controllers/ProblemsController.cs
using Declaration.Application.Features.Problems.Commands.CreateProblem;
using Declaration.Application.Features.Problems.Commands.UpdateProblem;
using Declaration.Application.Features.Problems.Commands.DisableProblem;
using Declaration.Application.Features.Problems.Queries.GetProblem;
using Declaration.Application.Features.Problems.Queries.GetAllProblems;
using Declaration.Application.Features.Problems.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Declaration.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProblemsController : ControllerBase
{
    private readonly IMediator _mediator;
    public ProblemsController(IMediator mediator) => _mediator = mediator;

    // CREATE
    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] CreateProblemDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateProblemCommand(dto), ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    // UPDATE
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProblemDto dto, CancellationToken ct)
    {
        if (dto.Id != id) return BadRequest("Id mismatch.");
        var ok = await _mediator.Send(new UpdateProblemCommand(dto), ct);
        return ok ? Ok("Problème mis à jour avec succès") : NotFound();
    }

    // DISABLE (soft delete)
    [HttpPatch("{id:int}/disable")]
    public async Task<IActionResult> Disable(int id, CancellationToken ct)
    {
        var ok = await _mediator.Send(new DisableProblemCommand(id), ct);
        return ok ? Ok("Problème désactivé avec succès") : NotFound();
    }

    // GET by Id
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProblemDto>> GetById(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetProblemQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    // GET all
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProblemDto>>> GetAll([FromQuery] bool includeDisabled = false, CancellationToken ct = default)
    {
        var list = await _mediator.Send(new GetAllProblemsQuery(includeDisabled), ct);
        return Ok(list);
    }
}
