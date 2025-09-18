// src/Presentation/Declaration.API/Controllers/DefectTypesController.cs
using Declaration.Application.Features.DefectTypes.Commands.CreateDefectType;
using Declaration.Application.Features.DefectTypes.Commands.UpdateDefectType;
using Declaration.Application.Features.DefectTypes.Commands.DisableDefectType;
using Declaration.Application.Features.DefectTypes.DTOs;
using Declaration.Application.Features.DefectTypes.Queries.GetDefectType;
using Declaration.Application.Features.DefectTypes.Queries.GetAllDefectTypes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Declaration.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DefectTypesController : ControllerBase
{
    private readonly IMediator _mediator;
    public DefectTypesController(IMediator mediator) => _mediator = mediator;

    // CREATE
    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] CreateDefectTypeDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateDefectTypeCommand(dto), ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    // UPDATE
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] DefectTypeDto dto, CancellationToken ct)
    {
        if (dto.Id != id) return BadRequest("ID mismatch entre l'URL et le corps.");
        var ok = await _mediator.Send(new UpdateDefectTypeCommand(dto), ct);
        return ok ? Ok("Type de défaut mis à jour avec succès") : NotFound();
    }

    // DISABLE (soft delete)
    [HttpPatch("{id:int}/disable")]
    public async Task<IActionResult> Disable(int id, CancellationToken ct)
    {
        var ok = await _mediator.Send(new DisableDefectTypeCommand(id), ct);
        return ok ? Ok("Type de défaut désactivé avec succès") : NotFound();
    }

    // GET by Id
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DefectTypeDto>> GetById(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetDefectTypeQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    // GET all
    [HttpGet]
    public async Task<ActionResult<List<DefectTypeDto>>> GetAll(CancellationToken ct)
    {
        var list = await _mediator.Send(new GetAllDefectTypesQuery(), ct);
        return Ok(list);
    }
}
