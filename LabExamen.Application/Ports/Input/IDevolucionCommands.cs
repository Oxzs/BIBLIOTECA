using LabExamen.Application.DTOs;

namespace LabExamen.Application.Ports.Input;

public interface IDevolucionCommands
{
    Task<IEnumerable<DevolucionDto>> GetAllAsync();
    Task<DevolucionDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(DevolucionDto dto);
    Task UpdateAsync(DevolucionDto dto);
    Task DeleteAsync(int id);
}
