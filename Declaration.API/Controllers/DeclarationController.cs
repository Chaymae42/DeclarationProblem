// src/Presentation/Declaration.API/Controllers/DeclarationsController.cs
using Declaration.Application.Features.Declarations.Commands.CreateDeclaration;
using Declaration.Application.Features.Declarations.Commands.UpdateDeclaration;
using Declaration.Application.Features.Declarations.Commands.DisableDeclaration;
using Declaration.Application.Features.Declarations.DTOs;
using Declaration.Application.Features.Declarations.Queries.GetDeclaration;
using Declaration.Application.Features.Declarations.Queries.GetAllDeclarations;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Declaration.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeclarationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DeclarationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        //  CREATE
        [HttpPost]
        public async Task<ActionResult<DeclarationDto>> Create([FromBody] CreateDeclarationDto dto, CancellationToken ct)
        {
            var result = await _mediator.Send(new CreateDeclarationCommand(dto), ct);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        //  GET BY ID
        [HttpGet("{id:int}")]
        public async Task<ActionResult<DeclarationDto>> GetById(int id, CancellationToken ct)
        {
            var result = await _mediator.Send(new GetDeclarationQuery(id), ct);
            return result is null ? NotFound() : Ok(result);
        }

        //  GET All
        [HttpGet]
        public async Task<ActionResult<List<DeclarationDto>>> GetAll(CancellationToken ct)
        {
            var result = await _mediator.Send(new GetAllDeclarationsQuery(), ct);
            return Ok(result);
        }

        //  UPDATE
        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update(int id, [FromBody] UpdateDeclarationDto dto, CancellationToken ct)
        {
            if (id != dto.Id) return BadRequest("ID mismatch entre URL et corps de la requête.");

            var success = await _mediator.Send(new UpdateDeclarationCommand(dto), ct);
            return success ? NoContent() : NotFound();
        }

        //  DISABLE (Soft Delete)
        [HttpPatch("{id:int}/disable")]
        public async Task<ActionResult> Disable(int id, CancellationToken ct)
        {
            var success = await _mediator.Send(new DisableDeclarationCommand(id), ct);
            return success ? NoContent() : NotFound();
        }
    }
}
