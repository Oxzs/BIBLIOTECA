using LabExamen.Application.DTOs;

namespace LabExamen.Application.Ports.Output;

public interface IUsuarioRepository
{
    Task<IEnumerable<UsuarioDto>> GetAllAsync();
    Task<UsuarioDto?> GetByIdAsync(int id);
    Task<int> AddAsync(UsuarioDto dto);
    Task UpdateAsync(UsuarioDto dto);
    Task DeleteAsync(int id);
}
