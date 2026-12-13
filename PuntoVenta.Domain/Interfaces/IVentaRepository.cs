using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Domain.Interfaces;

public interface IVentaRepository : IRepository<Venta>
{
    Task<List<Venta>> ObtenerListadoAsync();
    Task<Venta?> ObtenerDetalleAsync(int id);
    Task<List<Venta>> ObtenerPorRangoAsync(DateTime desde, DateTime hastaExclusivo);
    Task<List<Venta>> ObtenerVentasConDetallesAsync();
}