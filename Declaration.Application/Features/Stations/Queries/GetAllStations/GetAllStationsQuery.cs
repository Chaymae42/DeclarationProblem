using Declaration.Application.Features.Stations.DTOs;
using MediatR;

namespace Declaration.Application.Features.Stations.Queries.GetAllStations;

public record GetAllStationsQuery(bool IncludeDisabled = false) : IRequest<IReadOnlyList<StationDto>>;
