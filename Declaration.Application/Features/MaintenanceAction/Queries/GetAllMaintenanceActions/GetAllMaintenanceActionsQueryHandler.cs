// src/Core/Declaration.Application/Features/MaintenanceAction/Queries/GetAllMaintenanceActions/GetAllMaintenanceActionsQueryHandler.cs
using MediatR;
using Declaration.Application.Features.MaintenanceAction.DTOs;
using Declaration.Domain.Interfaces;

namespace Declaration.Application.Features.MaintenanceAction.Queries.GetAllMaintenanceActions;

public class GetAllMaintenanceActionsQueryHandler
    : IRequestHandler<GetAllMaintenanceActionsQuery, List<MaintenanceActionDto>>
{
    private readonly IMaintenanceActionRepository _repo;

    public GetAllMaintenanceActionsQueryHandler(IMaintenanceActionRepository repo) => _repo = repo;

    public async Task<List<MaintenanceActionDto>> Handle(GetAllMaintenanceActionsQuery request, CancellationToken ct)
    {
        var list = await _repo.ListAsync(ct);
        var result = new List<MaintenanceActionDto>(list.Count);

        foreach (var e in list)
        {
            var duration = e.GetTotalDuration();
            result.Add(new MaintenanceActionDto
            {
                Id = e.Id,
                DeclarationId = e.DeclarationId,
                DefectTypeId = e.DefectTypeId,
                RepairTime = e.RepairTime,
                EndTime = e.EndTime,
                TmpNumber = e.TmpNumber,
                TmpCode = e.TmpCode,
                ProbeChanged = e.ProbeChanged,
                ProblemType = e.ProblemType,
                Cavities = e.Cavities,
                SonProblemChanged = e.SonProblemChanged,
                Comments = e.Comments,
                TotalMinutes = duration?.TotalMinutes
            });
        }

        return result;
    }
}
