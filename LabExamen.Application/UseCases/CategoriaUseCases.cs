using LabExamen.Application.DTOs;
using LabExamen.Application.Ports.Input;
using LabExamen.Application.Ports.Output;

namespace LabExamen.Application.UseCases;

public class CategoriaUseCases : ICategoriaCommands
{
    private readonly ICategoriaRepository _categoriaRepository;

    public CategoriaUseCases(ICategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    public Task<IEnumerable<CategoriaDto>> GetAllAsync()
    {
        return _categoriaRepository.GetAllAsync();
    }

    public Task<CategoriaDto?> GetByIdAsync(int id)
    {
        return _categoriaRepository.GetByIdAsync(id);
    }

    public Task<int> CreateAsync(CategoriaDto dto)
    {
        return _categoriaRepository.AddAsync(dto);
    }

    public Task UpdateAsync(CategoriaDto dto)
    {
        return _categoriaRepository.UpdateAsync(dto);
    }

    public Task DeleteAsync(int id)
    {
        return _categoriaRepository.DeleteAsync(id);
    }
}
