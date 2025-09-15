// src/Presentation/Declaration.API/Controllers/PersonsController.cs
using Declaration.Application.Features.Persons.Commands.CreatePerson;
using Declaration.Application.Features.Persons.Commands.UpdatePerson;
using Declaration.Application.Features.Persons.Commands.DisablePerson;
using Declaration.Application.Features.Persons.DTOs;
using Declaration.Application.Features.Persons.Queries.GetPerson;
using Declaration.Application.Features.Persons.Queries.GetAllPersons;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Declaration.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PersonsController : ControllerBase
{
    private readonly IMediator _mediator;
    public PersonsController(IMediator mediator) => _mediator = mediator;

    // CREATE (Id = matricule saisi par l'utilisateur)
    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] CreatePersonDto dto, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreatePersonCommand(dto), ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    // UPDATE
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] PersonDto dto, CancellationToken ct)
    {
        if (dto.Id != id) return BadRequest("ID mismatch entre l'URL et le corps.");
        var ok = await _mediator.Send(new UpdatePersonCommand(dto), ct);
        return ok ? Ok("Personne mise à jour avec succès") : NotFound();
    }

    // DISABLE (soft delete)
    [HttpPatch("{id:int}/disable")]
    public async Task<IActionResult> Disable(int id, CancellationToken ct)
    {
        var ok = await _mediator.Send(new DisablePersonCommand(id), ct);
        return ok ? Ok("Personne désactivée avec succès") : NotFound();
    }

    // GET by Id
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PersonDto>> GetById(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetPersonQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    // GET all (includeDisabled=false par défaut)
    [HttpGet]
    public async Task<ActionResult<List<PersonDto>>> GetAll([FromQuery] bool includeDisabled = false, CancellationToken ct = default)
    {
        var list = await _mediator.Send(new GetAllPersonsQuery(includeDisabled), ct);
        return Ok(list);
    }
}
