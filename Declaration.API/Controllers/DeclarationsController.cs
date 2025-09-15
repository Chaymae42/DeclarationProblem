// src/Presentation/Declaration.API/Controllers/DeclarationsController.cs

using Declaration.Application.Features.Declarations.Commands.CreateDeclaration;
using Declaration.Application.Features.Declarations.Commands.DisableDeclaration;
using Declaration.Application.Features.Declarations.Commands.UpdateDeclaration;
using Declaration.Application.Features.Declarations.Commands.ResolveDeclaration; 
using Declaration.Application.Features.Declarations.DTOs;
using Declaration.Application.Features.Declarations.Queries.GetAllDeclarations;
using Declaration.Application.Features.Declarations.Queries.GetDeclaration;
using Declaration.Application.Interfaces;   // INotificationPublisher
using Declaration.Domain.Enums;            // NotificationPriority
using Declaration.Domain.Events;           // DeclarationCreatedEvent / DeclarationResolvedEvent
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Declaration.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeclarationsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<DeclarationsController> _logger;

        public DeclarationsController(IMediator mediator, ILogger<DeclarationsController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        // CREATE
        [HttpPost]
        public async Task<ActionResult<DeclarationDto>> Create([FromBody] CreateDeclarationDto dto, CancellationToken ct)
        {
            _logger.LogInformation("CONTROLLER: Requête CreateDeclaration reçue. DTO: {@Dto}", dto);
            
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
                var result = await _mediator.Send(new CreateDeclarationCommand(dto), ct);
                _logger.LogInformation("CONTROLLER: Déclaration créée avec succès, ID: {Id}", result.Id);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CONTROLLER: Erreur lors de la création de la déclaration");
                return StatusCode(500, "Erreur interne du serveur");
            }
        }

        // GET BY ID
        [HttpGet("{id:int}")]
        public async Task<ActionResult<DeclarationDto>> GetById(int id, CancellationToken ct)
        {
            var result = await _mediator.Send(new GetDeclarationQuery(id), ct);
            return result is null ? NotFound() : Ok(result);
        }

        // GET All
        [HttpGet]
        public async Task<ActionResult<List<DeclarationDto>>> GetAll(CancellationToken ct)
        {
            var result = await _mediator.Send(new GetAllDeclarationsQuery(), ct);
            return Ok(result);
        }

        // UPDATE
        [HttpPut("{id:int}/status/{status:int}")]
        public async Task<ActionResult> Update(int id, int status, [FromBody] UpdateDeclarationDto dto, CancellationToken ct)
        {
            if (status is < 0 or > 3) return BadRequest("Statut invalide (0,1,2,3).");

            if (id != dto.Id) return BadRequest("ID mismatch entre URL et corps de la requête.");
            var success = await _mediator.Send(new UpdateDeclarationCommand(dto, status), ct);
            return success ? Ok("Déclaration mise à jour avec succès") : NotFound();
        }

        // DISABLE (Soft Delete)
        [HttpPatch("{id:int}/disable")]
        public async Task<ActionResult> Disable(int id, CancellationToken ct)
        {
            var success = await _mediator.Send(new DisableDeclarationCommand(id), ct);
            return success ? Ok("Déclaration désactivée avec succès") : NotFound();
        }

        // ⭐⭐⭐ NOUVELLE MÉTHODE : RESOLVE DECLARATION ⭐⭐⭐
        [HttpPut("{id:int}/resolve")]
        public async Task<ActionResult> ResolveDeclaration(int id, [FromBody] ResolveDeclarationDto dto, CancellationToken ct)
        {
            try
            {
                var command = new ResolveDeclarationCommand
                {
                    DeclarationId = id,
                    ResolvedBy = dto.ResolvedBy,
                    Resolution = dto.Resolution
                };

                var success = await _mediator.Send(command, ct);

                if (success)
                {
                    return Ok(new
                    {
                        Success = true,
                        Message = "Déclaration résolue avec succès",
                        DeclarationId = id,
                        ResolvedBy = dto.ResolvedBy,
                        ResolvedAt = DateTime.UtcNow
                    });
                }
                else
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = "Déclaration introuvable ou déjà résolue",
                        DeclarationId = id
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Erreur lors de la résolution de la déclaration",
                    Error = ex.Message,
                    DeclarationId = id
                });
            }
        }
    }
}