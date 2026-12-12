namespace PuntoVenta.Application.ViewModels;

public class FacturaViewModel
{
    public int VentaId { get; set; }
    public string Numero { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public bool Anulada { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public string? ClienteDocumento { get; set; }
    public string? ClienteDireccion { get; set; }
    public decimal Total { get; set; }
    public List<DetalleVentaViewModel> Detalles { get; set; } = new();
}
