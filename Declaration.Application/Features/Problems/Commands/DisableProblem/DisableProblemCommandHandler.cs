// src/Core/Declaration.Application/Features/Problems/Commands/DisableProblem/DisableProblemCommandHandler.cs
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Problems.Commands.DisableProblem;

public class DisableProblemCommandHandler : IRequestHandler<DisableProblemCommand, bool>
{
    private readonly IProblemRepository _repo;

    public DisableProblemCommandHandler(IProblemRepository repo) => _repo = repo;

    public async Task<bool> Handle(DisableProblemCommand request, CancellationToken ct)
    {
        if (request.Id <= 0) return false;

        var entity = await _repo.GetByIdAsync(request.Id, ct);
        if (entity is null) return false;

        // nécessite Problem.IsDisabled = true/false
        entity.IsDisabled = true;
        await _repo.UpdateAsync(entity, ct);
        return true;
    }
}
