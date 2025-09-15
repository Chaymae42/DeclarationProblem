// src/Core/Declaration.Application/Features/Declarations/Commands/CreateDeclaration/CreateDeclarationCommandHandler.cs
using Declaration.Application.Features.Declarations.DTOs;
using Declaration.Domain.Entities;
using Declaration.Domain.Interfaces;
using Declaration.Application.Common.Interfaces;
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
    private readonly IStationRepository _stations;
    private readonly IDeclarationRepository _repo;
    private readonly CustomNotificationPublisher _notificationPublisher;
    private readonly ILogger<CreateDeclarationCommandHandler> _logger;


    public CreateDeclarationCommandHandler(

        IDeclarationRepository declarations,
        IPersonRepository persons,
        ILineRepository lines,
        IProblemRepository problems,
        IStationRepository stations,
        CustomNotificationPublisher notificationPublisher,
        ILogger<CreateDeclarationCommandHandler> logger)
    {
        _declarations = declarations;
        _persons = persons;
        _lines = lines;
        _problems = problems;
        _stations = stations;
        _notificationPublisher = notificationPublisher;
        _logger = logger;
    }
   

    public async Task<DeclarationDto> Handle(CreateDeclarationCommand request, CancellationToken ct)
    {
        try
        {
            _logger.LogInformation("🚀 HANDLER: Début de CreateDeclaration - Thread: {ThreadId}", Environment.CurrentManagedThreadId);
            
            var d = request.Dto;
            _logger.LogInformation("📋 HANDLER: DTO reçu - PersonId: {PersonId}, LineId: {LineId}, ProblemId: {ProblemId}, TmpNumber: {TmpNumber}", 
                d.PersonId, d.LineId, d.ProblemId, d.TmpNumber);
            
            _logger.LogInformation("🔍 HANDLER: Vérification de l'existence des entités...");

        // Pour la création de déclaration, on accepte n'importe quel matricule
        // Pas de validation ni de création de personne - PersonId libre
        _logger.LogInformation("👤 HANDLER: Utilisation du matricule saisi (sans validation): {PersonId}", d.PersonId);
        
        // Essayer de récupérer la personne pour les logs, mais continuer même si elle n'existe pas
        var person = await _persons.GetByIdAsync(d.PersonId, ct);
        if (person != null)
        {
            _logger.LogInformation("✅ HANDLER: Personne existante trouvée - Nom: {FullName}, ID: {Id}", person.FullName, person.Id);
        }
        else
        {
            _logger.LogInformation("ℹ️ HANDLER: Matricule {PersonId} non trouvé dans la base, mais accepté pour la déclaration", d.PersonId);
            // Créer un objet Person temporaire SEULEMENT pour le mapping du résultat (pas sauvegardé)
            person = new Person 
            { 
                Id = d.PersonId, 
                FullName = $"Matricule {d.PersonId}", 
                Role = "Non défini" 
            };
        }

        // Vérifier que la ligne existe
        _logger.LogInformation("🏭 HANDLER: Recherche de la ligne avec ID: {LineId}", d.LineId);
        var line = await _lines.GetByIdAsync(d.LineId, ct);
        if (line == null)
        {
            _logger.LogError("❌ HANDLER: Ligne avec ID {LineId} introuvable", d.LineId);
            throw new ArgumentException($"Ligne introuvable: {d.LineId}. Veuillez vérifier que cette ligne existe dans la base de données.");
        }
        _logger.LogInformation("✅ HANDLER: Ligne trouvée - Nom: {NameLine}, TeamLeader: {TeamLeader}, ID: {Id}", line.NameLine, line.TeamLeader, line.Id);

        // Vérifier que le problème existe
        _logger.LogInformation("⚠️ HANDLER: Recherche du problème avec ID: {ProblemId}", d.ProblemId);
        var problem = await _problems.GetByIdAsync(d.ProblemId, ct);
        if (problem == null)
        {
            _logger.LogError("❌ HANDLER: Problème avec ID {ProblemId} introuvable", d.ProblemId);
            throw new ArgumentException($"Problème introuvable: {d.ProblemId}. Veuillez vérifier que ce problème existe dans la base de données.");
        }
        _logger.LogInformation("✅ HANDLER: Problème trouvé - Nom: {NameProb}, ID: {Id}", problem.NameProb, problem.Id);

        // Vérifier que la station existe
        _logger.LogInformation("⚠️ HANDLER: Recherche de la station avec ID: {StationId}", d.StationId);
        var station = await _stations.GetByIdAsync(d.StationId);
        if (station == null)
        {
            _logger.LogError("❌ HANDLER: Station avec ID {StationId} introuvable", d.StationId);
            throw new ArgumentException($"Station introuvable: {d.StationId}. Veuillez vérifier que cette station existe dans la base de données.");
        }
        _logger.LogInformation("✅ HANDLER: Station trouvée - Nom: {Name}, ID: {Id}", station.Name, station.Id);

        // StartDowntime est automatiquement défini à l'heure actuelle (UTC)
        var startDowntime = TimeOnly.FromDateTime(DateTime.UtcNow);
        _logger.LogInformation("⏰ HANDLER: StartDowntime calculé: {StartDowntime}", startDowntime);

        _logger.LogInformation("🏗️ HANDLER: Création de l'entité DeclarationEntity...");
        var entity = new DeclarationEntity
        {
            PersonId = person.Id,
            LineId = line.Id,
            ProblemId = problem.Id,
            StationId = d.StationId,

            StartDowntime = startDowntime,  // Heure actuelle automatique
            TMPNumber = d.TmpNumber,        // Utiliser TmpNumber du DTO
            // DeclarationDate est automatiquement définie par le constructeur

            // ✅ FORCER LE STATUT À 0 (DÉCLARATION FAITE) - Ignorer la valeur par défaut de la DB
            Status = 0,

            // snapshots automatiques
            TeamLeader = line.TeamLeader,     // <- signature chef de ligne depuis Line
            ProblemName = problem.NameProb     // <- libellé du problème

        };
        
        _logger.LogInformation("📝 HANDLER: Entité créée - PersonId: {PersonId}, LineId: {LineId}, ProblemId: {ProblemId}, Status: {Status}, TeamLeader: {TeamLeader}, ProblemName: {ProblemName}", 
            entity.PersonId, entity.LineId, entity.ProblemId, entity.Status, entity.TeamLeader, entity.ProblemName);

        _logger.LogInformation("💾 HANDLER: Sauvegarde de l'entité en base de données...");
        await _declarations.AddAsync(entity, ct);
        _logger.LogInformation("✅ HANDLER: Entité sauvegardée avec succès - ID généré: {Id}, Status après sauvegarde: {Status}", entity.Id, entity.Status);


        if (entity.Id > 0)
        {
            _logger.LogInformation("🔔 HANDLER: Création de l'événement de notification...");
            
            // Déterminer la priorité basée sur le nom du problème
            var priority = DeterminePriority(problem.NameProb, line.Id);
            _logger.LogInformation("🎯 HANDLER: Priorité déterminée: {Priority}", priority);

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
            _logger.LogInformation("📤 HANDLER: Publication de l'événement vers RabbitMQ...");
            await _notificationPublisher.PublishDeclarationCreatedAsync(notificationEvent);
            _logger.LogInformation("✅ HANDLER: Événement publié avec succès");
        }

        // On mappe en DTO
        _logger.LogInformation("🔄 HANDLER: Mapping vers DeclarationDto...");
        var result = new DeclarationDto
        {
            Id = entity.Id,
            DeclarationDate = entity.DeclarationDate,
            StartDowntime = entity.StartDowntime,
            TMPNumber = entity.TMPNumber,  // Mapper depuis l'entité
            IsDisabled = entity.IsDisabled,
            Status = entity.Status,         // Statut par défaut

            PersonId = entity.PersonId,
            LineId = entity.LineId,
            ProblemId = entity.ProblemId,
            StationId = entity.StationId,

            // Snapshots
            TeamLeader = entity.TeamLeader,
            ProblemName = entity.ProblemName,

            // Navigation simplifiée
            PersonName = person.FullName,
            LineName = line.NameLine,
            StationName = station?.Name,
            Problem = problem.NameProb,     // Alias pour ProblemName

            // Propriétés pour l'affichage
            Customer = line.Customer,       // Depuis Line
            NameLine = line.NameLine        // Alias pour LineName
        };
        
        _logger.LogInformation("✅ HANDLER: DeclarationDto créé avec succès - ID: {Id}, PersonName: {PersonName}, LineName: {LineName}", 
            result.Id, result.PersonName, result.LineName);
        
        _logger.LogInformation("📊 HANDLER: Détails complets du DTO - Customer: {Customer}, Problem: {Problem}, Status: {Status}, TMPNumber: {TMPNumber}", 
            result.Customer, result.Problem, result.Status, result.TMPNumber);
        
        return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "💥 HANDLER: ERREUR CRITIQUE dans CreateDeclaration - Type: {ExceptionType}, Message: {Message}, StackTrace: {StackTrace}", 
                ex.GetType().Name, ex.Message, ex.StackTrace);
            
            // Log des détails de l'exception
            if (ex.InnerException != null)
            {
                _logger.LogError("🔍 HANDLER: Exception interne - Type: {InnerExceptionType}, Message: {InnerMessage}", 
                    ex.InnerException.GetType().Name, ex.InnerException.Message);
            }
            
            throw; // Relancer l'exception pour que le contrôleur puisse la gérer
        }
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
