using MongoPerson.Application.Dtos;
using MongoPerson.Application.Interfaces;
using MongoPerson.Domain.Entities;

namespace MongoPerson.Application.Services;

public class PersonService : IPersonService
{
    private readonly IPersonRepository _repository;


    public PersonService(IPersonRepository repository)
    {
        _repository = repository;
    }


    public async Task<long> CreateAsync(Person person)
    {
        if (person.PersonId == 0)
            person.PersonId = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        await _repository.CreateAsync(person);
        return person.PersonId;
    }


    public async Task DeleteAsync(long id)
    {
        await _repository.DeleteAsync(id);
    }


    public async Task<IReadOnlyList<PersonDto>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return items.Select(x => new PersonDto
        {
            Id = x.PersonId,
            FirstName = x.FirstName,
            LastName = x.LastName,
            Age = x.Age,
            Email = x.Email
        }).ToList();
    }


    public async Task<PersonDto?> GetByIdAsync(long id)
    {
        var x = await _repository.GetByIdAsync(id);
        if (x == null) return null;
        return new PersonDto
        {
            Id = x.PersonId,
            FirstName = x.FirstName,
            LastName = x.LastName,
            Age = x.Age,
            Email = x.Email
        };
    }


    public async Task UpdateAsync(long id, PersonDto dto)
    {
        var entity = new Person
        {
            PersonId = id,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Age = dto.Age,
            Email = dto.Email
        };


        await _repository.UpdateAsync(id, entity);
    }
}
