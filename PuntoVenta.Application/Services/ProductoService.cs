using System;
using System.Collections.Generic;
using System.Text;
using PuntoVenta.Application.ViewModels;
using PuntoVenta.Application.Exceptions;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces;


namespace PuntoVenta.Application.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _producto;
        private readonly ICategoriaRepository _categoria;
        private readonly IUnitOfWork _uow;

        public ProductoService(IProductoRepository producto, ICategoriaRepository categoria, IUnitOfWork uow)
        {
            _producto = producto;
            _categoria = categoria;
            _uow = uow;
        }

        public async Task<List<ProductosViewModel>> ListarAsync(string? busqueda = null)
        {
            var lista = await _producto.BuscarPorNombreAsync(busqueda);
            return lista.Select(ToVm).ToList();
        }

        public async Task <ProductosViewModel?> ObtenerAsync(int id)
        {
            var p = await _producto.ObtenerIdAsync(id);
            return p is null ? null : ToVm(p);
        }

        public async Task CrearAsync(ProductosViewModel vm)
        {
            await ValidarNombreUnicoAsync(vm.Nombre, vm.Id);
            await ValidarCategoriaAsync(vm.CategoriaId);
            await _producto.AgregarAsync(new Producto

            {
                Nombre = vm.Nombre.Trim(),
                Descripcion = vm.Descripcion?.Trim(),
                Precio = vm.Precio,
                Stock = vm.Stock,
                StockMinimo = vm.StockMinimo,
                CategoriaId = vm.CategoriaId
            });


            await _uow.GuardarCambiosAsync();

        }

        private async Task ValidarNombreUnicoAsync(string nombre, int idActual)
        {
            var nombreLimpio = nombre.Trim();
            var coincidencias = await _producto.BuscarPorNombreAsync(nombreLimpio);
            if (coincidencias.Any(p => p.Id != idActual &&
                string.Equals(p.Nombre, nombreLimpio, StringComparison.OrdinalIgnoreCase)))
                throw new NegocioException($"Ya existe un producto llamado \"{nombreLimpio}\".");
        }
        private async Task ValidarCategoriaAsync(int categoriaId)
        {
            if (await _categoria.ObtenerPorIdAsync(categoriaId) is null)
                throw new NegocioException("La categoría seleccionada no existe.");
        }

        public async Task EditarAsync(ProductosViewModel vm)
        {
            var p = await _producto.ObtenerPorIdAsync(vm.Id)
                ?? throw new NegocioException("El producto no existe.");
            await ValidarNombreUnicoAsync(vm.Nombre, vm.Id);
            await ValidarCategoriaAsync(vm.CategoriaId);

            p.Nombre = vm.Nombre.Trim();
            p.Descripcion = vm.Descripcion?.Trim();
            p.Precio = vm.Precio;
            p.Stock = vm.Stock;
            p.StockMinimo = vm.StockMinimo;
            p.CategoriaId = vm.CategoriaId;
            await _uow.GuardarCambiosAsync();


        }

        public async Task EliminarAsync(int id)
        {
            var p = await _producto.ObtenerPorIdAsync(id)
                ?? throw new NegocioException("El producto no existe.");

            if (await _producto.ApareceEnVentasAsync(id))
                throw new NegocioException(
                    $"No se puede eliminar {p.Nombre} porque aparece como vendido y aparece en facturas." +
                    "Puedo dejar su stock en cero.");


            _producto.Eliminar(p);
            await _uow.GuardarCambiosAsync();
        }

        private static ProductosViewModel ToVm(Producto p) =>
            new()
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                Stock = p.Stock,
                StockMinimo = p.StockMinimo,
                CategoriaId = p.CategoriaId,
                CategoriaNombre = p.Categoria?.Nombre
            };


    }
}
