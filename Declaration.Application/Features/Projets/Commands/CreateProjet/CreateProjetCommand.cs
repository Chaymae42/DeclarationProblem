using Declaration.Application.Features.Projets.DTOs;
using MediatR;

namespace Declaration.Application.Features.Projets.Commands.CreateProjet;

public record CreateProjetCommand(CreateProjetDto Dto) : IRequest<int>;