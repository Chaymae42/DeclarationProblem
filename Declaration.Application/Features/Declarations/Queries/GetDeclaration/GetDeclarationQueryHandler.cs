// src/Core/Declaration.Application/Features/Declarations/Queries/GetDeclaration/GetDeclarationQueryHandler.cs
using Declaration.Application.Features.Declarations.DTOs;
using Declaration.Domain.Interfaces;
using Declaration.Application.Common.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Declarations.Queries.GetDeclaration;

public class GetDeclarationQueryHandler : IRequestHandler<GetDeclarationQuery, DeclarationDto?>
{
    private readonly IDeclarationRepository _declarations;
    private readonly IPersonRepository _persons;
    private readonly ILineRepository _lines;
    private readonly IProblemRepository _problems;
    private readonly IStationRepository _stations;

    public GetDeclarationQueryHandler(
        IDeclarationRepository declarations,
        IPersonRepository persons,
        ILineRepository lines,
        IProblemRepository problems,
        IStationRepository stations)
    {
        _declarations = declarations;
        _persons = persons;
        _lines = lines;
        _problems = problems;
        _stations = stations;
    }

    public async Task<DeclarationDto?> Handle(GetDeclarationQuery request, CancellationToken ct)
    {
        var e = await _declarations.GetByIdAsync(request.Id, ct);
        if (e is null || e.IsDisabled) return null;

        // Récupérer noms (au besoin)
        var person = await _persons.GetByIdAsync(e.PersonId, ct);
        var line = await _lines.GetByIdAsync(e.LineId, ct);
        var problem = await _problems.GetByIdAsync(e.ProblemId, ct);
        var station = e.StationId.HasValue ? await _stations.GetByIdAsync(e.StationId.Value) : null;

        return new DeclarationDto
        {
            Id = e.Id,
            DeclarationDate = e.DeclarationDate,
            StartDowntime = e.StartDowntime,     
            TMPNumber = e.TMPNumber,             
            IsDisabled = e.IsDisabled,
            Status = e.Status,  // Ajouter le statut

            PersonId = e.PersonId,
            LineId = e.LineId,
            ProblemId = e.ProblemId,
            StationId = e.StationId,

            // Snapshots (déjà sur l'entité)
            TeamLeader = e.TeamLeader,
            ProblemName = e.ProblemName,

            // Pour l'UI (navigations)
            PersonName = person?.FullName,
            LineName = line?.NameLine,
            StationName = station?.Name,
            Customer = line?.Customer,
            NameLine = line?.NameLine,
            Problem = e.ProblemName
        };
    }
}
