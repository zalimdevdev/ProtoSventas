using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ProtoSventas.Models;

public class MetodoPago
{
    [Key]
    public int IdMetodoPago { get; set; }

    [Required]
    [StringLength(50)]
    public string? Nombre { get; set; } // "Efectivo", "Tarjeta de Crédito", etc.

    public bool Activo { get; set; } = true;

    // --- Relaciones ---
    // Un método de pago puede usarse en muchos pagos
    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}