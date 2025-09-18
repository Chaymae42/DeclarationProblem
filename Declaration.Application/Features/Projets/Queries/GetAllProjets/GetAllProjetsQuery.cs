using Declaration.Application.Features.Projets.DTOs;
using MediatR;

namespace Declaration.Application.Features.Projets.Queries.GetAllProjets;

public record GetAllProjetsQuery(bool IncludeDisabled = false) : IRequest<List<ProjetDto>>;