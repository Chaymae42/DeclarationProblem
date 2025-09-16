using Declaration.Application.Features.Projets.DTOs;
using MediatR;

namespace Declaration.Application.Features.Projets.Commands.UpdateProjet;

public record UpdateProjetCommand(ProjetDto Dto) : IRequest<bool>;