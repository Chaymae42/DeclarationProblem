// src/Infrastructure/Declaration.Infrastructure/Repositories/TraceabilityDetailRepository.cs
using Declaration.Domain.Entities;
using Declaration.Domain.Interfaces;
using Declaration.Infrastructure.Persistence;
using Declaration.Infrastructure.Persistence.Repositories;

namespace Declaration.Infrastructure.Repositories;

public class TraceabilityDetailRepository
    : BaseRepository<TraceabilityDetail>, ITraceabilityDetailRepository
{
    public TraceabilityDetailRepository(ApplicationDbContext db) : base(db)
    {
    }
}
