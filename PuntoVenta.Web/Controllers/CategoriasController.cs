using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using PuntoVenta.Application.Exceptions;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Application.ViewModels;

namespace PuntoVenta.Web.Controllers
{
    public class CategoriasController : Controller
    {
        private readonly ICategoriaService _servicio;
        public CategoriasController(ICategoriaService servicio) => _servicio = servicio;

        public async Task<IActionResult> Index()
        {
            var lista = await _servicio.ListarAsync();
            return View(lista);
        }

        public async Task <IActionResult> Detalles (int id)
        {
            var vm = await _servicio.ObtenerAsync(id);
            return vm is null ? NotFound() : View(vm);
        }

        public IActionResult Crear() => View(new CategoriasViewModel());


        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult > Crear (CategoriasViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm); // Validacion del servidor
            try
            
            {
                await _servicio.CrearAsync(vm);
                TempData["Exito"] = "La categoría se creó correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (NegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
        }

        public async Task<IActionResult> Editar(int id)
        {
            var vm = await _servicio.ObtenerAsync(id);
            return vm is null ? NotFound() : View(vm);
        }



        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, CategoriasViewModel vm)
        {
            if (id != vm.Id) return BadRequest();
            if (!ModelState.IsValid) return View(vm);
            try
            {
                await _servicio.EditarAsync(vm);
                TempData["Exito"] = "La categoría se editó correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (NegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
        }

            public async Task <IActionResult> Eliminar(int id)
        {
            var vm = await _servicio.ObtenerAsync(id);
            return vm is null ? NotFound() : View(vm);   ///Confirmacion por Pantalla
        }

        [HttpPost, ActionName("Eliminar"), ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            try
            {
                await _servicio.EliminarAsync(id);
                TempData["Exito"] = "La categoría se eliminó correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (NegocioException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
    }

}
