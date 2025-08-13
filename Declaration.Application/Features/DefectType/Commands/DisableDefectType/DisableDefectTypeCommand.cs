using MediatR;

namespace Declaration.Application.Features.DefectTypes.Commands.DisableDefectType;

public record DisableDefectTypeCommand(int Id) : IRequest<bool>;
