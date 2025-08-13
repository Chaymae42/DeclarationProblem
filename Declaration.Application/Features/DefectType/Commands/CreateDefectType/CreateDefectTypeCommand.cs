using Declaration.Application.Features.DefectTypes.DTOs;
using MediatR;

namespace Declaration.Application.Features.DefectTypes.Commands.CreateDefectType;

public record CreateDefectTypeCommand(CreateDefectTypeDto Dto) : IRequest<int>;
