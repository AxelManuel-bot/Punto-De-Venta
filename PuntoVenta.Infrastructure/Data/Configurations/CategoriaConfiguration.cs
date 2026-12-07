using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Infrastructure.Data.Configurations;

public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("Categorias");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Descripcion)
            .HasMaxLength(250);

        builder.HasData(
            new Categoria { Id = 1, Nombre = "Herramientas manuales", Descripcion = "Martillos, destornilladores, alicates y llaves" },
            new Categoria { Id = 2, Nombre = "Herramientas eléctricas", Descripcion = "Taladros, pulidoras, sierras y accesorios" },
            new Categoria { Id = 3, Nombre = "Plomería", Descripcion = "Tuberías, conexiones, llaves y accesorios de agua" },
            new Categoria { Id = 4, Nombre = "Electricidad", Descripcion = "Cables, interruptores, tomacorrientes y bombillos" },
            new Categoria { Id = 5, Nombre = "Pinturas", Descripcion = "Pinturas, brochas, rodillos y solventes" },
            new Categoria { Id = 6, Nombre = "Tornillería y fijaciones", Descripcion = "Tornillos, clavos, tuercas y anclajes" }
        );
    }
}