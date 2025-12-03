using LabExamen.Application.DTOs;

namespace LabExamen.Application.Ports.Input;

public interface ILibroCommands
{
    Task<IEnumerable<LibroDto>> GetAllAsync();
    Task<LibroDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(LibroDto dto);
    Task UpdateAsync(LibroDto dto);
    Task DeleteAsync(int id);
}
