using LabExamen.Application.DTOs;
using LabExamen.Application.Ports.Input;
using LabExamen.Application.Ports.Output;

namespace LabExamen.Application.UseCases;

public class UsuarioUseCases : IUsuarioCommands
{
    private readonly IUsuarioRepository _usuarioRepository;

    public UsuarioUseCases(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public Task<IEnumerable<UsuarioDto>> GetAllAsync()
    {
        return _usuarioRepository.GetAllAsync();
    }

    public Task<UsuarioDto?> GetByIdAsync(int id)
    {
        return _usuarioRepository.GetByIdAsync(id);
    }

    public Task<int> CreateAsync(UsuarioDto dto)
    {
        return _usuarioRepository.AddAsync(dto);
    }

    public Task UpdateAsync(UsuarioDto dto)
    {
        return _usuarioRepository.UpdateAsync(dto);
    }

    public Task DeleteAsync(int id)
    {
        return _usuarioRepository.DeleteAsync(id);
    }
}
