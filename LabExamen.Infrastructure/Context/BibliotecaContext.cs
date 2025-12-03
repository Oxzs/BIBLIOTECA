using System;
using System.Collections.Generic;
using LabExamen.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace LabExamen.Infrastructure.Context;

public partial class BibliotecaContext : DbContext
{
    public BibliotecaContext(DbContextOptions<BibliotecaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<autore> autores { get; set; }

    public virtual DbSet<categoria> categorias { get; set; }

    public virtual DbSet<devolucione> devoluciones { get; set; }

    public virtual DbSet<empleado> empleados { get; set; }

    public virtual DbSet<libro> libros { get; set; }

    public virtual DbSet<prestamo> prestamos { get; set; }

    public virtual DbSet<usuario> usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        // Aplicar configuraciones desde el assembly (clases en Infrastructure/Configurations)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BibliotecaContext).Assembly);

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
