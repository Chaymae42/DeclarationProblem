using Declaration.Application.Features.DefectTypes.DTOs;
using MediatR;

namespace Declaration.Application.Features.DefectTypes.Commands.UpdateDefectType;

public record UpdateDefectTypeCommand(DefectTypeDto Dto) : IRequest<bool>;
