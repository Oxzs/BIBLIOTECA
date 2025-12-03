using LabExamen.Application.DTOs;

namespace LabExamen.Application.Ports.Output;

public interface IPrestamoRepository
{
    Task<IEnumerable<PrestamoDto>> GetAllAsync();
    Task<PrestamoDto?> GetByIdAsync(int id);
    Task<int> AddAsync(PrestamoDto dto);
    Task UpdateAsync(PrestamoDto dto);
    Task DeleteAsync(int id);
}
