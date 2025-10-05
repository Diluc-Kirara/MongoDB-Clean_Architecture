using MongoDB.Driver;
using MongoComputer.Application.Interfaces;
using MongoComputer.Domain.Entities;

namespace MongoComputer.Infrastructure.Persistence.Repositories;

public class ComputerRepository : IComputerRepository
{
    private readonly IMongoCollection<Computer> _collection;


    public ComputerRepository(MongoDbContext context)
    {
        _collection = context.GetCollection<Computer>("computer");
    }


    public async Task CreateAsync(Computer entity) => await _collection.InsertOneAsync(entity);


    public async Task DeleteAsync(long id) => await _collection.DeleteOneAsync(x => x.ComputerId == id);


    public async Task<IReadOnlyList<Computer>> GetAllAsync()
    {
        var all = await _collection.Find(Builders<Computer>.Filter.Empty).ToListAsync();
        return all;
    }


    public async Task<Computer?> GetByIdAsync(long id)
    {
        var res = await _collection.Find(x => x.ComputerId == id).FirstOrDefaultAsync();
        return res;
    }


    public async Task UpdateAsync(long id, Computer entity)
    {
        await _collection.ReplaceOneAsync(x => x.ComputerId == id, entity);
    }
}