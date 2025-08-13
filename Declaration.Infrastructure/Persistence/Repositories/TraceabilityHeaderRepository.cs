// src/Infrastructure/Declaration.Infrastructure/Repositories/TraceabilityHeaderRepository.cs
using Declaration.Domain.Entities;
using Declaration.Domain.Interfaces;
using Declaration.Infrastructure.Persistence;
using Declaration.Infrastructure.Persistence.Repositories;

namespace Declaration.Infrastructure.Repositories;

public class TraceabilityHeaderRepository
    : BaseRepository<TraceabilityHeader>, ITraceabilityHeaderRepository
{
    public TraceabilityHeaderRepository(ApplicationDbContext db) : base(db)
    {
    }
}
