// src/Core/Declaration.Application/Features/Traceability/Commands/CreateHeader/CreateTraceabilityHeaderCommandHandler.cs
using Declaration.Application.Features.Traceability.Common;
using Declaration.Application.Features.Traceability.DTOs;
using MediatR;

namespace Declaration.Application.Features.Traceability.Commands.CreateHeader;

public class CreateTraceabilityHeaderCommandHandler
    : IRequestHandler<CreateTraceabilityHeaderCommand, TraceabilityHeaderDto>
{
    private readonly ITraceabilityService _service;
    public CreateTraceabilityHeaderCommandHandler(ITraceabilityService service) => _service = service;

    public Task<TraceabilityHeaderDto> Handle(CreateTraceabilityHeaderCommand request, CancellationToken ct)
        => _service.CreateHeaderAsync(request.Dto, ct);
}
