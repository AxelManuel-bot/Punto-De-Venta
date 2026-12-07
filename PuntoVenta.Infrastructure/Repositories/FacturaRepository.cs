using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces;
using PuntoVenta.Infrastructure.Data;

namespace PuntoVenta.Infrastructure.Repositories;

public class FacturaRepository : IFacturaRepository
{
    private readonly AppDbContext _context;

    public FacturaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AgregarAsync(Factura factura)
    {
        await _context.Facturas.AddAsync(factura);
    }

    public async Task<Factura?> ObtenerPorVentaIdAsync(int ventaId)
    {
        return await _context.Facturas
            .Include(f => f.Venta)
                .ThenInclude(v => v.Cliente)
            .Include(f => f.Venta)
                .ThenInclude(v => v.Detalles)
                    .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(f => f.VentaId == ventaId);
    }

    public async Task<string> GenerarSiguienteNumeroAsync()
    {
        var ultimo = await _context.Facturas
            .OrderByDescending(f => f.Id)
            .Select(f => f.Numero)
            .FirstOrDefaultAsync();

        var siguiente = 1;

        if (ultimo != null && ultimo.Length > 4 && int.TryParse(ultimo.Substring(4), out var numero))
        {
            siguiente = numero + 1;
        }

        return $"FAC-{siguiente:D6}";
    }
}