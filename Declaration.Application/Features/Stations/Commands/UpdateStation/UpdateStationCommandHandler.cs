using Declaration.Application.Common.Interfaces;
using Declaration.Domain.Entities;
using MediatR;

namespace Declaration.Application.Features.Stations.Commands.UpdateStation;

public class UpdateStationCommandHandler : IRequestHandler<UpdateStationCommand, bool>
{
    private readonly IStationRepository _stationRepository;

    public UpdateStationCommandHandler(IStationRepository stationRepository)
    {
        _stationRepository = stationRepository;
    }

    public async Task<bool> Handle(UpdateStationCommand request, CancellationToken cancellationToken)
    {
        var station = await _stationRepository.GetByIdAsync(request.Dto.Id);

        if (station == null)
        {
            return false;
        }

        station.Name = request.Dto.Name;
        station.IsDisabled = request.Dto.IsDisabled;

        await _stationRepository.UpdateAsync(station);
        return true;
    }
}
