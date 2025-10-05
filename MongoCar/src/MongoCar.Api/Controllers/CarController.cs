using Microsoft.AspNetCore.Mvc;
using MongoCar.Application.Services;
using MongoCar.Application.Dtos;
using MongoCar.Domain.Entities;


namespace MongoCar.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarController : ControllerBase
{
    private readonly ICarService _service;


    public CarController(ICarService service)
    {
        _service = service;
    }


    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _service.GetAllAsync();
        return Ok(items);
    }


    [HttpGet("{id}")]
    public async Task<IActionResult> Get(long id)
    {
        var item = await _service.GetByIdAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }


    [HttpPost]
    public async Task<long> Post(Car car)
    {
        var carId = await _service.CreateAsync(car);
        return carId;
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, [FromBody] CarDto dto)
    {
        await _service.UpdateAsync(id, dto);
        return NoContent();
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}