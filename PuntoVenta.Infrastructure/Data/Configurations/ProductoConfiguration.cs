using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Infrastructure.Data.Configurations;

public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("Productos");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.Precio)
            .HasColumnType("decimal(18,2)");

        builder.HasOne(p => p.Categoria)
            .WithMany(c => c.Productos)
            .HasForeignKey(p => p.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Producto { Id = 1, Nombre = "Martillo de acero 16 oz", Precio = 350.00m, Stock = 40, CategoriaId = 1 },
            new Producto { Id = 2, Nombre = "Destornillador plano", Precio = 120.00m, Stock = 60, CategoriaId = 1 },
            new Producto { Id = 3, Nombre = "Alicate universal 8 pulgadas", Precio = 280.00m, Stock = 35, CategoriaId = 1 },
            new Producto { Id = 4, Nombre = "Taladro percutor 1/2 pulgada", Precio = 3850.00m, Stock = 12, CategoriaId = 2 },
            new Producto { Id = 5, Nombre = "Pulidora angular 4 1/2 pulgadas", Precio = 2950.00m, Stock = 4, CategoriaId = 2 },
            new Producto { Id = 6, Nombre = "Disco de corte para metal", Precio = 85.00m, Stock = 150, CategoriaId = 2 },
            new Producto { Id = 7, Nombre = "Tubo PVC 1/2 pulgada x 10 pies", Precio = 195.00m, Stock = 80, CategoriaId = 3 },
            new Producto { Id = 8, Nombre = "Llave de chorro 1/2 pulgada", Precio = 240.00m, Stock = 45, CategoriaId = 3 },
            new Producto { Id = 9, Nombre = "Cinta teflón", Precio = 25.00m, Stock = 200, CategoriaId = 3 },
            new Producto { Id = 10, Nombre = "Cable eléctrico #12 (metro)", Precio = 38.00m, Stock = 500, CategoriaId = 4 },
            new Producto { Id = 11, Nombre = "Interruptor sencillo", Precio = 65.00m, Stock = 90, CategoriaId = 4 },
            new Producto { Id = 12, Nombre = "Bombillo LED 9W", Precio = 75.00m, Stock = 120, CategoriaId = 4 },
            new Producto { Id = 13, Nombre = "Pintura blanca (galón)", Precio = 1450.00m, Stock = 25, CategoriaId = 5 },
            new Producto { Id = 14, Nombre = "Brocha de 3 pulgadas", Precio = 130.00m, Stock = 70, CategoriaId = 5 },
            new Producto { Id = 15, Nombre = "Rodillo para pintura", Precio = 160.00m, Stock = 50, CategoriaId = 5 },
            new Producto { Id = 16, Nombre = "Tornillos para gypsum (caja de 100)", Precio = 150.00m, Stock = 100, CategoriaId = 6 },
            new Producto { Id = 17, Nombre = "Clavos de 2 pulgadas (libra)", Precio = 55.00m, Stock = 150, CategoriaId = 6 }
        );
    }
}