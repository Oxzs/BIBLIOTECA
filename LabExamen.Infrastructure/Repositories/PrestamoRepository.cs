using LabExamen.Application.DTOs;
using LabExamen.Application.Ports.Output;
using LabExamen.Infrastructure.Context;
using LabExamen.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace LabExamen.Infrastructure.Repositories;

public class PrestamoRepository : IPrestamoRepository
{
    private readonly BibliotecaContext _context;

    public PrestamoRepository(BibliotecaContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PrestamoDto>> GetAllAsync()
    {
        return await _context.prestamos.Select(p => new PrestamoDto
        {
            Id = p.id_prestamo,
            UsuarioId = p.id_usuario,
            LibroId = p.id_libro,
            FechaPrestamo = p.fecha_prestamo,
            FechaDevolucion = p.fecha_devolucion,
            FechaLimite = p.fecha_limite,
            Estado = p.estado
        }).ToListAsync();
    }

    public async Task<PrestamoDto?> GetByIdAsync(int id)
    {
        var p = await _context.prestamos.FindAsync(id);
        if (p == null) return null;
        return new PrestamoDto
        {
            Id = p.id_prestamo,
            UsuarioId = p.id_usuario,
            LibroId = p.id_libro,
            FechaPrestamo = p.fecha_prestamo,
            FechaDevolucion = p.fecha_devolucion,
            FechaLimite = p.fecha_limite,
            Estado = p.estado
        };
    }

    public async Task<int> AddAsync(PrestamoDto dto)
    {
        var entity = new prestamo
        {
            id_usuario = dto.UsuarioId,
            id_libro = dto.LibroId,
            fecha_prestamo = dto.FechaPrestamo,
            fecha_devolucion = dto.FechaDevolucion,
            fecha_limite = dto.FechaLimite,
            estado = dto.Estado
        };
        _context.prestamos.Add(entity);
        await _context.SaveChangesAsync();
        return entity.id_prestamo;
    }

    public async Task UpdateAsync(PrestamoDto dto)
    {
        var entity = await _context.prestamos.FindAsync(dto.Id);
        if (entity == null) return;
        entity.id_usuario = dto.UsuarioId;
        entity.id_libro = dto.LibroId;
        entity.fecha_prestamo = dto.FechaPrestamo;
        entity.fecha_devolucion = dto.FechaDevolucion;
        entity.fecha_limite = dto.FechaLimite;
        entity.estado = dto.Estado;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.prestamos.FindAsync(id);
        if (entity == null) return;
        _context.prestamos.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
