using Declaration.Domain.Entities;
using Declaration.Domain.Interfaces;

namespace Declaration.Application.Interfaces;

public interface IProjetRepository : IAsyncRepository<Projet>
{
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
}
