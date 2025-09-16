using Declaration.Domain.Entities;
using Declaration.Application.Interfaces;
using Declaration.Infrastructure.Persistence;
using Declaration.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Declaration.Infrastructure.Repositories;

public class ProjetRepository : BaseRepository<Projet>, IProjetRepository
{
    public ProjetRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _set.AnyAsync(p => p.Name == name, cancellationToken);
    }
}
