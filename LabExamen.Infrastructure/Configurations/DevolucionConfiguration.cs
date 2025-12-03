using LabExamen.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LabExamen.Infrastructure.Configurations;

public class DevolucionConfiguration : IEntityTypeConfiguration<devolucione>
{
    public void Configure(EntityTypeBuilder<devolucione> builder)
    {
        builder.HasKey(e => e.id_devolucion).HasName("PRIMARY");
        builder.HasIndex(e => e.id_prestamo, "id_prestamo");
        builder.Property(e => e.id_devolucion).HasColumnType("int(11)");
        builder.Property(e => e.id_prestamo).HasColumnType("int(11)");
        builder.Property(e => e.multa).HasPrecision(10,2).HasDefaultValueSql("'0.00'");

        builder.HasOne(d => d.id_prestamoNavigation).WithMany(p => p.devoluciones)
            .HasForeignKey(d => d.id_prestamo)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("devoluciones_ibfk_1");
    }
}
