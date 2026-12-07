using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Infrastructure.Data.Configurations;

public class FacturaConfiguration : IEntityTypeConfiguration<Factura>
{
    public void Configure(EntityTypeBuilder<Factura> builder)
    {
        builder.ToTable("Facturas");
        builder.HasKey(f => f.Id);

        builder.Property(f => f.Numero)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(f => f.Numero)
            .IsUnique();

        builder.Property(f => f.Total)
            .HasColumnType("decimal(18,2)");

        builder.HasOne(f => f.Venta)
            .WithOne(v => v.Factura)
            .HasForeignKey<Factura>(f => f.VentaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}