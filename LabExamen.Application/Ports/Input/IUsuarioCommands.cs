using LabExamen.Application.DTOs;

namespace LabExamen.Application.Ports.Input;

public interface IUsuarioCommands
{
    Task<IEnumerable<UsuarioDto>> GetAllAsync();
    Task<UsuarioDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(UsuarioDto dto);
    Task UpdateAsync(UsuarioDto dto);
    Task DeleteAsync(int id);
}
