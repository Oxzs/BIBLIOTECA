using LabExamen.Application.DTOs;
using LabExamen.Application.Ports.Input;
using LabExamen.Application.Ports.Output;

namespace LabExamen.Application.UseCases;

public class EmpleadoUseCases : IEmpleadoCommands
{
    private readonly IEmpleadoRepository _empleadoRepository;

    public EmpleadoUseCases(IEmpleadoRepository empleadoRepository)
    {
        _empleadoRepository = empleadoRepository;
    }

    public Task<IEnumerable<EmpleadoDto>> GetAllAsync()
    {
        return _empleadoRepository.GetAllAsync();
    }

    public Task<EmpleadoDto?> GetByIdAsync(int id)
    {
        return _empleadoRepository.GetByIdAsync(id);
    }

    public Task<int> CreateAsync(EmpleadoDto dto)
    {
        return _empleadoRepository.AddAsync(dto);
    }

    public Task UpdateAsync(EmpleadoDto dto)
    {
        return _empleadoRepository.UpdateAsync(dto);
    }

    public Task DeleteAsync(int id)
    {
        return _empleadoRepository.DeleteAsync(id);
    }
}
