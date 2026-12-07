using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces;
using PuntoVenta.Infrastructure.Data;

namespace PuntoVenta.Infrastructure.Repositories;

public class VentaRepository : Repository<Venta>, IVentaRepository
{
    public VentaRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<Venta>> ObtenerListadoAsync()
    {
        return await _context.Ventas
            .AsNoTracking()
            .Include(v => v.Cliente)
            .Include(v => v.Factura)
            .OrderByDescending(v => v.Fecha)
            .ToListAsync();
    }

    public async Task<Venta?> ObtenerDetalleAsync(int id)
    {
        return await _context.Ventas
            .Include(v => v.Cliente)
            .Include(v => v.Factura)
            .Include(v => v.Detalles)
                .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(v => v.Id == id);
    }
}