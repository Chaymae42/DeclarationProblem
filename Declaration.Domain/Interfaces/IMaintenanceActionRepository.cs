using Declaration.Domain.Entities;

namespace Declaration.Domain.Interfaces;

public interface IMaintenanceActionRepository : IAsyncRepository<MaintenanceAction>
{
    Task<IReadOnlyList<MaintenanceAction>> GetByDeclarationAsync(int declarationId, CancellationToken ct = default);
    Task<IReadOnlyList<MaintenanceAction>> GetPendingByTechnicianAsync(int personId, CancellationToken ct = default);
}
