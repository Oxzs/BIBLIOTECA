using LabExamen.Application.DTOs;
using LabExamen.Application.Ports.Output;
using LabExamen.Infrastructure.Context;
using LabExamen.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace LabExamen.Infrastructure.Repositories;

public class EmpleadoRepository : IEmpleadoRepository
{
    private readonly BibliotecaContext _context;

    public EmpleadoRepository(BibliotecaContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<EmpleadoDto>> GetAllAsync()
    {
        return await _context.empleados.Select(e => new EmpleadoDto
        {
            Id = e.id_empleado,
            Nombre = e.nombre,
            Apellido = e.apellido,
            Cargo = e.cargo,
            UsuarioSistema = e.usuario_sistema
        }).ToListAsync<EmpleadoDto>();
    }

    public async Task<EmpleadoDto?> GetByIdAsync(int id)
    {
        var e = await _context.empleados.FindAsync(id);
        if (e == null) return null;
        return new EmpleadoDto
        {
            Id = e.id_empleado,
            Nombre = e.nombre,
            Apellido = e.apellido,
            Cargo = e.cargo,
            UsuarioSistema = e.usuario_sistema
        };
    }

    public async Task<EmpleadoDto?> GetByUsuarioSistemaAsync(string usuarioSistema)
    {
        var e = await _context.empleados.FirstOrDefaultAsync(x => x.usuario_sistema == usuarioSistema);
        if (e == null) return null;
        return new EmpleadoDto
        {
            Id = e.id_empleado,
            Nombre = e.nombre,
            Apellido = e.apellido,
            Cargo = e.cargo,
            UsuarioSistema = e.usuario_sistema
        };
    }

    public async Task<EmpleadoAuthDto?> GetAuthByUsuarioSistemaAsync(string usuarioSistema)
    {
        var e = await _context.empleados.FirstOrDefaultAsync(x => x.usuario_sistema == usuarioSistema);
        if (e == null) return null;
        return new EmpleadoAuthDto
        {
            Id = e.id_empleado,
            UsuarioSistema = e.usuario_sistema,
            Contrasena = e.contrasena ?? string.Empty
        };
    }

    public async Task<int> AddAsync(EmpleadoDto dto)
    {
        var entity = new empleado
        {
            nombre = dto.Nombre,
            apellido = dto.Apellido,
            cargo = dto.Cargo,
            usuario_sistema = dto.UsuarioSistema,
            contrasena = ""
        };
        _context.empleados.Add(entity);
        await _context.SaveChangesAsync();
        return entity.id_empleado;
    }

    public async Task UpdateAsync(EmpleadoDto dto)
    {
        var entity = await _context.empleados.FindAsync(dto.Id);
        if (entity == null) return;
        entity.nombre = dto.Nombre;
        entity.apellido = dto.Apellido;
        entity.cargo = dto.Cargo;
        entity.usuario_sistema = dto.UsuarioSistema;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.empleados.FindAsync(id);
        if (entity == null) return;
        _context.empleados.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
