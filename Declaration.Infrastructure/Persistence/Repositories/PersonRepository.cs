using Declaration.Domain.Entities;
using Declaration.Domain.Interfaces;
using Declaration.Infrastructure.Persistence;
using Declaration.Infrastructure.Persistence.Repositories;

namespace Declaration.Infrastructure.Repositories;

public class PersonRepository : BaseRepository<Person>, IPersonRepository
{
    public PersonRepository(ApplicationDbContext context) : base(context)
    {
    }
}
