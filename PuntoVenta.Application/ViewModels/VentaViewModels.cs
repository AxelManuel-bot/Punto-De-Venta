using System.ComponentModel.DataAnnotations;

namespace PuntoVenta.Application.ViewModels;

public class NuevaVentaViewModel
{
    [Display(Name = "Cliente")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un cliente.")]
    public int ClienteId { get; set; }

    public List<LineaVentaViewModel> Lineas { get; set; } = [];

    public IReadOnlyList<ClienteOpcionViewModel> Clientes { get; set; } = [];

    public IReadOnlyList<ProductoOpcionViewModel> Productos { get; set; } = [];
}

public class LineaVentaViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un producto por cada línea.")]
    public int ProductoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
    public int Cantidad { get; set; } = 1;
}

public record ClienteOpcionViewModel(int Id, string Nombre);
public record ProductoOpcionViewModel(int Id, string Nombre, decimal Precio, int Stock);
public record VentaResumenViewModel(int Id, DateTime Fecha, string Cliente, decimal Total, string? FacturaNumero = null, bool FacturaAnulada = false);
public record VentaDetalleViewModel(VentaResumenViewModel Resumen, IReadOnlyList<DetalleVentaViewModel> Lineas);
public record DetalleVentaViewModel(string Producto, int Cantidad, decimal PrecioUnitario, decimal Subtotal);
