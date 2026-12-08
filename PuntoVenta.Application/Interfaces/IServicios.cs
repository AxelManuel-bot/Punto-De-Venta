using System;
using System.Collections.Generic;
using System.Text;
using PuntoVenta.Application.ViewModels;


namespace PuntoVenta.Application.Interfaces
{
    public interface ICategoriaService
    {
        Task<List<CategoriasViewModel>> ListarAsync();
        Task<CategoriasViewModel?> ObtenerAsync(int id);
        Task CrearAsync(CategoriasViewModel vm);
        Task EditarAsync(CategoriasViewModel vm);
        Task EliminarAsync(int id);
    }

    public interface IProductoService
   {
    Task<List<ProductosViewModel>> ListarAsync(string? busqueda = null);
    Task<ProductosViewModel?> ObtenerAsync(int id);
    Task CrearAsync(ProductosViewModel vm);
    Task EditarAsync(ProductosViewModel vm);
    Task EliminarAsync(int id);
}
}
