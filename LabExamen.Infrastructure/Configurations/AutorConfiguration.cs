using LabExamen.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LabExamen.Infrastructure.Configurations;

public class AutorConfiguration : IEntityTypeConfiguration<autore>
{
    public void Configure(EntityTypeBuilder<autore> builder)
    {
        builder.HasKey(e => e.id_autor).HasName("PRIMARY");
        builder.Property(e => e.id_autor).HasColumnType("int(11)");
        builder.Property(e => e.nacionalidad).HasMaxLength(100);
        builder.Property(e => e.nombre).HasMaxLength(150);
    }
}
