using Declaration.Domain.Entities;

namespace Declaration.Application.Common.Interfaces;

public interface IStationRepository
{
    Task<Station> GetByIdAsync(int id);
    Task<IEnumerable<Station>> GetAllAsync(bool includeDisabled = false);
    Task<Station> CreateAsync(Station station);
    Task<Station> UpdateAsync(Station station);
    Task DisableAsync(int id);
    Task<bool> ExistsAsync(int id);
}
