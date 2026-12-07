using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Infrastructure.Data.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(c => c.CedulaRnc)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(c => c.Telefono)
            .HasMaxLength(20);

        builder.Property(c => c.Correo)
            .HasMaxLength(100);

        builder.HasData(
            new Cliente { Id = 1, Nombre = "Consumidor final", CedulaRnc = "00000000000" },
            new Cliente { Id = 2, Nombre = "Juan Pérez", CedulaRnc = "00112345678", Telefono = "809-555-0101", Correo = "juan.perez@example.com" },
            new Cliente { Id = 3, Nombre = "Constructora Los Pinos SRL", CedulaRnc = "101234567", Telefono = "809-555-0102", Correo = "compras@lospinos.example.com" }
        );
    }
}