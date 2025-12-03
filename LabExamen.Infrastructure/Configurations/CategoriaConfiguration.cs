using LabExamen.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LabExamen.Infrastructure.Configurations;

public class CategoriaConfiguration : IEntityTypeConfiguration<categoria>
{
    public void Configure(EntityTypeBuilder<categoria> builder)
    {
        builder.HasKey(e => e.id_categoria).HasName("PRIMARY");
        builder.HasIndex(e => e.nombre).IsUnique();
        builder.Property(e => e.id_categoria).HasColumnType("int(11)");
        builder.Property(e => e.nombre).HasMaxLength(100);
    }
}
