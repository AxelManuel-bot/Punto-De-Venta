using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Domain.Interfaces;

public interface IProductoRepository : IRepository<Producto>
{
    Task<List<Producto>> BuscarAsync(string? nombre);
    Task<Producto?> ObtenerConCategoriaAsync(int id);
    Task<List<Producto>> ObtenerPorIdsAsync(IEnumerable<int> ids);
    Task<bool> ApareceEnVentasAsync(int productoId);
    Task <List<Producto>> BuscarPorNombreAsync(string? busqueda);
    Task <Producto?> ObtenerIdAsync(int id);
}