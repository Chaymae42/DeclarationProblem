using Declaration.Application.Common.Interfaces;
using Declaration.Domain.Entities;
using Declaration.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Declaration.Infrastructure.Persistence.Repositories;

public class StationRepository : IStationRepository
{
    private readonly ApplicationDbContext _context;

    public StationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Station> GetByIdAsync(int id)
    {
        var entity = await _context.Stations
            .FirstOrDefaultAsync(s => s.Id == id && !s.IsDisabled);
        
        return entity;
    }

    public async Task<IEnumerable<Station>> GetAllAsync(bool includeDisabled = false)
    {
        var query = _context.Stations.AsQueryable();
        
        if (!includeDisabled)
        {
            query = query.Where(s => !s.IsDisabled);
        }
        
        var entities = await query.ToListAsync();
        return entities;
    }

    public async Task<Station> CreateAsync(Station station)
    {
        _context.Stations.Add(station);
        await _context.SaveChangesAsync();
        return station;
    }

    public async Task<Station> UpdateAsync(Station station)
    {
        var entity = await _context.Stations.FindAsync(station.Id);
        if (entity == null)
            throw new ArgumentException($"Station with ID {station.Id} not found");

        entity.Name = station.Name;
        entity.IsDisabled = station.IsDisabled;
        
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task DisableAsync(int id)
    {
        var entity = await _context.Stations.FindAsync(id);
        if (entity == null)
            throw new ArgumentException($"Station with ID {id} not found");

        entity.IsDisabled = true;
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Stations.AnyAsync(s => s.Id == id);
    }


}
