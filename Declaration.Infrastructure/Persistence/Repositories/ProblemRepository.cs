// Infrastructure/Persistence/Repositories/ProblemRepository.cs
using Declaration.Domain.Entities;
using Declaration.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Declaration.Infrastructure.Persistence.Repositories;

public class ProblemRepository : BaseRepository<Problem>, IProblemRepository
{
    public ProblemRepository(ApplicationDbContext db) : base(db) { }

    public async Task<IReadOnlyList<Problem>> GetByLineAsync(int lineId, CancellationToken ct = default)
        => await _db.Declarations.AsNoTracking()
            .Where(d => d.LineId == lineId)
            .Select(d => d.Problem)
            .Distinct()
            .ToListAsync(ct);
}
