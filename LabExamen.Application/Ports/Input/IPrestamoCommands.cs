using LabExamen.Application.DTOs;

namespace LabExamen.Application.Ports.Input;

public interface IPrestamoCommands
{
    Task<IEnumerable<PrestamoDto>> GetAllAsync();
    Task<PrestamoDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(PrestamoDto dto);
    Task UpdateAsync(PrestamoDto dto);
    Task DeleteAsync(int id);
}
