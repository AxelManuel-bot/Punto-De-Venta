using PuntoVenta.Application.ViewModels;

namespace PuntoVenta.Application.Interfaces;

public interface IReporteService
{
    /// <summary>Ventas vigentes (no anuladas) entre dos fechas, ambas incluidas.</summary>
    Task<ReporteVentasViewModel> VentasPorRangoAsync(DateTime desde, DateTime hasta);

    /// <summary>Productos cuyo stock es igual o menor que su stock mínimo.</summary>
    Task<List<ProductoStockBajoViewModel>> ProductosStockBajoAsync();

    /// <summary>Productos con más unidades vendidas, sin contar ventas anuladas.</summary>
    Task<List<ProductoMasVendidoViewModel>> ProductosMasVendidosAsync(int top = 10);
}
