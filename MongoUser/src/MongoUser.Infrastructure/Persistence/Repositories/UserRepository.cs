using MongoDB.Driver;
using MongoUser.Application.Interfaces;
using MongoUser.Domain.Entities;

namespace MongoUser.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IMongoCollection<User> _collection;


    public UserRepository(MongoDbContext context)
    {
        _collection = context.GetCollection<User>("user");
    }


    public async Task CreateAsync(User entity) => await _collection.InsertOneAsync(entity);


    public async Task DeleteAsync(long id) => await _collection.DeleteOneAsync(x => x.UserId == id);


    public async Task<IReadOnlyList<User>> GetAllAsync()
    {
        var all = await _collection.Find(Builders<User>.Filter.Empty).ToListAsync();
        return all;
    }


    public async Task<User?> GetByIdAsync(long id)
    {
        var res = await _collection.Find(x => x.UserId == id).FirstOrDefaultAsync();
        return res;
    }


    public async Task UpdateAsync(long id, User entity)
    {
        await _collection.ReplaceOneAsync(x => x.UserId == id, entity);
    }
}