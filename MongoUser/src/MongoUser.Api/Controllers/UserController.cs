using Microsoft.AspNetCore.Mvc;
using MongoUser.Application.Services;
using MongoUser.Application.Dtos;
using MongoUser.Domain.Entities;


namespace MongoUser.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _service;


    public UserController(IUserService service)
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
    public async Task<long> Post(User user)
    {
        var userId = await _service.CreateAsync(user);
        return userId;
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, [FromBody] UserDto dto)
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