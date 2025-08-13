// src/Core/Declaration.Application/Features/MaintenanceAction/Commands/CloseMaintenanceAction/CloseMaintenanceActionCommandHandler.cs
using MediatR;
using Declaration.Domain.Interfaces;

namespace Declaration.Application.Features.MaintenanceAction.Commands.CloseMaintenanceAction;

public class CloseMaintenanceActionCommandHandler : IRequestHandler<CloseMaintenanceActionCommand, bool>
{
    private readonly IMaintenanceActionRepository _repo;

    public CloseMaintenanceActionCommandHandler(IMaintenanceActionRepository repo) => _repo = repo;

    public async Task<bool> Handle(CloseMaintenanceActionCommand request, CancellationToken ct)
    {
        var e = await _repo.GetByIdAsync(request.Id, ct);
        if (e is null) return false;

        var end = request.EndTime ?? TimeOnly.FromDateTime(DateTime.UtcNow);
        e.Close(end); // ta méthode du domaine : met EndTime et Touch()

        await _repo.UpdateAsync(e, ct);
        return true;
    }
}
