using MongoCar.Application.Dtos;
using MongoCar.Domain.Entities;

namespace MongoCar.Application.Services;

public interface ICarService
{
    Task<CarDto?> GetByIdAsync(long id);
    Task<IReadOnlyList<CarDto>> GetAllAsync();
    Task<long> CreateAsync(Car car);
    Task UpdateAsync(long id, CarDto dto);
    Task DeleteAsync(long id);
}
