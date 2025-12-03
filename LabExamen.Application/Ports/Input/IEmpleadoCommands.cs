using LabExamen.Application.DTOs;

namespace LabExamen.Application.Ports.Input;

public interface IEmpleadoCommands
{
    Task<IEnumerable<EmpleadoDto>> GetAllAsync();
    Task<EmpleadoDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(EmpleadoDto dto);
    Task UpdateAsync(EmpleadoDto dto);
    Task DeleteAsync(int id);
}
