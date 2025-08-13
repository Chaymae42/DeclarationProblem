// src/Core/Declaration.Application/Features/Problems/Queries/GetProblem/GetProblemQueryHandler.cs
using Declaration.Application.Features.Problems.DTOs;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Problems.Queries.GetProblem;

public class GetProblemQueryHandler : IRequestHandler<GetProblemQuery, ProblemDto?>
{
    private readonly IProblemRepository _repo;

    public GetProblemQueryHandler(IProblemRepository repo) => _repo = repo;

    public async Task<ProblemDto?> Handle(GetProblemQuery request, CancellationToken ct)
    {
        var e = await _repo.GetByIdAsync(request.Id, ct);
        return e is null ? null : new ProblemDto { Id = e.Id, NameProb = e.NameProb };
    }
}
