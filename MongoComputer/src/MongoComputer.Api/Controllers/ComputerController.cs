using Microsoft.AspNetCore.Mvc;
using MongoComputer.Application.Services;
using MongoComputer.Application.Dtos;
using MongoComputer.Domain.Entities;


namespace MongoComputer.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ComputerController : ControllerBase
{
    private readonly IComputerService _service;


    public ComputerController(IComputerService service)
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
    public async Task<long> Post(Computer computer)
    {
        var computerId = await _service.CreateAsync(computer);
        return computerId;
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, [FromBody] ComputerDto dto)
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