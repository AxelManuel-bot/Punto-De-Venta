using Microsoft.AspNetCore.Mvc;
using PuntoVenta.Application.Exceptions;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Application.ViewModels;

namespace PuntoVenta.Web.Controllers;

public class VentasController : Controller
{
    private readonly IVentaService _servicio;

    public VentasController(IVentaService servicio)
    {
        _servicio = servicio;
    }

    public async Task<IActionResult> Index() => View(await _servicio.ListarAsync());

    public async Task<IActionResult> Detalles(int id)
    {
        var venta = await _servicio.ObtenerAsync(id);
        return venta is null ? NotFound() : View(venta);
    }

    public async Task<IActionResult> Create()
    {
        var venta = new NuevaVentaViewModel();
        await _servicio.CargarOpcionesAsync(venta);
        return View(venta);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(nameof(NuevaVentaViewModel.ClienteId), nameof(NuevaVentaViewModel.Lineas))] NuevaVentaViewModel venta)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var id = await _servicio.CrearAsync(venta);
                TempData["Exito"] = "La venta se registró correctamente.";
                return RedirectToAction(nameof(Detalles), new { id });
            }
            catch (NegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await _servicio.CargarOpcionesAsync(venta);
        return View(venta);
    }
}
