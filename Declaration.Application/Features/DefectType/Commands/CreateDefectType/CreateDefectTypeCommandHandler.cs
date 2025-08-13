using Declaration.Domain.Entities;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.DefectTypes.Commands.CreateDefectType;

public class CreateDefectTypeCommandHandler : IRequestHandler<CreateDefectTypeCommand, int>
{
    private readonly IDefectTypeRepository _repo;

    public CreateDefectTypeCommandHandler(IDefectTypeRepository repo)
    {
        _repo = repo;
    }

    public async Task<int> Handle(CreateDefectTypeCommand request, CancellationToken ct)
    {
        var entity = new DefectType
        {
            Name = request.Dto.Name.Trim()
        };

        await _repo.AddAsync(entity, ct);
        return entity.Id;
    }
}
