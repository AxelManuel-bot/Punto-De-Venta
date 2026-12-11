using PuntoVenta.Application.ViewModels;

namespace PuntoVenta.Application.Interfaces;

public interface IVentaService
{
    Task<List<VentaResumenViewModel>> ListarAsync();
    Task<VentaDetalleViewModel?> ObtenerAsync(int id);
    Task CargarOpcionesAsync(NuevaVentaViewModel venta);
    Task<int> CrearAsync(NuevaVentaViewModel venta);
}
