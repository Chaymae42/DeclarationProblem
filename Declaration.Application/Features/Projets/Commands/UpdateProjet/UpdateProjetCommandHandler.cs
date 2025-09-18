using Declaration.Application.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Projets.Commands.UpdateProjet;

public class UpdateProjetCommandHandler : IRequestHandler<UpdateProjetCommand, bool>
{
    private readonly IProjetRepository _repo;
    public UpdateProjetCommandHandler(IProjetRepository repo) => _repo = repo;

    public async Task<bool> Handle(UpdateProjetCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        var e = await _repo.GetByIdAsync(dto.Id, ct);
        if (e is null || e.IsDisabled) return false;

        e.Name = dto.Name.Trim();

        await _repo.UpdateAsync(e, ct);
        return true;
    }
}