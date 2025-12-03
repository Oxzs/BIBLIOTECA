using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LabExamen.Application.Ports.Input;
using LabExamen.Application.DTOs;

namespace labexamen.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioCommands _useCase;

    public UsuariosController(IUsuarioCommands useCase)
    {
        _useCase = useCase;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _useCase.GetAllAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _useCase.GetByIdAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UsuarioDto dto)
    {
        var id = await _useCase.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UsuarioDto dto)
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
