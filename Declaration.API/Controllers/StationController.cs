using Declaration.Application.Features.Stations.Commands.CreateStation;
using Declaration.Application.Features.Stations.Commands.DisableStation;
using Declaration.Application.Features.Stations.Commands.UpdateStation;
using Declaration.Application.Features.Stations.Queries.GetAllStations;
using Declaration.Application.Features.Stations.Queries.GetStationById;
using Declaration.Application.Features.Stations.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Declaration.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StationController : ControllerBase
{
    private readonly IMediator _mediator;
    public StationController(IMediator mediator) => _mediator = mediator;

    // GET all
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StationDto>>> GetAll([FromQuery] bool includeDisabled = false, CancellationToken ct = default)
    {
        var list = await _mediator.Send(new GetAllStationsQuery(includeDisabled), ct);
        return Ok(list);
    }

    // GET by Id
    [HttpGet("{id:int}")]
    public async Task<ActionResult<StationDto>> GetById(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetStationByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    // CREATE
    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] CreateStationDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateStationCommand(dto), ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    // UPDATE
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateStationDto dto, CancellationToken ct)
    {
        if (dto.Id != id) return BadRequest("Id mismatch.");
        var ok = await _mediator.Send(new UpdateStationCommand(dto), ct);
        return ok ? NoContent() : NotFound();
    }

    // DISABLE (soft delete)
    [HttpPatch("{id:int}/disable")]
    public async Task<IActionResult> Disable(int id, CancellationToken ct)
    {
        var ok = await _mediator.Send(new DisableStationCommand(id), ct);
        return ok ? NoContent() : NotFound();
    }
}
