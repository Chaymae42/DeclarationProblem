// Queries/GetOpenMaintenanceActions/GetOpenMaintenanceActionsQueryHandler.cs
using Declaration.Application.Features.MaintenanceAction.DTOs;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.MaintenanceAction.Queries.GetOpenMaintenanceActions;

public class GetOpenMaintenanceActionsQueryHandler : IRequestHandler<GetOpenMaintenanceActionsQuery, List<MaintenanceActionDto>>
{
    private readonly IMaintenanceActionRepository _repo;

    public GetOpenMaintenanceActionsQueryHandler(IMaintenanceActionRepository repo) => _repo = repo;

    public async Task<List<MaintenanceActionDto>> Handle(GetOpenMaintenanceActionsQuery request, CancellationToken ct)
    {
        var list = await _repo.ListAsync(x => x.EndTime == null, ct);

        var result = new List<MaintenanceActionDto>();
        foreach (var e in list)
        {
            result.Add(new MaintenanceActionDto
            {
                Id = e.Id,
                DeclarationId = e.DeclarationId,
                DefectTypeId = e.DefectTypeId,
                RepairTime = e.RepairTime?.ToTimeSpan(), // Conversion TimeOnly -> TimeSpan
                EndTime = e.EndTime?.ToTimeSpan(),       // Conversion TimeOnly -> TimeSpan
                TmpNumber = e.TmpNumber,
                TmpCode = e.TmpCode,
                ProbeChanged = e.ProbeChanged,
                ProblemType = e.ProblemType,
                Cavities = e.Cavities,
                SonProblemChanged = e.SonProblemChanged,
                Comments = e.Comments
            });
        }
        return result;
    }
}
