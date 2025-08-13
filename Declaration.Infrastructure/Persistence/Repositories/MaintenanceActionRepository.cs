// Infrastructure/Persistence/Repositories/MaintenanceActionRepository.cs
using Declaration.Domain.Entities;
using Declaration.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Declaration.Infrastructure.Persistence.Repositories;

public class MaintenanceActionRepository : BaseRepository<MaintenanceAction>, IMaintenanceActionRepository
{
    public MaintenanceActionRepository(ApplicationDbContext db) : base(db) { }

    public async Task<IReadOnlyList<MaintenanceAction>> GetByDeclarationAsync(int declarationId, CancellationToken ct = default)
        => await _set.AsNoTracking()
            .Where(a => a.DeclarationId == declarationId)
            .Include(a => a.DefectType)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<MaintenanceAction>> GetPendingByTechnicianAsync(int personId, CancellationToken ct = default)
        => await _set.AsNoTracking()
            .Where(a => a.Declaration.PersonId == personId && a.EndTime == null)
            .Include(a => a.Declaration)
            .Include(a => a.DefectType)
            .ToListAsync(ct);
}
