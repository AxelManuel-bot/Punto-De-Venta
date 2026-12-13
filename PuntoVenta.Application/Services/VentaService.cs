using PuntoVenta.Application.Exceptions;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Application.ViewModels;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces;

namespace PuntoVenta.Application.Services;

internal class VentaService : IVentaService
{
    private readonly IVentaRepository _ventas;
    private readonly IClienteRepository _clientes;
    private readonly IProductoRepository _productos;
    private readonly IUnitOfWork _unidadDeTrabajo;
    private readonly IFacturaService _facturas;

    public VentaService(IVentaRepository ventas, IClienteRepository clientes,
        IProductoRepository productos, IUnitOfWork unidadDeTrabajo, IFacturaService facturas)
    {
        _ventas = ventas;
        _clientes = clientes;
        _productos = productos;
        _unidadDeTrabajo = unidadDeTrabajo;
        _facturas = facturas;
    }

    private const decimal ImporteMaximo = 9_999_999_999_999_999.99m;

    public async Task<List<VentaResumenViewModel>> ListarAsync()
    {
        var listado = await _ventas.ObtenerListadoAsync();
        return listado.Select(AResumen).ToList();
    }

    public async Task<VentaDetalleViewModel?> ObtenerAsync(int id)
    {
        var venta = await _ventas.ObtenerDetalleAsync(id);
        if (venta is null)
        {
            return null;
        }

        var lineas = venta.Detalles
            .OrderBy(d => d.Id)
            .Select(d => new DetalleVentaViewModel(
                d.Producto.Nombre, d.Cantidad, d.PrecioUnitario, d.Subtotal))
            .ToList();

        return new VentaDetalleViewModel(AResumen(venta), lineas);
    }

    public async Task CargarOpcionesAsync(NuevaVentaViewModel vm)
    {
        vm.Clientes = (await _clientes.ListarAsync())
            .OrderBy(c => c.Nombre)
            .Select(c => new ClienteOpcionViewModel(c.Id, c.Nombre))
            .ToList();
        vm.Productos = (await _productos.ListarAsync())
            .OrderBy(p => p.Nombre)
            .Select(p => new ProductoOpcionViewModel(p.Id, p.Nombre, p.Precio, p.Stock))
            .ToList();

        if (vm.Lineas.Count == 0)
        {
            vm.Lineas.Add(new LineaVentaViewModel());
        }
    }

    public async Task<int> CrearAsync(NuevaVentaViewModel vm)
    {
        if (vm.Lineas.Count == 0)
        {
            throw new NegocioException("Agrega al menos un producto a la venta.");
        }

        if (vm.Lineas.Any(l => l.ProductoId <= 0 || l.Cantidad <= 0))
        {
            throw new NegocioException("Selecciona un producto e indica una cantidad mayor que cero en cada línea.");
        }

        var cantidades = vm.Lineas
            .GroupBy(l => l.ProductoId)
            .ToDictionary(g => g.Key, g => g.Sum(l => (long)l.Cantidad));

        return await _unidadDeTrabajo.EjecutarEnTransaccionSerializableAsync(async () =>
        {
            if (await _clientes.ObtenerPorIdAsync(vm.ClienteId) is null)
            {
                throw new NegocioException("El cliente seleccionado no existe.");
            }

            var inventario = await _productos.ObtenerPorIdsAsync(cantidades.Keys);
            if (inventario.Count != cantidades.Count)
            {
                throw new NegocioException("Alguno de los productos seleccionados ya no existe.");
            }

            var venta = new Venta { ClienteId = vm.ClienteId, Fecha = DateTime.Now };
            foreach (var producto in inventario)
            {
                var cantidad = cantidades[producto.Id];
                if (cantidad > producto.Stock)
                {
                    throw new NegocioException($"Stock insuficiente para {producto.Nombre}. Disponible: {producto.Stock}.");
                }

                var subtotal = producto.Precio * cantidad;
                if (venta.Total + subtotal > ImporteMaximo)
                {
                    throw new NegocioException("El total supera el importe máximo permitido.");
                }

                venta.Detalles.Add(new DetalleVenta
                {
                    ProductoId = producto.Id,
                    Cantidad = (int)cantidad,
                    PrecioUnitario = producto.Precio,
                    Subtotal = subtotal
                });
                venta.Total += subtotal;
            }

            foreach (var producto in inventario)
            {
                producto.Stock -= (int)cantidades[producto.Id];
            }

            await _facturas.CrearFacturaParaVentaAsync(venta);
            await _ventas.AgregarAsync(venta);
            await _unidadDeTrabajo.GuardarCambiosAsync();
            return venta.Id;
        });
    }

    private static VentaResumenViewModel AResumen(Venta venta) =>
        new(venta.Id, venta.Fecha, venta.Cliente.Nombre, venta.Total, venta.Factura?.Numero, venta.Factura?.Anulada ?? false);
}
