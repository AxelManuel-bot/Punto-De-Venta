using Microsoft.AspNetCore.Mvc;
using PuntoVenta.Application.Exceptions;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Application.ViewModels;

namespace PuntoVenta.Web.Controllers;

public class ReportesController : Controller
{
    private readonly IReporteService _reportes;

    public ReportesController(IReporteService reportes)
    {
        _reportes = reportes;
    }

    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> Ventas(DateTime? desde, DateTime? hasta)
    {
        var hoy = DateTime.Today;
        var inicio = (desde ?? new DateTime(hoy.Year, hoy.Month, 1)).Date;
        if (inicio > hoy) inicio = hoy;
        var fin = hasta.HasValue && hasta.Value.Date < hoy ? hasta.Value.Date : hoy;

        try
        {
            return View(await _reportes.VentasPorRangoAsync(inicio, fin));
        }
        catch (NegocioException ex)
        {
            TempData["Error"] = ex.Message;
            return View(new ReporteVentasViewModel(inicio, fin, new List<VentaResumenViewModel>(), 0, 0m));
        }
    }

    public async Task<IActionResult> StockBajo()
    {
        return View(await _reportes.ProductosStockBajoAsync());
    }

    public async Task<IActionResult> MasVendidos()
    {
        return View(await _reportes.ProductosMasVendidosAsync());
    }
}
