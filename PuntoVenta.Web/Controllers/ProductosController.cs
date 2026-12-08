using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PuntoVenta.Application.Exceptions;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Application.ViewModels;

namespace PuntoVenta.Web.Controllers
{
    public class ProductosController : Controller
    {
        private readonly IProductoService _producto;
        private readonly ICategoriaService _categoria;

        public ProductosController(IProductoService producto, ICategoriaService categoria)
        {
            _producto = producto;
            _categoria = categoria;
        }

        public async Task<IActionResult> Index(string? busqueda)
        {
            ViewBag.Busqueda = busqueda;
            return View(await _producto.ListarAsync(busqueda));
        }

        public async Task<IActionResult> Detalles(int id)
        {
            var vm = await _producto.ObtenerAsync(id);
            return vm is null ? NotFound() : View(vm);
        }

        public async Task<IActionResult> Crear()
        {
            await CargarCategoriasAsync();
            return View(new ProductosViewModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(ProductosViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await CargarCategoriasAsync(vm.CategoriaId);
                return View(vm);
            }

            try
            {
                await _producto.CrearAsync(vm);
                TempData["Exito"] = "El producto se creó correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (NegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await CargarCategoriasAsync(vm.CategoriaId);
                return View(vm);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var vm = await _producto.ObtenerAsync(id);
            if (vm is null) return NotFound();

            await CargarCategoriasAsync(vm.CategoriaId);
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, ProductosViewModel vm)
        {
            if (id != vm.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                await CargarCategoriasAsync(vm.CategoriaId);
                return View(vm);
            }

            try
            {
                await _producto.EditarAsync(vm);
                TempData["Exito"] = "El producto se editó correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (NegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await CargarCategoriasAsync(vm.CategoriaId);
                return View(vm);
            }
        }

        public async Task<IActionResult> Eliminar(int id)
        {
            var vm = await _producto.ObtenerAsync(id);
            return vm is null ? NotFound() : View(vm);
        }

        [HttpPost, ActionName("Eliminar"), ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            try
            {
                await _producto.EliminarAsync(id);
                TempData["Exito"] = "El producto se eliminó correctamente.";
            }
            catch (NegocioException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task CargarCategoriasAsync(int? seleccionada = null)
        {
            var cats = await _categoria.ListarAsync();
            ViewBag.Categorias = new SelectList(cats, "Id", "Nombre", seleccionada);
        }
    }
}