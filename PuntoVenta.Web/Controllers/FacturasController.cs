using Microsoft.AspNetCore.Mvc;
using PuntoVenta.Application.Exceptions;
using PuntoVenta.Application.Interfaces;
namespace PuntoVenta.Web.Controllers;

public class FacturasController : Controller
{
    private readonly IFacturaService _facturas;
    private readonly IConfiguration _config;
    public FacturasController(IFacturaService facturas, IConfiguration config)
    {
        _facturas = facturas;
        _config = config;
    }
    public async Task<IActionResult> Ver(int ventaId)
    {
        var vm = await _facturas.ObtenerPorVentaAsync(ventaId);
        if (vm is null) return NotFound();
        ViewBag.NegocioNombre = _config["Negocio:Nombre"];
        ViewBag.NegocioDireccion = _config["Negocio:Direccion"];
        ViewBag.NegocioTelefono = _config["Negocio:Telefono"];
        ViewBag.NegocioRnc = _config["Negocio:Rnc"];
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Anular(int ventaId)
    {
        try
        {
            await _facturas.AnularAsync(ventaId);
            TempData["Exito"] = "La factura fue anulada y el stock se devolvió al inventario.";
        }
        catch (NegocioException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Ver), new { ventaId });
    }
}