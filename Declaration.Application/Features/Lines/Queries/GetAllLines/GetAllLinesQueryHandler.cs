// src/Core/Declaration.Application/Features/Lines/Queries/GetAllLines/GetAllLinesQueryHandler.cs
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Declaration.Application.Features.Lines.DTOs;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Lines.Queries.GetAllLines;

public class GetAllLinesQueryHandler : IRequestHandler<GetAllLinesQuery, List<LineDto>>
{
    private readonly ILineRepository _repo;

    public GetAllLinesQueryHandler(ILineRepository repo) => _repo = repo;

    public async Task<List<LineDto>> Handle(GetAllLinesQuery request, CancellationToken ct)
    {
        var entities = await _repo.ListAsync(ct);

        // Soft-delete: masquer par défaut les lignes désactivées
        // (nécessite Line.IsDisabled : bool)
        if (!request.IncludeDisabled)
            entities = entities.Where(x => !x.IsDisabled).ToList();

        return entities.Select(e => new LineDto
        {
            Id = e.Id,
            NameLine = e.NameLine,
            TeamLeader = e.TeamLeader,
            Customer = e.Customer
        }).ToList();
    }
}
