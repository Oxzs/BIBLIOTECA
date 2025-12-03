using LabExamen.Application.DTOs;
using LabExamen.Application.Ports.Output;
using LabExamen.Infrastructure.Context;
using LabExamen.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace LabExamen.Infrastructure.Repositories;

public class DevolucionRepository : IDevolucionRepository
{
    private readonly BibliotecaContext _context;

    public DevolucionRepository(BibliotecaContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DevolucionDto>> GetAllAsync()
    {
        return await _context.devoluciones.Select(d => new DevolucionDto
        {
            Id = d.id_devolucion,
            PrestamoId = d.id_prestamo,
            FechaDevolucion = d.fecha_devolucion,
            Multa = d.multa
        }).ToListAsync();
    }

    public async Task<DevolucionDto?> GetByIdAsync(int id)
    {
        var d = await _context.devoluciones.FindAsync(id);
        if (d == null) return null;
        return new DevolucionDto
        {
            Id = d.id_devolucion,
            PrestamoId = d.id_prestamo,
            FechaDevolucion = d.fecha_devolucion,
            Multa = d.multa
        };
    }

    public async Task<int> AddAsync(DevolucionDto dto)
    {
        var entity = new devolucione
        {
            id_prestamo = dto.PrestamoId,
            fecha_devolucion = dto.FechaDevolucion,
            multa = dto.Multa
        };
        _context.devoluciones.Add(entity);
        await _context.SaveChangesAsync();
        return entity.id_devolucion;
    }

    public async Task UpdateAsync(DevolucionDto dto)
    {
        var entity = await _context.devoluciones.FindAsync(dto.Id);
        if (entity == null) return;
        entity.id_prestamo = dto.PrestamoId;
        entity.fecha_devolucion = dto.FechaDevolucion;
        entity.multa = dto.Multa;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.devoluciones.FindAsync(id);
        if (entity == null) return;
        _context.devoluciones.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
