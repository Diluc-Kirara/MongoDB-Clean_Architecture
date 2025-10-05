using MongoUser.Application.Dtos;
using MongoUser.Domain.Entities;

namespace MongoUser.Application.Services;

public interface IUserService
{
    Task<UserDto?> GetByIdAsync(long id);
    Task<IReadOnlyList<UserDto>> GetAllAsync();
    Task<long> CreateAsync(User user);
    Task UpdateAsync(long id, UserDto dto);
    Task DeleteAsync(long id);
}
