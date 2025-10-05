using MongoComputer.Domain.Entities;

namespace MongoComputer.Application.Interfaces;

public interface IComputerRepository
{
    Task<Computer?> GetByIdAsync(long id);
    Task<IReadOnlyList<Computer>> GetAllAsync();
    Task CreateAsync(Computer entity);
    Task UpdateAsync(long id, Computer entity);
    Task DeleteAsync(long id);
}
