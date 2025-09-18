using Declaration.Application.Features.Projets.DTOs;
using Declaration.Application.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Projets.Queries.GetAllProjets;

public class GetAllProjetsQueryHandler : IRequestHandler<GetAllProjetsQuery, List<ProjetDto>>
{
    private readonly IProjetRepository _repo;
    public GetAllProjetsQueryHandler(IProjetRepository repo) => _repo = repo;

    public async Task<List<ProjetDto>> Handle(GetAllProjetsQuery request, CancellationToken ct)
    {
        var list = await _repo.ListAsync(ct);
        if (!request.IncludeDisabled)
            list = list.Where(p => !p.IsDisabled).ToList();

        return list.Select(e => new ProjetDto
        {
            Id = e.Id,
            Name = e.Name,
            IsDisabled = e.IsDisabled
        }).ToList();
    }
}