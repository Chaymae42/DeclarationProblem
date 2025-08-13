// src/Core/Declaration.Application/Features/Traceability/Queries/GetAllHeaders/GetAllTraceabilityHeadersQuery.cs
using Declaration.Application.Features.Traceability.DTOs;
using MediatR;

namespace Declaration.Application.Features.Traceability.Queries.GetAllHeaders;

public record GetAllTraceabilityHeadersQuery() : IRequest<List<TraceabilityHeaderDto>>;
