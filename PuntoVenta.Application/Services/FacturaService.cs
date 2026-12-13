
using PuntoVenta.Application.Exceptions;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Application.ViewModels;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces;

namespace PuntoVenta.Application.Services;

public class FacturaService : IFacturaService
{
    private readonly IFacturaRepository _facturas;
    private readonly IUnitOfWork _unidadDeTrabajo;

    public FacturaService(IFacturaRepository facturas, IUnitOfWork unidadDeTrabajo)
    {
        _facturas = facturas;
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public async Task<Factura> CrearFacturaParaVentaAsync(Venta venta)
    {
        // Genera directamente el siguiente número de factura.
        var numero = await _facturas.GenerarSiguienteNumeroAsync();

        var factura = new Factura
        {
            Numero = numero,
            Fecha = venta.Fecha,
            Venta = venta
        };

        venta.Factura = factura;

        // Agrega la factura al contexto, sin guardar todavía.
        await _facturas.AgregarAsync(factura);

        return factura;
    }

    public async Task AnularAsync(int ventaId)
    {
        await _unidadDeTrabajo.EjecutarEnTransaccionSerializableAsync(async () =>
        {
            var factura = await _facturas.ObtenerPorVentaIdAsync(ventaId)
                ?? throw new NegocioException("La factura no existe.");

            if (factura.Anulada)
                throw new NegocioException("La factura ya está anulada.");

            foreach (var detalle in factura.Venta.Detalles)
                detalle.Producto.Stock += detalle.Cantidad;

            factura.Anulada = true;
            factura.Venta.Anulada = true;
            factura.Venta.FechaAnulacion = DateTime.Now;
            await _unidadDeTrabajo.GuardarCambiosAsync();
            return ventaId;
        });
    }

    public async Task<FacturaViewModel?> ObtenerPorVentaAsync(int ventaId)
    {
        var f = await _facturas.ObtenerPorVentaIdAsync(ventaId);

        if (f?.Venta is null)
            return null;

        return new FacturaViewModel
        {
            VentaId = f.VentaId,
            Numero = f.Numero,
            Fecha = f.Fecha,
            Anulada = f.Anulada,

            ClienteNombre = f.Venta.Cliente?.Nombre ?? "",
            ClienteDocumento = f.Venta.Cliente?.Documento,
            ClienteDireccion = f.Venta.Cliente?.Direccion,

            Total = f.Venta.Total,

            Detalles = f.Venta.Detalles.Select(d =>
    new DetalleVentaViewModel(
        d.Producto?.Nombre ?? "",
        d.Cantidad,
        d.PrecioUnitario,
        d.Subtotal
    )).ToList()
        };
    }
}
