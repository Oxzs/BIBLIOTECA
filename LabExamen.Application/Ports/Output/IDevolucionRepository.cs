using LabExamen.Application.DTOs;

namespace LabExamen.Application.Ports.Output;

public interface IDevolucionRepository
{
    Task<IEnumerable<DevolucionDto>> GetAllAsync();
    Task<DevolucionDto?> GetByIdAsync(int id);
    Task<int> AddAsync(DevolucionDto dto);
    Task UpdateAsync(DevolucionDto dto);
    Task DeleteAsync(int id);
}
