// src/Core/Declaration.Application/Features/Traceability/Commands/AddDetail/AddTraceabilityDetailCommand.cs
using Declaration.Application.Features.Traceability.DTOs;
using MediatR;
using System;

namespace Declaration.Application.Features.Traceability.Commands.AddDetail;

public sealed record AddTraceabilityDetailCommand(CreateTraceabilityDetailDto Dto) : IRequest<int>;

