// src/Core/Declaration.Application/Features/Traceability/Commands/UpdateDetail/UpdateTraceabilityDetailCommand.cs
using Declaration.Application.Features.Traceability.DTOs;
using MediatR;

namespace Declaration.Application.Features.Traceability.Commands.UpdateDetail;

public record UpdateTraceabilityDetailCommand(UpdateTraceabilityDetailDto Dto) : IRequest<bool>;
