// src/Core/Declaration.Application/Features/Declarations/Queries/GetDeclarationsByLine/GetDeclarationsByLineQueryHandler.cs
using Declaration.Application.Features.Declarations.DTOs;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Declarations.Queries.GetAllDeclarations;

public class GetAllDeclarationsQueryHandler : IRequestHandler<GetAllDeclarationsQuery, List<DeclarationDto>>

{
    private readonly IDeclarationRepository _declarations;
    private readonly IPersonRepository _persons;
    private readonly ILineRepository _lines;

    public GetAllDeclarationsQueryHandler(
        IDeclarationRepository declarations,
        IPersonRepository persons,
        ILineRepository lines)
    {
        _declarations = declarations;
        _persons = persons;
        _lines = lines;
    }

    public async Task<List<DeclarationDto>> Handle(GetAllDeclarationsQuery request, CancellationToken ct)
    {
        var list = await _declarations.ListAsync(ct);
        list = list.Where(d => !d.IsDisabled).ToList();

        var result = new List<DeclarationDto>(list.Count);
        foreach (var e in list)
        {
            var person = await _persons.GetByIdAsync(e.PersonId, ct);
            var line = await _lines.GetByIdAsync(e.LineId, ct);

            result.Add(new DeclarationDto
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

                TeamLeader = e.TeamLeader,
                ProblemName = e.ProblemName,

                PersonName = person?.FullName,
                LineName = line?.NameLine,
                Customer = line?.Customer,
                NameLine = line?.NameLine,
                Problem = e.ProblemName
            });
        }

        return result;
    }
}
