using LabExamen.Application.DTOs;
using LabExamen.Application.Ports.Input;
using LabExamen.Application.Ports.Output;

namespace LabExamen.Application.UseCases;

public class DevolucionUseCases : IDevolucionCommands
{
    private readonly IDevolucionRepository _devolucionRepository;

    public DevolucionUseCases(IDevolucionRepository devolucionRepository)
    {
        _devolucionRepository = devolucionRepository;
    }

    public Task<IEnumerable<DevolucionDto>> GetAllAsync()
    {
        return _devolucionRepository.GetAllAsync();
    }

    public Task<DevolucionDto?> GetByIdAsync(int id)
    {
        return _devolucionRepository.GetByIdAsync(id);
    }

    public Task<int> CreateAsync(DevolucionDto dto)
    {
        return _devolucionRepository.AddAsync(dto);
    }

    public Task UpdateAsync(DevolucionDto dto)
    {
        return _devolucionRepository.UpdateAsync(dto);
    }

    public Task DeleteAsync(int id)
    {
        return _devolucionRepository.DeleteAsync(id);
    }
}
