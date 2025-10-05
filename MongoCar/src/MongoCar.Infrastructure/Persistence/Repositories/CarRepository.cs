using MongoDB.Driver;
using MongoCar.Application.Interfaces;
using MongoCar.Domain.Entities;

namespace MongoCar.Infrastructure.Persistence.Repositories;

public class CarRepository : ICarRepository
{
    private readonly IMongoCollection<Car> _collection;


    public CarRepository(MongoDbContext context)
    {
        _collection = context.GetCollection<Car>("car");
    }


    public async Task CreateAsync(Car entity) => await _collection.InsertOneAsync(entity);


    public async Task DeleteAsync(long id) => await _collection.DeleteOneAsync(x => x.CarId == id);


    public async Task<IReadOnlyList<Car>> GetAllAsync()
    {
        var all = await _collection.Find(Builders<Car>.Filter.Empty).ToListAsync();
        return all;
    }


    public async Task<Car?> GetByIdAsync(long id)
    {
        var res = await _collection.Find(x => x.CarId == id).FirstOrDefaultAsync();
        return res;
    }


    public async Task UpdateAsync(long id, Car entity)
    {
        await _collection.ReplaceOneAsync(x => x.CarId == id, entity);
    }
}