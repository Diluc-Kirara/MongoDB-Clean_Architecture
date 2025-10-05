using MongoCar.Application.Dtos;
using MongoCar.Application.Interfaces;
using MongoCar.Domain.Entities;

namespace MongoCar.Application.Services;

public class CarService : ICarService
{
    private readonly ICarRepository _repository;


    public CarService(ICarRepository repository)
    {
        _repository = repository;
    }


    public async Task<long> CreateAsync(Car car)
    {
        if (car.CarId == 0)
            car.CarId = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        await _repository.CreateAsync(car);
        return car.CarId;
    }


    public async Task DeleteAsync(long id)
    {
        await _repository.DeleteAsync(id);
    }


    public async Task<IReadOnlyList<CarDto>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return items.Select(x => new CarDto
        {
            Id = x.CarId,
            Model = x.Model,
            CarName = x.CarName,
            CarClass = x.CarClass
        }).ToList();
    }


    public async Task<CarDto?> GetByIdAsync(long id)
    {
        var x = await _repository.GetByIdAsync(id);
        if (x == null) return null;
        return new CarDto
        {
            Id = x.CarId,
            Model = x.Model,
            CarName = x.CarName,
            CarClass = x.CarClass
        };
    }


    public async Task UpdateAsync(long id, CarDto dto)
    {
        var entity = new Car
        {
            CarId = id,
            Model = dto.Model,
            CarName = dto.CarName,
            CarClass = dto.CarClass
        };


        await _repository.UpdateAsync(id, entity);
    }
}
