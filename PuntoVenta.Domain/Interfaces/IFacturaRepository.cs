using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Domain.Interfaces;

public interface IFacturaRepository
{
    Task AgregarAsync(Factura factura);
    Task<Factura?> ObtenerPorVentaIdAsync(int ventaId);
    Task<string> GenerarSiguienteNumeroAsync();
}