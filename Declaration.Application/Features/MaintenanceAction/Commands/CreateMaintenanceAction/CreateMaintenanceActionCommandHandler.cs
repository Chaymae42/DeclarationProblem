// Commands/CreateMaintenanceAction/CreateMaintenanceActionCommandHandler.cs
using Declaration.Domain.Interfaces;
using MediatR;
using MaintenanceActionEntity = Declaration.Domain.Entities.MaintenanceAction;


namespace Declaration.Application.Features.MaintenanceAction.Commands.CreateMaintenanceAction;

public class CreateMaintenanceActionCommandHandler : IRequestHandler<CreateMaintenanceActionCommand, int>
{


    private readonly IMaintenanceActionRepository _repo;
        private readonly IDeclarationRepository _declarations;
        private readonly IDefectTypeRepository _defects;

        public CreateMaintenanceActionCommandHandler(
            IMaintenanceActionRepository repo,
            IDeclarationRepository declarations,
            IDefectTypeRepository defects)
        {
            _repo = repo; _declarations = declarations; _defects = defects;
        }

        public async Task<int> Handle(CreateMaintenanceActionCommand request, CancellationToken ct)
        {
            var d = request.Dto;

            // vérifier FKs
            _ = await _declarations.GetByIdAsync(d.DeclarationId, ct) ?? throw new Exception($"Declaration introuvable: {d.DeclarationId}");
            _ = await _defects.GetByIdAsync(d.DefectTypeId, ct) ?? throw new Exception($"DefectType introuvable: {d.DefectTypeId}");

            bool? ProbeChanged = null;
            if (!string.IsNullOrWhiteSpace(d.ProbeChanged))
            {
                if (d.ProbeChanged.Equals("oui", StringComparison.OrdinalIgnoreCase)) ProbeChanged = true;
                else if (d.ProbeChanged.Equals("non", StringComparison.OrdinalIgnoreCase)) ProbeChanged = false;
                else throw new Exception("ProbeChanged doit être 'oui' ou 'non'.");
            }

            // Utiliser TotalMinutes du DTO ou calculer automatiquement si pas fourni
            double? totalMinutes = d.TotalMinutes;
            if (!totalMinutes.HasValue && d.RepairTime.HasValue && d.EndTime.HasValue)
            {
                var start = d.RepairTime.Value;
                var end = d.EndTime.Value;
                
                // Gérer le passage de minuit
                if (end < start)
                {
                    end = end.Add(TimeSpan.FromDays(1));
                }
                
                var duration = end - start;
                totalMinutes = duration.TotalMinutes;
            }

            var entity = new MaintenanceActionEntity
            {
                DeclarationId = d.DeclarationId,
                DefectTypeId = d.DefectTypeId,

                RepairTime = d.RepairTime,
                EndTime = d.EndTime,
                TotalMinutes = totalMinutes,

                TmpNumber = d.TmpNumber,
                TmpCode = d.TmpCode,

                ProbeChanged = ProbeChanged,
                ProblemType = d.ProblemType,
                Cavities = d.Cavities,
                SonProblemChanged = d.SonProblemChanged,
                Comments = d.Comments
            };

            await _repo.AddAsync(entity, ct);
            return entity.Id;
        }
    }
