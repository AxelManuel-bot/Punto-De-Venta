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
    internal class CategoriaService : ICategoriaService
    {
       private readonly ICategoriaRepository _repo; 
       private readonly IUnitOfWork _uow;

            public CategoriaService(ICategoriaRepository repo, IUnitOfWork uow)
        {
            _repo = repo;
            _uow = uow;
        }
        public async Task<List<CategoriasViewModel>> ListarAsync()
        {
            var lista = await _repo.ListarAsync();
            return lista.OrderBy (c => c.Nombre).Select(ToVm).ToList();
        }

        public async Task<CategoriasViewModel?> ObtenerAsync(int id)
        {
            var c= await _repo.ObtenerPorIdAsync(id);
            return c is null ? null : ToVm(c);
        }

        public async Task CrearAsync(CategoriasViewModel vm)
        {
            await _repo.AgregarAsync(new Categoria
            {
                Nombre = vm.Nombre.Trim(),
                Descripcion = vm.Descripcion?.Trim()
            });

            await _uow.GuardarCambiosAsync();
        }

        public async Task EditarAsync(CategoriasViewModel vm)
        {
            var c = await _repo.ObtenerPorIdAsync(vm.Id)
                        ?? throw new NegocioException("La categoría no existe.");
            c.Nombre = vm.Nombre.Trim();
            c.Descripcion = vm.Descripcion?.Trim();
            await _uow.GuardarCambiosAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var c = await _repo.ObtenerPorIdAsync(id)
                                        ?? throw new NegocioException("La categoría no existe.");
           
            if (await _repo.TieneProductosAsync(id))
                throw new NegocioException("No se puede eliminar la categoría porque tiene productos asociados.");


            _repo.Eliminar(c);
            await _uow.GuardarCambiosAsync();
        }

        private static CategoriasViewModel ToVm(Categoria c) =>
       new() { Id = c.Id, Nombre = c.Nombre, Descripcion = c.Descripcion };
    

}
}
