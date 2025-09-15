// Infrastructure/Persistence/Repositories/DeclarationRepository.cs
using Declaration.Domain.Entities;
using Declaration.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace Declaration.Infrastructure.Persistence.Repositories;

public class DeclarationRepository : BaseRepository<DeclarationEntity>, IDeclarationRepository
{
    public DeclarationRepository(ApplicationDbContext db) : base(db) { }

    public async Task<IReadOnlyList<DeclarationEntity>> GetByLineAsync(int lineId, CancellationToken ct = default)
    {
        return await _db.Set<DeclarationEntity>()
            // .Include(d => d.Person) // SUPPRIMÉ - plus de relation FK vers Person
            .Include(d => d.Line)
            .Include(d => d.Problem)
            .Where(d => d.LineId == lineId && !d.IsDisabled)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<DeclarationEntity>> GetByPersonAsync(int personId, CancellationToken ct = default)
    {
        return await _db.Set<DeclarationEntity>()
            // .Include(d => d.Person) // SUPPRIMÉ - plus de relation FK vers Person
            .Include(d => d.Line)
            .Include(d => d.Problem)
            .Where(d => d.PersonId == personId && !d.IsDisabled)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<DeclarationEntity>> GetByProblemAsync(int problemId, CancellationToken ct = default)
    {
        return await _db.Set<DeclarationEntity>()
            // .Include(d => d.Person) // SUPPRIMÉ - plus de relation FK vers Person
            .Include(d => d.Line)
            .Include(d => d.Problem)
            .Where(d => d.ProblemId == problemId && !d.IsDisabled)
            .ToListAsync(ct);
    }

}

