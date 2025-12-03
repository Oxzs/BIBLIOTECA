using LabExamen.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LabExamen.Infrastructure.Configurations;

public class EmpleadoConfiguration : IEntityTypeConfiguration<empleado>
{
    public void Configure(EntityTypeBuilder<empleado> builder)
    {
        builder.HasKey(e => e.id_empleado).HasName("PRIMARY");
        builder.HasIndex(e => e.usuario_sistema, "usuario_sistema").IsUnique();
        builder.Property(e => e.id_empleado).HasColumnType("int(11)");
        builder.Property(e => e.apellido).HasMaxLength(100);
        builder.Property(e => e.cargo).HasMaxLength(100);
        builder.Property(e => e.contrasena).HasMaxLength(200);
        builder.Property(e => e.nombre).HasMaxLength(100);
        builder.Property(e => e.usuario_sistema).HasMaxLength(50);
    }
}
