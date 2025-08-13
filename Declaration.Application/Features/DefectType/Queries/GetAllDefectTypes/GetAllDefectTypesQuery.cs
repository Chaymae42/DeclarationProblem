using Declaration.Application.Features.DefectTypes.DTOs;
using MediatR;

namespace Declaration.Application.Features.DefectTypes.Queries.GetAllDefectTypes;

public record GetAllDefectTypesQuery() : IRequest<List<DefectTypeDto>>;
