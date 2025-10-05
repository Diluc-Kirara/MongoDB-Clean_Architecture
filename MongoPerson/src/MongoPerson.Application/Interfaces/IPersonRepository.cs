using MongoPerson.Domain.Entities;

namespace MongoPerson.Application.Interfaces;

public interface IPersonRepository
{
    Task<Person?> GetByIdAsync(long id);
    Task<IReadOnlyList<Person>> GetAllAsync();
    Task CreateAsync(Person entity);
    Task UpdateAsync(long id, Person entity);
    Task DeleteAsync(long id);
}
