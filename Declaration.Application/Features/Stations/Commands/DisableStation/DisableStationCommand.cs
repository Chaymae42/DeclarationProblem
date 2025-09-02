using MediatR;

namespace Declaration.Application.Features.Stations.Commands.DisableStation;

public record DisableStationCommand(int Id) : IRequest<bool>;
