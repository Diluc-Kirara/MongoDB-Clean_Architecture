using MongoUser.Application.Dtos;
using MongoUser.Application.Interfaces;
using MongoUser.Domain.Entities;

namespace MongoUser.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;


    public UserService(IUserRepository repository)
    {
        _repository = repository;
    }


    public async Task<long> CreateAsync(User user)
    {
        if (user.UserId == 0)
            user.UserId = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        await _repository.CreateAsync(user);
        return user.UserId;
    }


    public async Task DeleteAsync(long id)
    {
        await _repository.DeleteAsync(id);
    }


    public async Task<IReadOnlyList<UserDto>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return items.Select(x => new UserDto
        {
            Id = x.UserId,
            NickName = x.NickName,
            Password = x.Password,
            Email = x.Email
        }).ToList();
    }


    public async Task<UserDto?> GetByIdAsync(long id)
    {
        var x = await _repository.GetByIdAsync(id);
        if (x == null) return null;
        return new UserDto
        {
            Id = x.UserId,
            NickName = x.NickName,
            Password = x.Password,
            Email = x.Email
        };
    }


    public async Task UpdateAsync(long id, UserDto dto)
    {
        var entity = new User
        {
            UserId = id,
            NickName = dto.NickName,
            Password = dto.Password,
            Email = dto.Email
        };


        await _repository.UpdateAsync(id, entity);
    }
}
