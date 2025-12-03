using LabExamen.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LabExamen.Infrastructure.Configurations;

public class LibroConfiguration : IEntityTypeConfiguration<libro>
{
    public void Configure(EntityTypeBuilder<libro> builder)
    {
        builder.HasKey(e => e.id_libro).HasName("PRIMARY");
        builder.HasIndex(e => e.id_autor, "id_autor");
        builder.HasIndex(e => e.id_categoria, "id_categoria");
        builder.HasIndex(e => e.isbn, "isbn").IsUnique();
        builder.Property(e => e.id_libro).HasColumnType("int(11)");
        builder.Property(e => e.anio_publicacion).HasColumnType("int(11)");
        builder.Property(e => e.id_autor).HasColumnType("int(11)");
        builder.Property(e => e.id_categoria).HasColumnType("int(11)");
        builder.Property(e => e.isbn).HasMaxLength(20);
        builder.Property(e => e.stock_disponible).HasColumnType("int(11)");
        builder.Property(e => e.stock_total).HasColumnType("int(11)");
        builder.Property(e => e.titulo).HasMaxLength(200);

        builder.HasOne(d => d.id_autorNavigation).WithMany(p => p.libros)
            .HasForeignKey(d => d.id_autor)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("libros_ibfk_1");

        builder.HasOne(d => d.id_categoriaNavigation).WithMany(p => p.libros)
            .HasForeignKey(d => d.id_categoria)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("libros_ibfk_2");
    }
}
