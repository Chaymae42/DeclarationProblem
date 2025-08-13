// src/Core/Declaration.Application/Features/Declarations/Commands/CreateDeclaration/CreateDeclarationCommandHandler.cs
using Declaration.Application.Features.Declarations.DTOs;
using Declaration.Domain.Entities;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Declarations.Commands.CreateDeclaration;

public class CreateDeclarationCommandHandler : IRequestHandler<CreateDeclarationCommand, DeclarationDto>
{
    private readonly IDeclarationRepository _declarations;
    private readonly IPersonRepository _persons;
    private readonly ILineRepository _lines;
    private readonly IProblemRepository _problems;
    private readonly IDeclarationRepository _repo;

    public CreateDeclarationCommandHandler(

        IDeclarationRepository declarations,
        IPersonRepository persons,
        ILineRepository lines,
        IProblemRepository problems)
    {
        _declarations = declarations;
        _persons = persons;
        _lines = lines;
        _problems = problems;
    }
   

    public async Task<DeclarationDto> Handle(CreateDeclarationCommand request, CancellationToken ct)
    {
        var d = request.Dto;

        var person = await _persons.GetByIdAsync(d.PersonId, ct)
                     ?? throw new Exception($"Matricule introuvable: {d.PersonId}");

        var line = await _lines.GetByIdAsync(d.LineId, ct)
                   ?? throw new Exception($"Ligne introuvable: {d.LineId}");

        var problem = await _problems.GetByIdAsync(d.ProblemId, ct)
                      ?? throw new Exception($"Problème introuvable: {d.ProblemId}");

        var entity = new DeclarationEntity
        {
            PersonId = person.Id,
            LineId = line.Id,
            ProblemId = problem.Id,

            StartDowntime = d.StartDowntime,
            TMPNumber = d.TMPNumber,

            // snapshots automatiques
            TeamLeader = line.TeamLeader,     // <- signature chef de ligne depuis Line
            ProblemName = problem.NameProb     // <- libellé du problème

        };

        await _declarations.AddAsync(entity, ct);

        // On mappe en DTO
        return new DeclarationDto
        {
            Id = entity.Id,
            DeclarationDate = entity.DeclarationDate,
            StartDowntime = entity.StartDowntime,
            TMPNumber = entity.TMPNumber,
            IsDisabled = entity.IsDisabled,

            PersonId = entity.PersonId,
            LineId = entity.LineId,
            ProblemId = entity.ProblemId,

            // pour l'UI
            PersonName = person.FullName,
            LineName = line.NameLine,
            TeamLeader = entity.TeamLeader,
            ProblemName = entity.ProblemName
        };
    }
}
