using Declaration.Application.Features.DefectTypes.DTOs;
using MediatR;

namespace Declaration.Application.Features.DefectTypes.Queries.GetDefectType;

public record GetDefectTypeQuery(int Id) : IRequest<DefectTypeDto?>;
