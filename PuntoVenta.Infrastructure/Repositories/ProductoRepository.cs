using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces;
using PuntoVenta.Infrastructure.Data;



namespace PuntoVenta.Infrastructure.Repositories;

public class ProductoRepository : Repository<Producto>, IProductoRepository
{
    public ProductoRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<Producto>> BuscarAsync(string? nombre)
    {
        var consulta = _context.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            consulta = consulta.Where(p => p.Nombre.Contains(nombre));
        }

        return await consulta.OrderBy(p => p.Nombre).ToListAsync();
    }

    public async Task<Producto?> ObtenerConCategoriaAsync(int id)
    {
        return await _context.Productos
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<Producto>> ObtenerPorIdsAsync(IEnumerable<int> ids)
    {
        var lista = ids.ToList();
        return await _context.Productos
            .Where(p => lista.Contains(p.Id))
            .ToListAsync();
    }

    public async Task<bool> ApareceEnVentasAsync(int productoId)
    {
        return await _context.DetallesVenta.AnyAsync(d => d.ProductoId == productoId);
    }

    public async Task<List<Producto>> BuscarPorNombreAsync(string? busqueda)
    {
        var consulta = _context.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            var texto = busqueda.Trim();
            consulta = consulta.Where(p => p.Nombre.Contains(texto));
        }

        return await consulta
            .OrderBy(p => p.Nombre)
            .ToListAsync();
    }

    public async Task<Producto?> ObtenerIdAsync(int id)
    {
        return await _context.Productos
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}