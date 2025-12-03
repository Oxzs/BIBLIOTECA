using LabExamen.Application.DTOs;
using LabExamen.Application.Ports.Output;
using LabExamen.Infrastructure.Context;
using LabExamen.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace LabExamen.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly BibliotecaContext _context;

    public UsuarioRepository(BibliotecaContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<UsuarioDto>> GetAllAsync()
    {
        return await _context.usuarios.AsQueryable()
            .Select(u => new UsuarioDto
            {
                Id = u.id_usuario,
                Nombre = u.nombre,
                Apellido = u.apellido,
                Dni = u.dni,
                Telefono = u.telefono,
                Email = u.email,
                Direccion = u.direccion,
                FechaRegistro = u.fecha_registro.HasValue ? u.fecha_registro.Value : (DateOnly?)null
            })
            .ToListAsync<UsuarioDto>();
    }

    public async Task<UsuarioDto?> GetByIdAsync(int id)
    {
        var u = await _context.usuarios.FindAsync(id);
        if (u == null) return null;
        return new UsuarioDto
        {
            Id = u.id_usuario,
            Nombre = u.nombre,
            Apellido = u.apellido,
            Dni = u.dni,
            Telefono = u.telefono,
            Email = u.email,
            Direccion = u.direccion,
            FechaRegistro = u.fecha_registro.HasValue ? u.fecha_registro.Value : (DateOnly?)null
        };
    }

    public async Task<int> AddAsync(UsuarioDto dto)
    {
        var entity = new usuario
        {
            nombre = dto.Nombre,
            apellido = dto.Apellido,
            dni = dto.Dni,
            telefono = dto.Telefono,
            email = dto.Email,
            direccion = dto.Direccion,
            fecha_registro = dto.FechaRegistro
        };
        _context.usuarios.Add(entity);
        await _context.SaveChangesAsync();
        return entity.id_usuario;
    }

    public async Task UpdateAsync(UsuarioDto dto)
    {
        var entity = await _context.usuarios.FindAsync(dto.Id);
        if (entity == null) return;
        entity.nombre = dto.Nombre;
        entity.apellido = dto.Apellido;
        entity.dni = dto.Dni;
        entity.telefono = dto.Telefono;
        entity.email = dto.Email;
        entity.direccion = dto.Direccion;
        entity.fecha_registro = dto.FechaRegistro;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.usuarios.FindAsync(id);
        if (entity == null) return;
        _context.usuarios.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
