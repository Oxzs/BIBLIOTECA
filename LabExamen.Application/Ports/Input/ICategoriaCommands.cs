using LabExamen.Application.DTOs;

namespace LabExamen.Application.Ports.Input;

public interface ICategoriaCommands
{
    Task<IEnumerable<CategoriaDto>> GetAllAsync();
    Task<CategoriaDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CategoriaDto dto);
    Task UpdateAsync(CategoriaDto dto);
    Task DeleteAsync(int id);
}
