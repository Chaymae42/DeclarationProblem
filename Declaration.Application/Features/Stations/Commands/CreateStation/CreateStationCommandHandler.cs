using Declaration.Application.Common.Interfaces;
using Declaration.Domain.Entities;
using MediatR;

namespace Declaration.Application.Features.Stations.Commands.CreateStation;

public class CreateStationCommandHandler : IRequestHandler<CreateStationCommand, int>
{
    private readonly IStationRepository _stationRepository;

    public CreateStationCommandHandler(IStationRepository stationRepository)
    {
        _stationRepository = stationRepository;
    }

    public async Task<int> Handle(CreateStationCommand request, CancellationToken cancellationToken)
    {
        var station = new Station
        {
            Name = request.Dto.Name,
            IsDisabled = false
        };

        var createdStation = await _stationRepository.CreateAsync(station);
        return createdStation.Id;
    }
}
