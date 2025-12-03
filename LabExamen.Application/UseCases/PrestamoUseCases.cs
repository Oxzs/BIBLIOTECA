using LabExamen.Application.DTOs;
using LabExamen.Application.Ports.Input;
using LabExamen.Application.Ports.Output;

namespace LabExamen.Application.UseCases;

public class PrestamoUseCases : IPrestamoCommands
{
    private readonly IPrestamoRepository _prestamoRepository;

    public PrestamoUseCases(IPrestamoRepository prestamoRepository)
    {
        _prestamoRepository = prestamoRepository;
    }

    public Task<IEnumerable<PrestamoDto>> GetAllAsync()
    {
        return _prestamoRepository.GetAllAsync();
    }

    public Task<PrestamoDto?> GetByIdAsync(int id)
    {
        return _prestamoRepository.GetByIdAsync(id);
    }

    public Task<int> CreateAsync(PrestamoDto dto)
    {
        return _prestamoRepository.AddAsync(dto);
    }

    public Task UpdateAsync(PrestamoDto dto)
    {
        return _prestamoRepository.UpdateAsync(dto);
    }

    public Task DeleteAsync(int id)
    {
        return _prestamoRepository.DeleteAsync(id);
    }
}
