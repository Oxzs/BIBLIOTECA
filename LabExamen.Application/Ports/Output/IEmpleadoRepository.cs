using LabExamen.Application.DTOs;

namespace LabExamen.Application.Ports.Output;

public interface IEmpleadoRepository
{
    Task<IEnumerable<EmpleadoDto>> GetAllAsync();
    Task<EmpleadoDto?> GetByIdAsync(int id);
    Task<int> AddAsync(EmpleadoDto dto);
    Task UpdateAsync(EmpleadoDto dto);
    Task DeleteAsync(int id);
    Task<EmpleadoDto?> GetByUsuarioSistemaAsync(string usuarioSistema);
    Task<EmpleadoAuthDto?> GetAuthByUsuarioSistemaAsync(string usuarioSistema);
}
