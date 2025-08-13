using Declaration.Domain.Entities;

namespace Declaration.Domain.Interfaces;

public interface IProblemRepository : IAsyncRepository<Problem>
{
    Task<IReadOnlyList<Problem>> GetByLineAsync(int lineId, CancellationToken ct = default);
}
