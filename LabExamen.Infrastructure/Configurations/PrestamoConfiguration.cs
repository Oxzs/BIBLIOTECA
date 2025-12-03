using LabExamen.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LabExamen.Infrastructure.Configurations;

public class PrestamoConfiguration : IEntityTypeConfiguration<prestamo>
{
    public void Configure(EntityTypeBuilder<prestamo> builder)
    {
        builder.HasKey(e => e.id_prestamo).HasName("PRIMARY");
        builder.HasIndex(e => e.id_libro, "id_libro");
        builder.HasIndex(e => e.id_usuario, "id_usuario");
        builder.Property(e => e.id_prestamo).HasColumnType("int(11)");
        builder.Property(e => e.estado).HasMaxLength(20).HasDefaultValueSql("'Prestado'");
        builder.Property(e => e.fecha_prestamo).HasDefaultValueSql("curdate()");
        builder.Property(e => e.id_libro).HasColumnType("int(11)");
        builder.Property(e => e.id_usuario).HasColumnType("int(11)");

        builder.HasOne(d => d.id_libroNavigation).WithMany(p => p.prestamos)
            .HasForeignKey(d => d.id_libro)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("prestamos_ibfk_2");

        builder.HasOne(d => d.id_usuarioNavigation).WithMany(p => p.prestamos)
            .HasForeignKey(d => d.id_usuario)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("prestamos_ibfk_1");
    }
}
