// src/Presentation/Declaration.API/Controllers/TraceabilityController.cs
using Declaration.Application.Features.Traceability.Commands.AddDetail;
using Declaration.Application.Features.Traceability.Commands.CreateHeader;
using Declaration.Application.Features.Traceability.Commands.UpdateDetail;
using Declaration.Application.Features.Traceability.Commands.UpdateHeader;
using Declaration.Application.Features.Traceability.DTOs;
using Declaration.Application.Features.Traceability.Queries.GetAllDetails;
using Declaration.Application.Features.Traceability.Queries.GetAllHeaders;
using Declaration.Application.Features.Traceability.Queries.GetDetail;
using Declaration.Application.Features.Traceability.Queries.GetHeader;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Declaration.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TraceabilityController : ControllerBase
{
    private readonly IMediator _mediator;
    public TraceabilityController(IMediator mediator) => _mediator = mediator;

    // === HEADERS ===

    // Create header
    [HttpPost("headers")]
    public async Task<ActionResult<TraceabilityHeaderDto>> CreateHeader(
        [FromBody] CreateTraceabilityHeaderDto dto,
        CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateTraceabilityHeaderCommand(dto), ct);
        return Ok(result); // Retourner 200 au lieu de 201 pour éviter le conflit avec le client NSwag
    }

    // Update header
    [HttpPut("headers/{id:int}")]
    public async Task<IActionResult> UpdateHeader(
        int id,
        [FromBody] UpdateTraceabilityHeaderDto dto,
        CancellationToken ct)
    {
        if (id != dto.Id) return BadRequest("ID mismatch.");
        var ok = await _mediator.Send(new UpdateTraceabilityHeaderCommand(dto), ct);
        return ok ? Ok("En-tête de traçabilité mis à jour avec succès") : NotFound();
    }

    // Get header + details
    [HttpGet("headers/{id:int}")]
    public async Task<ActionResult<TraceabilityHeaderDto>> GetHeaderById(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetTraceabilityHeaderQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    // Get all headers (sans détails pour rester léger)
    [HttpGet("headers")]
    public async Task<ActionResult<List<TraceabilityHeaderDto>>> GetAllHeaders(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllTraceabilityHeadersQuery(), ct);
        return Ok(result);
    }

    // === DETAILS ===

    // Add detail to header
    [HttpPost("headers/{headerId:int}/details")]
    public async Task<ActionResult<int>> AddDetail(
        int headerId,
        [FromBody] CreateTraceabilityDetailDto dto,
        CancellationToken ct)
    {
        dto.TraceabilityHeaderId = headerId;
        var id = await _mediator.Send(new AddTraceabilityDetailCommand(dto), ct);
        return Ok(id); // Retourner 200 au lieu de 201 pour éviter le conflit avec le client NSwag
    }

    // Update detail
    [HttpPut("details/{id:int}")]
    public async Task<IActionResult> UpdateDetail(
        int id,
        [FromBody] UpdateTraceabilityDetailDto dto,
        CancellationToken ct)
    {
        if (id != dto.Id) return BadRequest("ID mismatch.");
        var ok = await _mediator.Send(new UpdateTraceabilityDetailCommand(dto), ct);
        return ok ? Ok("Détail de traçabilité mis à jour avec succès") : NotFound();
    }



    [HttpGet("details/{id:int}")]
    public async Task<ActionResult<TraceabilityDetailDto>> GetDetailById(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetTraceabilityDetailQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("details")]
    public async Task<ActionResult<List<TraceabilityDetailDto>>> GetAllDetailsByHeader(
        int headerId,
        CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllTraceabilityDetailsQuery(headerId), ct);
        return Ok(result);
    }
}
