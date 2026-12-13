using PuntoVenta.Application.Exceptions;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Application.ViewModels;
using PuntoVenta.Domain.Interfaces;

namespace PuntoVenta.Application.Services;

internal class ReporteService : IReporteService
{
    private readonly IVentaRepository _ventas;
    private readonly IProductoRepository _productos;

    public ReporteService(IVentaRepository ventas, IProductoRepository productos)
    {
        _ventas = ventas;
        _productos = productos;
    }

    public async Task<ReporteVentasViewModel> VentasPorRangoAsync(DateTime desde, DateTime hasta)
    {
        if (desde.Date > hasta.Date)
        {
            throw new NegocioException("La fecha inicial no puede ser mayor que la fecha final.");
        }

        var ventas = await _ventas.ObtenerPorRangoAsync(desde.Date, hasta.Date.AddDays(1));
        var vigentes = ventas.Where(v => !v.Anulada).ToList();

        var filas = vigentes
            .Select(v => new VentaResumenViewModel(
                v.Id, v.Fecha, v.Cliente.Nombre, v.Total, v.Factura?.Numero, v.Factura?.Anulada ?? false))
            .ToList();

        return new ReporteVentasViewModel(desde.Date, hasta.Date, filas, filas.Count, vigentes.Sum(v => v.Total));
    }

    public async Task<List<ProductoStockBajoViewModel>> ProductosStockBajoAsync()
    {
        var productos = await _productos.BuscarPorNombreAsync(null);

        return productos
            .Where(p => p.Stock <= p.StockMinimo)
            .OrderBy(p => p.Stock)
            .ThenBy(p => p.Nombre)
            .Select(p => new ProductoStockBajoViewModel(p.Id, p.Nombre, p.Categoria?.Nombre ?? "", p.Stock, p.StockMinimo))
            .ToList();
    }

    public async Task<List<ProductoMasVendidoViewModel>> ProductosMasVendidosAsync(int top = 10)
    {
        var ventas = await _ventas.ObtenerVentasConDetallesAsync();

        return ventas
            .SelectMany(v => v.Detalles)
            .GroupBy(d => new { d.ProductoId, d.Producto.Nombre })
            .Select(g => new ProductoMasVendidoViewModel(
                g.Key.ProductoId, g.Key.Nombre, g.Sum(d => d.Cantidad), g.Sum(d => d.Subtotal)))
            .OrderByDescending(x => x.CantidadVendida)
            .ThenBy(x => x.Nombre)
            .Take(top)
            .ToList();
    }
}
