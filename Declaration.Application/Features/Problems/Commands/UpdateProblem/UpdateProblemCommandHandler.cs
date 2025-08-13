// src/Core/Declaration.Application/Features/Problems/Commands/UpdateProblem/UpdateProblemCommandHandler.cs
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Problems.Commands.UpdateProblem;

public class UpdateProblemCommandHandler : IRequestHandler<UpdateProblemCommand, bool>
{
    private readonly IProblemRepository _repo;

    public UpdateProblemCommandHandler(IProblemRepository repo) => _repo = repo;

    public async Task<bool> Handle(UpdateProblemCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        var entity = await _repo.GetByIdAsync(dto.Id, ct);
        if (entity is null) return false;

        if (entity.IsDisabled) return false;

        var name = (dto.NameProb ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("NameProb est requis.");

        entity.NameProb = name;
        await _repo.UpdateAsync(entity, ct);
        return true;


    }
}
