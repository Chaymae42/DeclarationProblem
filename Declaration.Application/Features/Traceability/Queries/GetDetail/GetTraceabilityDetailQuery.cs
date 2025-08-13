// Queries/GetDetail/GetTraceabilityDetailQuery.cs
using Declaration.Application.Features.Traceability.DTOs;
using MediatR;

namespace Declaration.Application.Features.Traceability.Queries.GetDetail;

public record GetTraceabilityDetailQuery(int Id) : IRequest<TraceabilityDetailDto?>;
