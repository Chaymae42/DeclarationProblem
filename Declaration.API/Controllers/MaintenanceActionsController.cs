// src/API/Controllers/MaintenanceActionsController.cs
using Declaration.Application.Features.MaintenanceAction.Commands.CloseMaintenanceAction;
using Declaration.Application.Features.MaintenanceAction.Commands.CreateMaintenanceAction;
using Declaration.Application.Features.MaintenanceAction.Commands.UpdateMaintenanceAction;
using Declaration.Application.Features.MaintenanceAction.DTOs;
using Declaration.Application.Features.MaintenanceAction.Queries.GetMaintenanceActionById;
using Declaration.Application.Features.MaintenanceAction.Queries.GetAllMaintenanceActions;
using Declaration.Application.Features.MaintenanceAction.Queries.GetOpenMaintenanceActions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Declaration.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MaintenanceActionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public MaintenanceActionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<MaintenanceActionDto>> Create(CreateMaintenanceActionDto dto)
    {
        var result = await _mediator.Send(new CreateMaintenanceActionCommand(dto));
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, UpdateMaintenanceActionDto dto)
    {
        dto.Id = id;
        var success = await _mediator.Send(new UpdateMaintenanceActionCommand(dto));
        if (!success) return NotFound();
        return NoContent();
    }

    [HttpPost("{id}/close")]
    public async Task<ActionResult> Close(int id)
    {
        var success = await _mediator.Send(new CloseMaintenanceActionCommand(id));
        if (!success) return NotFound();
        return NoContent();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MaintenanceActionDto>> GetById(int id)
    {
        var result = await _mediator.Send(new GetMaintenanceActionByIdQuery(id));
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult<List<MaintenanceActionDto>>> GetAll()
    {
        var result = await _mediator.Send(new GetAllMaintenanceActionsQuery());
        return Ok(result);
    }

    [HttpGet("open")]
    public async Task<ActionResult<List<MaintenanceActionDto>>> GetOpen()
    {
        var result = await _mediator.Send(new GetOpenMaintenanceActionsQuery());
        return Ok(result);
    }

    [HttpGet("server-time")]
    public ActionResult<DateTime> GetServerTime()
    {
        // Retourner l'heure actuelle du serveur
        return Ok(DateTime.Now);
    }
}
