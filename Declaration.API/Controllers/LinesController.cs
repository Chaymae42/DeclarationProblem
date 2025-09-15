// src/Presentation/Declaration.API/Controllers/LinesController.cs
using Declaration.Application.Features.Lines.Commands.CreateLine;
using Declaration.Application.Features.Lines.Commands.UpdateLine;
using Declaration.Application.Features.Lines.Commands.DisableLine;
using Declaration.Application.Features.Lines.DTOs;
using Declaration.Application.Features.Lines.Queries.GetLine;
using Declaration.Application.Features.Lines.Queries.GetAllLines;
using Declaration.Application.Features.Lines.Queries.GetLinesWithStatus;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Declaration.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LinesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<LinesController> _logger;
    
    public LinesController(IMediator mediator, ILogger<LinesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<int>> Create([FromBody] CreateLineDto dto, CancellationToken ct)
    {
        // ----- LOGGING DÉTAILLÉ DANS LE CONTRÔLEUR -----
        _logger.LogInformation("CONTROLLER: Requête CreateLine reçue. DTO: {@Dto}", dto);
        
        if (dto == null)
        {
            _logger.LogWarning("CONTROLLER: DTO reçu est null");
            return BadRequest("DTO ne peut pas être null");
        }
        
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("CONTROLLER: ModelState invalide: {@ModelState}", ModelState);
            return BadRequest(ModelState);
        }
        
        try
        {
            var id = await _mediator.Send(new CreateLineCommand(dto), ct);
            _logger.LogInformation("CONTROLLER: Ligne créée avec succès, ID: {Id}", id);
            return Ok(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CONTROLLER: Erreur lors de la création de la ligne");
            return StatusCode(500, "Erreur interne du serveur");
        }
    }

    // UPDATE
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] LineDto dto, CancellationToken ct)
    {
        if (dto.Id != id) return BadRequest("ID mismatch entre URL et corps.");
        var ok = await _mediator.Send(new UpdateLineCommand(dto), ct);
        return ok ? Ok("Ligne mise à jour avec succès") : NotFound();
    }

    // DISABLE (soft delete)
    [HttpPatch("{id:int}/disable")]
    public async Task<IActionResult> Disable(int id, CancellationToken ct)
    {
        var ok = await _mediator.Send(new DisableLineCommand(id), ct);
        return ok ? Ok("Ligne désactivée avec succès") : NotFound();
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

    // GET all lines with status
    [HttpGet("with-status")]
    public async Task<ActionResult<List<LineWithStatusDto>>> GetAllWithStatus(CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation("Récupération des lignes avec leur statut");
            var result = await _mediator.Send(new GetLinesWithStatusQuery(), ct);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des lignes avec statut");
            return StatusCode(500, "Erreur interne du serveur");
        }
    }
}
