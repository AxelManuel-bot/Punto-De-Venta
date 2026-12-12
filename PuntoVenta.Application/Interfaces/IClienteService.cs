using PuntoVenta.Application.ViewModels;
namespace PuntoVenta.Application.Interfaces;

// contrato del servicio: lista las operaciones que las pantallas (y Ventas) pueden pedir. El
//controlador solo conoce esta interfaz, nunca la clase concreta

public interface IClienteService
{
    Task<List<ClienteViewModel>> ListarAsync();
    Task<ClienteViewModel?> ObtenerAsync(int id);
    Task CrearAsync(ClienteViewModel vm);
    Task EditarAsync(ClienteViewModel vm);
    Task EliminarAsync(int id);
}