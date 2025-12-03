using LabExamen.Application.DTOs;
using LabExamen.Application.Ports.Input;
using LabExamen.Application.Ports.Output;

namespace LabExamen.Application.UseCases;

public class AutorUseCases : IAutorCommands
{
    private readonly IAutorRepository _autorRepository;

    public AutorUseCases(IAutorRepository autorRepository)
    {
        _autorRepository = autorRepository;
    }

    public Task<IEnumerable<AutorDto>> GetAllAsync()
    {
        return _autorRepository.GetAllAsync();
    }

    public Task<AutorDto?> GetByIdAsync(int id)
    {
        return _autorRepository.GetByIdAsync(id);
    }

    public Task<int> CreateAsync(AutorDto dto)
    {
        return _autorRepository.AddAsync(dto);
    }

    public Task UpdateAsync(AutorDto dto)
    {
        return _autorRepository.UpdateAsync(dto);
    }

    public Task DeleteAsync(int id)
    {
        return _autorRepository.DeleteAsync(id);
    }
}
