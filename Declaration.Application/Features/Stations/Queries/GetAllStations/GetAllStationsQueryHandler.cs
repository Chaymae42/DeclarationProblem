using Declaration.Application.Features.Stations.DTOs;
using Declaration.Application.Common.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Stations.Queries.GetAllStations;

public class GetAllStationsQueryHandler : IRequestHandler<GetAllStationsQuery, IReadOnlyList<StationDto>>
{
    private readonly IStationRepository _stationRepository;

    public GetAllStationsQueryHandler(IStationRepository stationRepository)
    {
        _stationRepository = stationRepository;
    }

    public async Task<IReadOnlyList<StationDto>> Handle(GetAllStationsQuery request, CancellationToken cancellationToken)
    {
        var stations = await _stationRepository.GetAllAsync(request.IncludeDisabled);
        
        return stations.Select(s => new StationDto
        {
            Id = s.Id,
            Name = s.Name,
            IsDisabled = s.IsDisabled
        }).ToList();
    }
}
