using LabExamen.Application.DTOs;
using LabExamen.Application.Ports.Output;
using LabExamen.Infrastructure.Context;
using LabExamen.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace LabExamen.Infrastructure.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly BibliotecaContext _context;

    public CategoriaRepository(BibliotecaContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CategoriaDto>> GetAllAsync()
    {
        return await _context.categorias.Select(c => new CategoriaDto
        {
            Id = c.id_categoria,
            Nombre = c.nombre
        }).ToListAsync();
    }

    public async Task<CategoriaDto?> GetByIdAsync(int id)
    {
        var c = await _context.categorias.FindAsync(id);
        if (c == null) return null;
        return new CategoriaDto
        {
            Id = c.id_categoria,
            Nombre = c.nombre
        };
    }

    public async Task<int> AddAsync(CategoriaDto dto)
    {
        var entity = new categoria
        {
            nombre = dto.Nombre
        };
        _context.categorias.Add(entity);
        await _context.SaveChangesAsync();
        return entity.id_categoria;
    }

    public async Task UpdateAsync(CategoriaDto dto)
    {
        var entity = await _context.categorias.FindAsync(dto.Id);
        if (entity == null) return;
        entity.nombre = dto.Nombre;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.categorias.FindAsync(id);
        if (entity == null) return;
        _context.categorias.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
