// src/Core/Declaration.Application/Features/Traceability/Queries/GetHeader/GetTraceabilityHeaderQuery.cs
using Declaration.Application.Features.Traceability.DTOs;
using MediatR;

namespace Declaration.Application.Features.Traceability.Queries.GetHeader;

public record GetTraceabilityHeaderQuery(int Id) : IRequest<TraceabilityHeaderDto?>;
