using MongoUser.Domain.Entities;

namespace MongoUser.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(long id);
    Task<IReadOnlyList<User>> GetAllAsync();
    Task CreateAsync(User entity);
    Task UpdateAsync(long id, User entity);
    Task DeleteAsync(long id);
}
