using Declaration.Application.Common.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Stations.Commands.DisableStation;

public class DisableStationCommandHandler : IRequestHandler<DisableStationCommand, bool>
{
    private readonly IStationRepository _stationRepository;

    public DisableStationCommandHandler(IStationRepository stationRepository)
    {
        _stationRepository = stationRepository;
    }

    public async Task<bool> Handle(DisableStationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            await _stationRepository.DisableAsync(request.Id);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
