// Features/Lines/Commands/CreateLine/CreateLineCommandHandler.cs
using Declaration.Domain.Entities;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Lines.Commands.CreateLine;

public class CreateLineCommandHandler : IRequestHandler<CreateLineCommand, int>
{
    private readonly ILineRepository _repo;
    public CreateLineCommandHandler(ILineRepository repo) => _repo = repo;

    public async Task<int> Handle(CreateLineCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        var entity = new Line
        {
            NameLine = dto.NameLine.Trim(),
            TeamLeader = dto.TeamLeader?.Trim(),
            Customer = dto.Customer?.Trim()
        };
        await _repo.AddAsync(entity, ct);
        return entity.Id;
    }
}
