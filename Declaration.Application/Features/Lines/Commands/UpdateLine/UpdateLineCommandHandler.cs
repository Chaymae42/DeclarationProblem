// Features/Lines/Commands/UpdateLine/UpdateLineCommandHandler.cs
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Lines.Commands.UpdateLine;

public class UpdateLineCommandHandler : IRequestHandler<UpdateLineCommand, bool>
{
    private readonly ILineRepository _repo;
    public UpdateLineCommandHandler(ILineRepository repo) => _repo = repo;

    public async Task<bool> Handle(UpdateLineCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        var e = await _repo.GetByIdAsync(dto.Id, ct);
        if (e is null) return false;

        e.NameLine = dto.NameLine.Trim();
        e.TeamLeader = dto.TeamLeader?.Trim();
        e.Customer = dto.Customer?.Trim();

        await _repo.UpdateAsync(e, ct);
        return true;
    }
}
