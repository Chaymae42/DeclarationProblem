// src/Core/Declaration.Application/Features/Problems/Commands/CreateProblem/CreateProblemCommandHandler.cs
using Declaration.Domain.Entities;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Problems.Commands.CreateProblem;

public class CreateProblemCommandHandler : IRequestHandler<CreateProblemCommand, int>
{
    private readonly IProblemRepository _repo;

    public CreateProblemCommandHandler(IProblemRepository repo) => _repo = repo;

    public async Task<int> Handle(CreateProblemCommand request, CancellationToken ct)
    {
        var name = (request.Dto.NameProb ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("NameProb est requis.");

        var entity = new Problem { NameProb = name };
        var created = await _repo.AddAsync(entity, ct);
        return created.Id;
    }
}
