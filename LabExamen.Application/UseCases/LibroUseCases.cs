using LabExamen.Application.DTOs;
using LabExamen.Application.Ports.Input;
using LabExamen.Application.Ports.Output;

namespace LabExamen.Application.UseCases;

public class LibroUseCases : ILibroCommands
{
    private readonly ILibroRepository _libroRepository;

    public LibroUseCases(ILibroRepository libroRepository)
    {
        _libroRepository = libroRepository;
    }

    public Task<IEnumerable<LibroDto>> GetAllAsync()
    {
        return _libroRepository.GetAllAsync();
    }

    public Task<LibroDto?> GetByIdAsync(int id)
    {
        return _libroRepository.GetByIdAsync(id);
    }

    public Task<int> CreateAsync(LibroDto dto)
    {
        return _libroRepository.AddAsync(dto);
    }

    public Task UpdateAsync(LibroDto dto)
    {
        return _libroRepository.UpdateAsync(dto);
    }

    public Task DeleteAsync(int id)
    {
        return _libroRepository.DeleteAsync(id);
    }
}
