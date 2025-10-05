using MongoCar.Domain.Entities;

namespace MongoCar.Application.Interfaces;

public interface ICarRepository
{
    Task<Car?> GetByIdAsync(long id);
    Task<IReadOnlyList<Car>> GetAllAsync();
    Task CreateAsync(Car entity);
    Task UpdateAsync(long id, Car entity);
    Task DeleteAsync(long id);
}
