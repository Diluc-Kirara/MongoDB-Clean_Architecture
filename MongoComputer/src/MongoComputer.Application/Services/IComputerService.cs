using MongoComputer.Application.Dtos;
using MongoComputer.Domain.Entities;

namespace MongoComputer.Application.Services;

public interface IComputerService
{
    Task<ComputerDto?> GetByIdAsync(long id);
    Task<IReadOnlyList<ComputerDto>> GetAllAsync();
    Task<long> CreateAsync(Computer computer);
    Task UpdateAsync(long id, ComputerDto dto);
    Task DeleteAsync(long id);
}
