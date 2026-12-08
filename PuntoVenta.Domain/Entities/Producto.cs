namespace PuntoVenta.Domain.Entities;

public class Producto
{
    public string? Descripcion;

    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public int CategoriaId { get; set; }

    public Categoria Categoria { get; set; } = null!;
    public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
    public int StockMinimo { get; set; }
}