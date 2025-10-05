using MongoPerson.Application.Dtos;
using MongoPerson.Domain.Entities;

namespace MongoPerson.Application.Services;

public interface IPersonService
{
    Task<PersonDto?> GetByIdAsync(long id);
    Task<IReadOnlyList<PersonDto>> GetAllAsync();
    Task<long> CreateAsync(Person person);
    Task UpdateAsync(long id, PersonDto dto);
    Task DeleteAsync(long id);
}
