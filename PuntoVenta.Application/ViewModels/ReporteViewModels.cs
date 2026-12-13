namespace PuntoVenta.Application.ViewModels;

public record ReporteVentasViewModel(
    DateTime Desde,
    DateTime Hasta,
    IReadOnlyList<VentaResumenViewModel> Ventas,
    int CantidadVentas,
    decimal TotalVendido);

public record ProductoStockBajoViewModel(int Id, string Nombre, string Categoria, int Stock, int StockMinimo);

public record ProductoMasVendidoViewModel(int ProductoId, string Nombre, int CantidadVendida, decimal TotalVendido);
