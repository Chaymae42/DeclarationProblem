// src/Core/Declaration.Application/Features/Problems/Queries/GetAllProblems/GetAllProblemsQueryHandler.cs
using Declaration.Application.Features.Problems.DTOs;
using Declaration.Domain.Entities;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Problems.Queries.GetAllProblems;

public class GetAllProblemsQueryHandler : IRequestHandler<GetAllProblemsQuery, IReadOnlyList<ProblemDto>>
{
    private readonly IProblemRepository _repo;

    public GetAllProblemsQueryHandler(IProblemRepository repo) => _repo = repo;

    public async Task<IReadOnlyList<ProblemDto>> Handle(GetAllProblemsQuery request, CancellationToken ct)
    {
        var list = await _repo.ListAsync(ct);

        // filtrage soft-delete
        if (!request.IncludeDisabled && typeof(Problem).GetProperty("IsDisabled") is not null)
            list = list.Where(p => !(p as Problem)!.IsDisabled).ToList();

        return list.Select(e => new ProblemDto { Id = e.Id, NameProb = e.NameProb }).ToList();

    }
}
