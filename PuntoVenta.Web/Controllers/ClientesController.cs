using Microsoft.AspNetCore.Mvc;
using PuntoVenta.Application.Exceptions;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Application.ViewModels;
namespace PuntoVenta.Web.Controllers;

public class ClientesController : Controller
{
    private readonly IClienteService _servicio;
    public ClientesController(IClienteService servicio) => _servicio = servicio;
    public async Task<IActionResult> Index() => View(await _servicio.ListarAsync());
    public async Task<IActionResult> Details(int id)
    {
        var vm = await _servicio.ObtenerAsync(id);
        return vm is null ? NotFound() : View(vm);
    }
    public IActionResult Create() => View(new ClienteViewModel());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClienteViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);   // validación del servidor
        try
        {
            await _servicio.CrearAsync(vm);
            TempData["Exito"] = "Cliente creado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (NegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }
    }
    public async Task<IActionResult> Edit(int id)
    {
        var vm = await _servicio.ObtenerAsync(id);
        return vm is null ? NotFound() : View(vm);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ClienteViewModel vm)
    {
        if (id != vm.Id) return BadRequest();
        if (!ModelState.IsValid) return View(vm);
        try
        {
            await _servicio.EditarAsync(vm);
            TempData["Exito"] = "Cliente actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (NegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }
    }
    public async Task<IActionResult> Delete(int id)
    {
        var vm = await _servicio.ObtenerAsync(id);
        return vm is null ? NotFound() : View(vm);   // pantalla de confirmación
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _servicio.EliminarAsync(id);
            TempData["Exito"] = "Cliente eliminado.";
        }
        catch (NegocioException ex)
        {
            TempData["Error"] = ex.Message;   // mensaje claro de la regla
        }
        return RedirectToAction(nameof(Index));
    }
}
