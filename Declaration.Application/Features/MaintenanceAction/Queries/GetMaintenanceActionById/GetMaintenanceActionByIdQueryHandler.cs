// Queries/GetMaintenanceActionById/GetMaintenanceActionByIdQueryHandler.cs
using Declaration.Application.Features.MaintenanceAction.DTOs;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.MaintenanceAction.Queries.GetMaintenanceActionById;

public class GetMaintenanceActionByIdQueryHandler : IRequestHandler<GetMaintenanceActionByIdQuery, MaintenanceActionDto?>
{
    private readonly IMaintenanceActionRepository _repo;

    public GetMaintenanceActionByIdQueryHandler(IMaintenanceActionRepository repo) => _repo = repo;

    public async Task<MaintenanceActionDto?> Handle(GetMaintenanceActionByIdQuery request, CancellationToken ct)
    {
        var e = await _repo.GetByIdAsync(request.Id, ct);
        if (e is null) return null;

        var duration = e.GetTotalDuration(); // TimeSpan? (gère minuit)

        return new MaintenanceActionDto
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
            Comments = e.Comments,
            TotalMinutes = duration?.TotalMinutes
        };
    }
}
