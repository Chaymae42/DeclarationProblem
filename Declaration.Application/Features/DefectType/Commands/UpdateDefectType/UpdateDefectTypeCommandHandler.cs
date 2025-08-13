using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.DefectTypes.Commands.UpdateDefectType;

public class UpdateDefectTypeCommandHandler : IRequestHandler<UpdateDefectTypeCommand, bool>
{
    private readonly IDefectTypeRepository _repo;

    public UpdateDefectTypeCommandHandler(IDefectTypeRepository repo)
    {
        _repo = repo;
    }

    public async Task<bool> Handle(UpdateDefectTypeCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Dto.Id, ct);
        if (entity is null) return false;

        entity.Name = request.Dto.Name.Trim();

        await _repo.UpdateAsync(entity, ct);
        return true;
    }
}
