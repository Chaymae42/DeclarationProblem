using Declaration.Domain.Entities;
using Declaration.Application.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Projets.Commands.CreateProjet;

public class CreateProjetCommandHandler : IRequestHandler<CreateProjetCommand, int>
{
    private readonly IProjetRepository _repo;
    public CreateProjetCommandHandler(IProjetRepository repo) => _repo = repo;

    public async Task<int> Handle(CreateProjetCommand request, CancellationToken ct)
    {
        var d = request.Dto;

        // Vérifier si le projet existe déjà
        var existingProjet = await _repo.ExistsByNameAsync(d.Name.Trim(), ct);
        if (existingProjet)
        {
            throw new InvalidOperationException($"Un projet avec le nom '{d.Name}' existe déjà.");
        }

        var entity = new Projet
        {
            Name = d.Name.Trim(),
            IsDisabled = false
        };

        await _repo.AddAsync(entity, ct);
        return entity.Id;
    }
}