// src/Infrastructure/Declaration.Infrastructure/Repositories/LineRepository.cs
using Declaration.Domain.Entities;
using Declaration.Domain.Interfaces;
using Declaration.Infrastructure.Persistence;
using Declaration.Infrastructure.Persistence.Repositories;

namespace Declaration.Infrastructure.Repositories;

public class LineRepository : BaseRepository<Line>, ILineRepository
{
    public LineRepository(ApplicationDbContext context) : base(context)
    {
    }
}
