using LabExamen.Application.DTOs;

namespace LabExamen.Application.Ports.Output;

public interface ILibroRepository
{
    Task<IEnumerable<LibroDto>> GetAllAsync();
    Task<LibroDto?> GetByIdAsync(int id);
    Task<int> AddAsync(LibroDto dto);
    Task UpdateAsync(LibroDto dto);
    Task DeleteAsync(int id);
}
