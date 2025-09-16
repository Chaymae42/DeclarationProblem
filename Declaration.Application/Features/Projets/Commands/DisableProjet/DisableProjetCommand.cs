using MediatR;

namespace Declaration.Application.Features.Projets.Commands.DisableProjet;

public record DisableProjetCommand(int Id) : IRequest<bool>;