using MongoComputer.Application.Dtos;
using MongoComputer.Application.Interfaces;
using MongoComputer.Domain.Entities;

namespace MongoComputer.Application.Services;

public class ComputerService : IComputerService
{
    private readonly IComputerRepository _repository;


    public ComputerService(IComputerRepository repository)
    {
        _repository = repository;
    }


    public async Task<long> CreateAsync(Computer computer)
    {
        if (computer.ComputerId == 0)
            computer.ComputerId = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        await _repository.CreateAsync(computer);
        return computer.ComputerId;
    }


    public async Task DeleteAsync(long id)
    {
        await _repository.DeleteAsync(id);
    }


    public async Task<IReadOnlyList<ComputerDto>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return items.Select(x => new ComputerDto
        {
            Id = x.ComputerId,
            ComputerBrand = x.ComputerBrand,
            ComputerModel = x.ComputerModel,
            ComputerProcessor = x.ComputerProcessor,
            ComputerRam = x.ComputerRam
        }).ToList();
    }


    public async Task<ComputerDto?> GetByIdAsync(long id)
    {
        var x = await _repository.GetByIdAsync(id);
        if (x == null) return null;
        return new ComputerDto
        {
            Id = x.ComputerId,
            ComputerBrand = x.ComputerBrand,
            ComputerModel = x.ComputerModel,
            ComputerProcessor = x.ComputerProcessor,
            ComputerRam = x.ComputerRam
        };
    }


    public async Task UpdateAsync(long id, ComputerDto dto)
    {
        var entity = new Computer
        {
            ComputerId = id,
            ComputerBrand = dto.ComputerBrand,
            ComputerModel = dto.ComputerModel,
            ComputerProcessor = dto.ComputerProcessor,
            ComputerRam = dto.ComputerRam
        };


        await _repository.UpdateAsync(id, entity);
    }
}
