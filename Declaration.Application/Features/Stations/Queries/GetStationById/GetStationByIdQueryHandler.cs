using Declaration.Application.Features.Stations.DTOs;
using Declaration.Application.Common.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Stations.Queries.GetStationById;

public class GetStationByIdQueryHandler : IRequestHandler<GetStationByIdQuery, StationDto?>
{
    private readonly IStationRepository _stationRepository;

    public GetStationByIdQueryHandler(IStationRepository stationRepository)
    {
        _stationRepository = stationRepository;
    }

    public async Task<StationDto?> Handle(GetStationByIdQuery request, CancellationToken cancellationToken)
    {
        var station = await _stationRepository.GetByIdAsync(request.Id);
        
        if (station == null)
            return null;
            
        return new StationDto
        {
            Id = station.Id,
            Name = station.Name,
            IsDisabled = station.IsDisabled
        };
    }
}
