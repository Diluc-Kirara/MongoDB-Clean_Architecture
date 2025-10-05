using Microsoft.AspNetCore.Mvc;
using MongoPerson.Application.Services;
using MongoPerson.Application.Dtos;
using MongoPerson.Domain.Entities;


namespace MongoPerson.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PersonController : ControllerBase
{
    private readonly IPersonService _service;


    public PersonController(IPersonService service)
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
    public async Task<long> Post(Person person)
    {
        var personId = await _service.CreateAsync(person);
        return personId;
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, [FromBody] PersonDto dto)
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