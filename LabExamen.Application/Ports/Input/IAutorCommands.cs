using LabExamen.Application.DTOs;

namespace LabExamen.Application.Ports.Input;

public interface IAutorCommands
{
    Task<IEnumerable<AutorDto>> GetAllAsync();
    Task<AutorDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(AutorDto dto);
    Task UpdateAsync(AutorDto dto);
    Task DeleteAsync(int id);
}
