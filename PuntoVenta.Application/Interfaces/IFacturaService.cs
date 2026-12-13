using PuntoVenta.Application.ViewModels;
using PuntoVenta.Domain.Entities;
namespace PuntoVenta.Application.Interfaces;

public interface IFacturaService
{
    /// Crea la factura (con su número) y la agrega al contexto. NO guarda:
    /// quien llama (VentaService) hace un único GuardarCambiosAsync().
    Task<Factura> CrearFacturaParaVentaAsync(Venta venta);
    Task<FacturaViewModel?> ObtenerPorVentaAsync(int ventaId);
    /// <summary>Anula la factura de la venta y devuelve el stock de sus productos.</summary>
    Task AnularAsync(int ventaId);
}
