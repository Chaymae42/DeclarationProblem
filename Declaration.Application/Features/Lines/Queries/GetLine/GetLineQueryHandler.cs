// Features/Lines/Queries/GetLine/GetLineQueryHandler.cs
using Declaration.Application.Features.Lines.DTOs;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Lines.Queries.GetLine;

public class GetLineQueryHandler : IRequestHandler<GetLineQuery, LineDto?>
{
    private readonly ILineRepository _repo;
    public GetLineQueryHandler(ILineRepository repo) => _repo = repo;

    public async Task<LineDto?> Handle(GetLineQuery request, CancellationToken ct)
    {
        var e = await _repo.GetByIdAsync(request.Id, ct);
        return e is null ? null : new LineDto
        {
            Id = e.Id,
            NameLine = e.NameLine,
            TeamLeader = e.TeamLeader,
            Customer = e.Customer
        };
    }
}
