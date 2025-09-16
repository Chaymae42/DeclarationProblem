using Declaration.Application.Features.Projets.Commands.CreateProjet;
using Declaration.Application.Features.Projets.Commands.UpdateProjet;
using Declaration.Application.Features.Projets.Commands.DisableProjet;
using Declaration.Application.Features.Projets.DTOs;
using Declaration.Application.Features.Projets.Queries.GetAllProjets;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Declaration.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjetsController : ControllerBase
{
    private readonly IMediator _mediator;
    public ProjetsController(IMediator mediator) => _mediator = mediator;

    // CREATE
    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] CreateProjetDto dto, CancellationToken ct)
    {
        try
        {
            var id = await _mediator.Send(new CreateProjetCommand(dto), ct);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Erreur interne: {ex.Message}");
        }
    }

    // UPDATE
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ProjetDto dto, CancellationToken ct)
    {
        if (dto.Id != id) return BadRequest("ID mismatch entre l'URL et le corps.");
        var ok = await _mediator.Send(new UpdateProjetCommand(dto), ct);
        return ok ? Ok("Projet mis à jour avec succès") : NotFound();
    }

    // DISABLE (soft delete)
    [HttpPatch("{id:int}/disable")]
    public async Task<IActionResult> Disable(int id, CancellationToken ct)
    {
        var ok = await _mediator.Send(new DisableProjetCommand(id), ct);
        return ok ? Ok("Projet désactivé avec succès") : NotFound();
    }

    // GET by Id
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProjetDto>> GetById(int id, CancellationToken ct)
    {
        // Pour l'instant, on utilise GetAll et on filtre par ID
        // On pourrait créer un GetProjetQuery plus tard si nécessaire
        var list = await _mediator.Send(new GetAllProjetsQuery(true), ct);
        var result = list.FirstOrDefault(p => p.Id == id);
        return result is null ? NotFound() : Ok(result);
    }

    // GET all (includeDisabled=false par défaut)
    [HttpGet]
    public async Task<ActionResult<List<ProjetDto>>> GetAll([FromQuery] bool includeDisabled = false, CancellationToken ct = default)
    {
        var list = await _mediator.Send(new GetAllProjetsQuery(includeDisabled), ct);
        return Ok(list);
    }
}
