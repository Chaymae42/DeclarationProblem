// src/Core/Declaration.Application/Features/Traceability/Commands/CreateHeader/CreateTraceabilityHeaderCommand.cs
using Declaration.Application.Features.Traceability.DTOs;
using MediatR;

namespace Declaration.Application.Features.Traceability.Commands.CreateHeader;

public record CreateTraceabilityHeaderCommand(CreateTraceabilityHeaderDto Dto)
    : IRequest<TraceabilityHeaderDto>;
