using Declaration.Application.Features.Stations.DTOs;
using MediatR;

namespace Declaration.Application.Features.Stations.Queries.GetStationById;

public record GetStationByIdQuery(int Id) : IRequest<StationDto?>;
