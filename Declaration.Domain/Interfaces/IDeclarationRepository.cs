using Declaration.Domain.Entities;



namespace Declaration.Domain.Interfaces;

public interface IDeclarationRepository : IAsyncRepository<DeclarationEntity>
{
    Task<IReadOnlyList<DeclarationEntity>> GetByLineAsync(int lineId, CancellationToken ct = default);
    Task<IReadOnlyList<DeclarationEntity>> GetByPersonAsync(int personId, CancellationToken ct = default);
    Task<IReadOnlyList<DeclarationEntity>> GetByProblemAsync(int problemId, CancellationToken ct = default);
}
