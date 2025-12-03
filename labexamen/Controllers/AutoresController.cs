using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LabExamen.Application.Ports.Input;
using LabExamen.Application.DTOs;

namespace labexamen.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AutoresController : ControllerBase
{
    private readonly IAutorCommands _useCase;

    public AutoresController(IAutorCommands useCase)
    {
        _useCase = useCase;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _useCase.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _useCase.GetByIdAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AutorDto dto)
    {
        var id = await _useCase.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] AutorDto dto)
    {
        if (id != dto.Id) return BadRequest();
        await _useCase.UpdateAsync(dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _useCase.DeleteAsync(id);
        return NoContent();
    }
}
