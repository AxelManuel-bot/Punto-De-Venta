using System.ComponentModel.DataAnnotations;
namespace PuntoVenta.Application.ViewModels;

public class ClienteViewModel
{
    // clase con solo los campos que muestra o pide la pantalla de clientes, más sus validaciones.
    public int Id { get; set; }
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150, MinimumLength = 2,
        ErrorMessage = "El nombre debe tener entre 2 y 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;
    [Display(Name = "Cédula / RNC")]
    [StringLength(20, ErrorMessage = "Máximo 20 caracteres.")]
    [RegularExpression(@"^[0-9\-]*$", ErrorMessage = "Use solo números y guiones.")]
    public string? Documento { get; set; }
    [Display(Name = "Teléfono")]
    [StringLength(20, ErrorMessage = "Máximo 20 caracteres.")]
    [RegularExpression(@"^[0-9\-\+\(\) ]*$", ErrorMessage = "El teléfono no es válido.")]
    public string? Telefono { get; set; }
    [Display(Name = "Correo electrónico")]
    [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
    [StringLength(120, ErrorMessage = "Máximo 120 caracteres.")]
    public string? Email { get; set; }
    [Display(Name = "Dirección")]
    [StringLength(250, ErrorMessage = "Máximo 250 caracteres.")]
    public string? Direccion { get; set; }

}