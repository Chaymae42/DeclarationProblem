using Declaration.Application.Features.Stations.DTOs;
using MediatR;

namespace Declaration.Application.Features.Stations.Commands.CreateStation;

public record CreateStationCommand(CreateStationDto Dto) : IRequest<int>;
