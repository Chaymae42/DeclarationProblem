using Declaration.Domain.Entities;

namespace Declaration.Domain.Interfaces;

public interface IPersonRepository : IAsyncRepository<Person>
{
}
