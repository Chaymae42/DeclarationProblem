using Declaration.Application.Features.DefectTypes.DTOs;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.DefectTypes.Queries.GetDefectType;

public class GetDefectTypeQueryHandler : IRequestHandler<GetDefectTypeQuery, DefectTypeDto?>
{
    private readonly IDefectTypeRepository _repo;

    public GetDefectTypeQueryHandler(IDefectTypeRepository repo)
    {
        _repo = repo;
    }

    public async Task<DefectTypeDto?> Handle(GetDefectTypeQuery request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct);
        if (entity is null) return null;

        return new DefectTypeDto
        {
            Id = entity.Id,
            Name = entity.Name
        };
    }
}
