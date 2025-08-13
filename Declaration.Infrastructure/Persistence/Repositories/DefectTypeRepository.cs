// src/Infrastructure/Declaration.Infrastructure/Repositories/DefectTypeRepository.cs
using Declaration.Domain.Entities;
using Declaration.Domain.Interfaces;
using Declaration.Infrastructure.Persistence;
using Declaration.Infrastructure.Persistence.Repositories;

namespace Declaration.Infrastructure.Repositories;

public class DefectTypeRepository : BaseRepository<DefectType>, IDefectTypeRepository
{
    public DefectTypeRepository(ApplicationDbContext context) : base(context)
    {
    }
}
