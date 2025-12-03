using LabExamen.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LabExamen.Infrastructure.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<usuario>
{
    public void Configure(EntityTypeBuilder<usuario> builder)
    {
        builder.HasKey(e => e.id_usuario).HasName("PRIMARY");
        builder.HasIndex(e => e.dni, "dni").IsUnique();
        builder.HasIndex(e => e.email, "email").IsUnique();
        builder.Property(e => e.id_usuario).HasColumnType("int(11)");
        builder.Property(e => e.apellido).HasMaxLength(100);
        builder.Property(e => e.direccion).HasColumnType("text");
        builder.Property(e => e.dni).HasMaxLength(20);
        builder.Property(e => e.email).HasMaxLength(100);
        builder.Property(e => e.fecha_registro).HasDefaultValueSql("curdate()");
        builder.Property(e => e.nombre).HasMaxLength(100);
        builder.Property(e => e.telefono).HasMaxLength(20);
    }
}
