using LabExamen.Application.DTOs;

namespace LabExamen.Application.Ports.Output;

public interface ICategoriaRepository
{
    Task<IEnumerable<CategoriaDto>> GetAllAsync();
    Task<CategoriaDto?> GetByIdAsync(int id);
    Task<int> AddAsync(CategoriaDto dto);
    Task UpdateAsync(CategoriaDto dto);
    Task DeleteAsync(int id);
}
