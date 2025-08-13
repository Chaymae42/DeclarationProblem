// src/Core/Declaration.Application/Features/Traceability/Commands/UpdateHeader/UpdateTraceabilityHeaderCommand.cs
using Declaration.Application.Features.Traceability.DTOs;
using MediatR;

namespace Declaration.Application.Features.Traceability.Commands.UpdateHeader;

public record UpdateTraceabilityHeaderCommand(UpdateTraceabilityHeaderDto Dto) : IRequest<bool>;
