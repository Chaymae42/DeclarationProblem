// Commands/UpdateDeclaration/UpdateDeclarationCommandHandler.cs
using Declaration.Domain.Interfaces;
using MediatR;


namespace Declaration.Application.Features.Declarations.Commands.UpdateDeclaration;

public class UpdateDeclarationCommandHandler : IRequestHandler<UpdateDeclarationCommand, bool>
{

    private readonly IDeclarationRepository _declarations;
    private readonly IPersonRepository _persons;
    private readonly ILineRepository _lines;
    private readonly IProblemRepository _problems;


    public UpdateDeclarationCommandHandler(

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

    public async Task<bool> Handle(UpdateDeclarationCommand request, CancellationToken ct)
    {
        var d = request.Dto;
        var status = request.Status;

        var entity = await _declarations.GetByIdAsync(d.Id, ct);
        if (entity is null) return false;

        // Vérifier FKs
        var person = await _persons.GetByIdAsync(d.PersonId, ct);
        if (person is null) throw new Exception($"Matricule introuvable: {d.PersonId}");

        var line = await _lines.GetByIdAsync(d.LineId, ct)
                   ?? throw new Exception($"Ligne introuvable: {d.LineId}");

        var problem = await _problems.GetByIdAsync(d.ProblemId, ct)
                   ?? throw new Exception($"Problème introuvable: {d.ProblemId}");

        // Mettre à jour champs (ne JAMAIS toucher DeclarationDate ici)
        entity.PersonId = person.Id;
        entity.LineId = line.Id;
        entity.ProblemId = problem.Id;
        entity.StartDowntime = d.StartDowntime; // TimeOnly direct (mappé 'time' en BDD)
        entity.TMPNumber = d.TMPNumber;
        
        // ✅ METTRE À JOUR LE STATUT DANS LA BASE DE DONNÉES
        entity.Status = status;

        // Snapshots (si tu changes de ligne/problème, on met à jour les copies)
        entity.TeamLeader = line.TeamLeader;
        entity.ProblemName = problem.NameProb;

        await _declarations.UpdateAsync(entity, ct);
        return true;
    }
}
