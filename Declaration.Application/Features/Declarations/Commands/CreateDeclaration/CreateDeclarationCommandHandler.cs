// src/Core/Declaration.Application/Features/Declarations/Commands/CreateDeclaration/CreateDeclarationCommandHandler.cs
using Declaration.Application.Features.Declarations.DTOs;
using Declaration.Domain.Entities;
using Declaration.Domain.Interfaces;
using MediatR;
using Declaration.Application.Interfaces;
using Declaration.Domain.Events;
using Declaration.Domain.Enums;
using Microsoft.Extensions.Logging;

using CustomNotificationPublisher = Declaration.Application.Interfaces.INotificationPublisher;
using MediatrNotificationPublisher = MediatR.INotificationPublisher;

namespace Declaration.Application.Features.Declarations.Commands.CreateDeclaration;

public class CreateDeclarationCommandHandler : IRequestHandler<CreateDeclarationCommand, DeclarationDto>
{
    private readonly IDeclarationRepository _declarations;
    private readonly IPersonRepository _persons;
    private readonly ILineRepository _lines;
    private readonly IProblemRepository _problems;
    private readonly IDeclarationRepository _repo;
    private readonly CustomNotificationPublisher _notificationPublisher;
    private readonly ILogger<CreateDeclarationCommandHandler> _logger;


    public CreateDeclarationCommandHandler(

        IDeclarationRepository declarations,
        IPersonRepository persons,
        ILineRepository lines,
        IProblemRepository problems,
        CustomNotificationPublisher notificationPublisher,
        ILogger<CreateDeclarationCommandHandler> logger)
    {
        _declarations = declarations;
        _persons = persons;
        _lines = lines;
        _notificationPublisher = notificationPublisher;
        _problems = problems;
        _logger = logger;
    }
   

    public async Task<DeclarationDto> Handle(CreateDeclarationCommand request, CancellationToken ct)
    {
        var d = request.Dto;
        
        // ----- LOGGING DÉTAILLÉ DANS LE HANDLER -----
        _logger.LogInformation("HANDLER: Requête CreateDeclaration reçue. DTO: {@Dto}", d);
        _logger.LogInformation("HANDLER: PersonId={PersonId}, LineId={LineId}, ProblemId={ProblemId}", 
            d.PersonId, d.LineId, d.ProblemId);

        var person = await _persons.GetByIdAsync(d.PersonId, ct)
                     ?? throw new Exception($"Matricule introuvable: {d.PersonId}");

        var line = await _lines.GetByIdAsync(d.LineId, ct)
                   ?? throw new Exception($"Ligne introuvable: {d.LineId}");

        var problem = await _problems.GetByIdAsync(d.ProblemId, ct)
                      ?? throw new Exception($"Problème introuvable: {d.ProblemId}");

        var startDowntime = d.StartDowntime ?? TimeOnly.FromDateTime(DateTime.Now);


        var entity = new DeclarationEntity
        {
            PersonId = person.Id,
            LineId = line.Id,
            ProblemId = problem.Id,

            StartDowntime = TimeOnly.FromDateTime(DateTime.Now),
            TMPNumber = d.TMPNumber,

            // snapshots automatiques
            TeamLeader = line.TeamLeader,     // <- signature chef de ligne depuis Line
            ProblemName = problem.NameProb     // <- libellé du problème

        };

        await _declarations.AddAsync(entity, ct);


        if (entity.Id > 0)
        {
            // Déterminer la priorité basée sur le nom du problème
            var priority = DeterminePriority(problem.NameProb, line.Id);

            // Créer l'événement de notification
            var notificationEvent = new DeclarationCreatedEvent(
                declarationId: entity.Id,
                personId: entity.PersonId,
                lineId: entity.LineId,
                problemName: entity.ProblemName, // déjà rempli depuis problem.NameProb
                teamLeader: entity.TeamLeader,   // déjà rempli depuis line.TeamLeader
                startDateTime: entity.StartDowntime,
                priority: priority
            );

            // Publier l'événement vers RabbitMQ
            await _notificationPublisher.PublishDeclarationCreatedAsync(notificationEvent);
        }

        // On mappe en DTO
        return new DeclarationDto
        {
            Id = entity.Id,
            DeclarationDate = entity.DeclarationDate,
            StartDowntime = entity.StartDowntime,
            TMPNumber = entity.TMPNumber,
            IsDisabled = entity.IsDisabled,

            PersonId = entity.PersonId,
            LineId = entity.LineId,
            ProblemId = entity.ProblemId,

            // pour l'UI
            PersonName = person.FullName,
            LineName = line.NameLine,
            TeamLeader = entity.TeamLeader,
            ProblemName = entity.ProblemName
        };
    }

    // AJOUTER cette méthode privée pour déterminer la priorité
    private NotificationPriority DeterminePriority(string problemName, int lineId)
    {
        var problemLower = problemName.ToLower();

        // Mots-clés critiques qui nécessitent une alerte immédiate
        var criticalKeywords = new[] {
            "arrêt", "panne", "urgence", "critique", "sécurité", "stop",
            "accident", "danger", "feu", "électrique"
        };
        if (criticalKeywords.Any(keyword => problemLower.Contains(keyword)))
        {
            return NotificationPriority.Critical;
        }

        // Mots-clés pour problèmes importants
        var highKeywords = new[] {
            "défaut", "problème", "dysfonctionnement", "anomalie",
            "maintenance", "réparation", "blocage"
        };
        if (highKeywords.Any(keyword => problemLower.Contains(keyword)))
        {
            return NotificationPriority.High;
        }

        // Lignes de production critiques (adaptez selon votre usine)
        var criticalLines = new[] { 1, 2, 5, 10 }; // Exemple : lignes principales
        if (criticalLines.Contains(lineId))
        {
            return NotificationPriority.High;
        }

        // Par défaut : priorité moyenne
        return NotificationPriority.Medium;
    }
}
