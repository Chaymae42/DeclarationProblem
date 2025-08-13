// Queries/GetAllDetails/GetAllTraceabilityDetailsQuery.cs
using Declaration.Application.Features.Traceability.DTOs;
using MediatR;

namespace Declaration.Application.Features.Traceability.Queries.GetAllDetails;

public record GetAllTraceabilityDetailsQuery(int HeaderId) : IRequest<List<TraceabilityDetailDto>>;
