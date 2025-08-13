using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ProtoSventas.Models;

public class Cliente
{
    [Key]
    public int IdCliente { get; set; }

 //   [Required]
    [StringLength(150)]
    public string? Nombre { get; set; }

    [StringLength(150)]
    public string? Apellido { get; set; }
    
    [StringLength(50)]
    [Display(Name = "Identificación (Cédula/RUC)")]
    public string? Identificacion { get; set; }

    [StringLength(20)]
    public string? Telefono { get; set; }

    [EmailAddress]
    [StringLength(100)]
    public string? Email { get; set; }

    public string? Direccion { get; set; }
    
    // --- Relaciones ---
    // Un cliente puede tener muchas facturas
    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();
}