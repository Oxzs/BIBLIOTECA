using LabExamen.Application.DTOs;
using LabExamen.Application.Ports.Output;
using LabExamen.Infrastructure.Context;
using LabExamen.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace LabExamen.Infrastructure.Repositories;

public class LibroRepository : ILibroRepository
{
    private readonly BibliotecaContext _context;

    public LibroRepository(BibliotecaContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<LibroDto>> GetAllAsync()
    {
        return await _context.libros.AsQueryable().Select(l => new LibroDto
        {
            Id = l.id_libro,
            Titulo = l.titulo,
            Isbn = l.isbn,
            AutorId = l.id_autor,
            CategoriaId = l.id_categoria,
            AnioPublicacion = l.anio_publicacion.HasValue ? l.anio_publicacion.Value : (int?)null,
            StockTotal = l.stock_total,
            StockDisponible = l.stock_disponible
        }).ToListAsync<LibroDto>();
    }

    public async Task<LibroDto?> GetByIdAsync(int id)
    {
        var l = await _context.libros.FindAsync(id);
        if (l == null) return null;
        return new LibroDto
        {
            Id = l.id_libro,
            Titulo = l.titulo,
            Isbn = l.isbn,
            AutorId = l.id_autor,
            CategoriaId = l.id_categoria,
            AnioPublicacion = l.anio_publicacion.HasValue ? l.anio_publicacion.Value : (int?)null,
            StockTotal = l.stock_total,
            StockDisponible = l.stock_disponible
        };
    }

    public async Task<int> AddAsync(LibroDto dto)
    {
        var entity = new libro
        {
            titulo = dto.Titulo,
            isbn = dto.Isbn,
            id_autor = dto.AutorId,
            id_categoria = dto.CategoriaId,
            anio_publicacion = dto.AnioPublicacion,
            stock_total = dto.StockTotal,
            stock_disponible = dto.StockDisponible
        };
        _context.libros.Add(entity);
        await _context.SaveChangesAsync();
        return entity.id_libro;
    }

    public async Task UpdateAsync(LibroDto dto)
    {
        var entity = await _context.libros.FindAsync(dto.Id);
        if (entity == null) return;
        entity.titulo = dto.Titulo;
        entity.isbn = dto.Isbn;
        entity.id_autor = dto.AutorId;
        entity.id_categoria = dto.CategoriaId;
        entity.anio_publicacion = dto.AnioPublicacion;
        entity.stock_total = dto.StockTotal;
        entity.stock_disponible = dto.StockDisponible;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.libros.FindAsync(id);
        if (entity == null) return;
        _context.libros.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
