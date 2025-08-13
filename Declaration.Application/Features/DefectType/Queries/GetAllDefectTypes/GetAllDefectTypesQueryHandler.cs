using Declaration.Application.Features.DefectTypes.DTOs;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.DefectTypes.Queries.GetAllDefectTypes;

public class GetAllDefectTypesQueryHandler : IRequestHandler<GetAllDefectTypesQuery, List<DefectTypeDto>>
{
    private readonly IDefectTypeRepository _repo;

    public GetAllDefectTypesQueryHandler(IDefectTypeRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<DefectTypeDto>> Handle(GetAllDefectTypesQuery request, CancellationToken ct)
    {
        var entities = await _repo.ListAsync(ct);
        return entities.Select(e => new DefectTypeDto
        {
            Id = e.Id,
            Name = e.Name
        }).ToList();
    }
}
