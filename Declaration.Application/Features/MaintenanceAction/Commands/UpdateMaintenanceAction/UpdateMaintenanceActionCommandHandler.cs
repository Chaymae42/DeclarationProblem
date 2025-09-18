// Commands/UpdateMaintenanceAction/UpdateMaintenanceActionCommandHandler.cs
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.MaintenanceAction.Commands.UpdateMaintenanceAction;

public class UpdateMaintenanceActionCommandHandler : IRequestHandler<UpdateMaintenanceActionCommand, bool>
{
    private readonly IMaintenanceActionRepository _repo;
    private readonly IDefectTypeRepository _defects;

    public UpdateMaintenanceActionCommandHandler(IMaintenanceActionRepository repo, IDefectTypeRepository defects)
    {
        _repo = repo; _defects = defects;
    }

    public async Task<bool> Handle(UpdateMaintenanceActionCommand request, CancellationToken ct)
    {
        var d = request.Dto;
        var e = await _repo.GetByIdAsync(d.Id, ct);
        if (e is null) return false;

        _ = await _defects.GetByIdAsync(d.DefectTypeId, ct) ?? throw new Exception($"DefectType introuvable: {d.DefectTypeId}");

        bool? probe = e.ProbeChanged;
        if (!string.IsNullOrWhiteSpace(d.ProbeChanged))
        {
            if (d.ProbeChanged.Equals("oui", StringComparison.OrdinalIgnoreCase)) probe = true;
            else if (d.ProbeChanged.Equals("non", StringComparison.OrdinalIgnoreCase)) probe = false;
            else throw new Exception("ProbeChanged doit être 'oui' ou 'non'.");
        }

        e.DefectTypeId = d.DefectTypeId;
        e.RepairTime = d.RepairTime;
        e.EndTime = d.EndTime;
        e.TotalMinutes = d.TotalMinutes;  // ✅ AJOUTER TotalMinutes
        e.TmpNumber = d.TmpNumber;
        e.TmpCode = d.TmpCode;
        e.ProbeChanged = probe;

        // champs conditionnels (si "non", tu peux les vider)
        if (probe == true)
        {
            e.ProblemType = d.ProblemType;
            e.Cavities = d.Cavities;
            e.SonProblemChanged = d.SonProblemChanged;
            e.Comments = d.Comments;
        }
        else
        {
            e.ProblemType = d.ProblemType;         // ou = null si tu veux forcer le vidage
            e.Cavities = d.Cavities;               // idem
            e.SonProblemChanged = d.SonProblemChanged;
            e.Comments = d.Comments;
        }

        await _repo.UpdateAsync(e, ct);
        return true;
    }
}
