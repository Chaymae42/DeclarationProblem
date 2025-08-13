using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.DefectTypes.Commands.DisableDefectType;

public class DisableDefectTypeCommandHandler : IRequestHandler<DisableDefectTypeCommand, bool>
{
    private readonly IDefectTypeRepository _repo;

    public DisableDefectTypeCommandHandler(IDefectTypeRepository repo)
    {
        _repo = repo;
    }

    public async Task<bool> Handle(DisableDefectTypeCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct);
        if (entity is null) return false;

        entity.IsActive = false; // champ hérité de BaseEntity
        await _repo.UpdateAsync(entity, ct);

        return true;
    }
}
