using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Domain.Interfaces;

public interface IClienteRepository : IRepository<Cliente>
{
    Task<bool> TieneVentasAsync(int clienteId);
}