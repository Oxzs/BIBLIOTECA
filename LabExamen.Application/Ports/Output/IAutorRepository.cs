using LabExamen.Application.DTOs;

namespace LabExamen.Application.Ports.Output;

public interface IAutorRepository
{
    Task<IEnumerable<AutorDto>> GetAllAsync();
    Task<AutorDto?> GetByIdAsync(int id);
    Task<int> AddAsync(AutorDto dto);
    Task UpdateAsync(AutorDto dto);
    Task DeleteAsync(int id);
}
