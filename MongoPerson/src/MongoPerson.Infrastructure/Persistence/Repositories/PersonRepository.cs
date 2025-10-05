using MongoDB.Driver;
using MongoPerson.Application.Interfaces;
using MongoPerson.Domain.Entities;

namespace MongoPerson.Infrastructure.Persistence.Repositories;

public class PersonRepository : IPersonRepository
{
    private readonly IMongoCollection<Person> _collection;


    public PersonRepository(MongoDbContext context)
    {
        _collection = context.GetCollection<Person>("person");
    }


    public async Task CreateAsync(Person entity) => await _collection.InsertOneAsync(entity);


    public async Task DeleteAsync(long id) => await _collection.DeleteOneAsync(x => x.PersonId == id);


    public async Task<IReadOnlyList<Person>> GetAllAsync()
    {
        var all = await _collection.Find(Builders<Person>.Filter.Empty).ToListAsync();
        return all;
    }


    public async Task<Person?> GetByIdAsync(long id)
    {
        var res = await _collection.Find(x => x.PersonId == id).FirstOrDefaultAsync();
        return res;
    }


    public async Task UpdateAsync(long id, Person entity)
    {
        await _collection.ReplaceOneAsync(x => x.PersonId == id, entity);
    }
}