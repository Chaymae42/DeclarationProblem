using Declaration.Application.Features.Stations.DTOs;
using MediatR;

namespace Declaration.Application.Features.Stations.Commands.UpdateStation;

public record UpdateStationCommand(UpdateStationDto Dto) : IRequest<bool>;
