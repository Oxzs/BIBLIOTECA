using LabExamen.Application.DTOs;
using LabExamen.Application.Ports.Output;
using LabExamen.Infrastructure.Context;
using LabExamen.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace LabExamen.Infrastructure.Repositories;

public class AutorRepository : IAutorRepository
{
    private readonly BibliotecaContext _context;

    public AutorRepository(BibliotecaContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AutorDto>> GetAllAsync()
    {
        return await _context.autores.Select(a => new AutorDto
        {
            Id = a.id_autor,
            Nombre = a.nombre,
            Nacionalidad = a.nacionalidad
        }).ToListAsync();
    }

    public async Task<AutorDto?> GetByIdAsync(int id)
    {
        var a = await _context.autores.FindAsync(id);
        if (a == null) return null;
        return new AutorDto
        {
            Id = a.id_autor,
            Nombre = a.nombre,
            Nacionalidad = a.nacionalidad
        };
    }

    public async Task<int> AddAsync(AutorDto dto)
    {
        var entity = new autore
        {
            nombre = dto.Nombre,
            nacionalidad = dto.Nacionalidad
        };
        _context.autores.Add(entity);
        await _context.SaveChangesAsync();
        return entity.id_autor;
    }

    public async Task UpdateAsync(AutorDto dto)
    {
        var entity = await _context.autores.FindAsync(dto.Id);
        if (entity == null) return;
        entity.nombre = dto.Nombre;
        entity.nacionalidad = dto.Nacionalidad;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.autores.FindAsync(id);
        if (entity == null) return;
        _context.autores.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
